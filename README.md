# Booking System

A CQRS appointment-booking backend for a single professional practice (think
a solo doctor's office or hair salon) with any number of customers — built in
ASP.NET Core as a portfolio project to show clean architecture, a real
physically-split read/write database kept in sync by native PostgreSQL
logical replication, and dual JWT authentication done properly: separate
signing keys, separate token lifetimes, access+refresh with rotation.

*[Leggi questo README in italiano](README_IT.md)*

## Domain

One professional, N customers — a 1:N relationship, not multi-tenant SaaS.
The app does have two separate authentication surfaces (**backoffice** for
the professional, **public** for customers), but that's role-based isolation
within a single installation, not tenant isolation across multiple
independent businesses sharing one deployment — so there's no `TenantId`
anywhere, no cross-tenant query filter, no tenant-resolution step before a
login. Business identity (name, address, contact info) lives in
configuration rather than as a persisted entity, since there's exactly one
of it.

Customers browse the service catalog and available slots anonymously, sign
up, log in, and book/reschedule/cancel their own appointments. The
professional manages the service list, weekly availability, one-off
closures, and the full schedule from the backoffice side.

## Architecture

- **Clean/Onion layers**: `Domain` (zero external dependencies) →
  `Application` → `Infrastructure` → `Api`, plus a small `Shared` project
  holding a custom mediator.
- **CQRS with a physically separate read/write database**: two PostgreSQL
  instances kept in sync via **native PostgreSQL logical replication**
  (`CREATE PUBLICATION` / `CREATE SUBSCRIPTION`) — no application code in the
  sync path at all: no domain events, no background worker, no message
  broker, the database does it. The trade-off is eventual consistency
  (replication lag, normally milliseconds) in exchange for a read side that
  can scale and be indexed independently, at zero extra application code.
- **Custom mediator**, not a third-party library: `IRequest<T>`/
  `IRequestHandler<,>` resolved by assembly scanning — one handler class per
  command/query, nothing to register by hand.
- **Dual JWT authentication in one app**: `Backoffice` and `Public` schemes
  with independent signing keys, issuer, audience and named authorization
  policies — a token minted for one surface is cryptographically unable to
  authenticate on the other, because the keys themselves differ, not just a
  claim being checked.
- **Access + refresh tokens**: short-lived (15 min) JWT access tokens;
  long-lived (7 day) opaque, random refresh tokens, SHA-256-hashed before
  being persisted (never stored in cleartext), delivered as `HttpOnly` /
  `SameSite=Strict` cookies, and **rotated on every refresh** — the token
  just used is revoked and a new one issued, so a stolen-and-replayed old
  token always fails.
- **Rate limiting on login**, partitioned by `{IP}:{path}` rather than IP
  alone — verified under a live smoke test that a login burst against one
  auth surface can't exhaust the other surface's quota for everyone behind
  the same IP (e.g. a shared office network).
- **Flat domain exceptions** (`ConflictException`, `NotFoundException`,
  `UnauthorizedException`, ...) mapped centrally to `ProblemDetails` by a
  single `IExceptionHandler`, used alongside native .NET exceptions
  (`ArgumentException`, `UnauthorizedAccessException`) rather than replacing
  them.
- **Structured logging** (Serilog) to console, rolling file, and a dedicated
  PostgreSQL schema — itself excluded from replication, since logs have no
  reason to exist on the read side.

## Deliberate design choices

A few decisions worth calling out, because the reasoning behind them matters
more than the line count:

- **Replication setup is one-shot, not idempotent-on-every-boot.** The
  publication is created once by Postgres' own init mechanism
  (`docker-entrypoint-initdb.d`); the subscription is created once by a
  manual script, after migrations have run. A service redeployed constantly
  benefits from replication state that tears itself down and rebuilds on
  every boot, so schema drift never accumulates; here, where the topology is
  set up once and the database volumes persist across restarts, a one-time
  script avoids rebuilding a logical replication slot and re-copying every
  table on every `dotnet run` for no benefit.
- **No persisted "slot" entity.** Free slots are computed on the fly from
  weekly availability minus one-off closures minus existing confirmed
  appointments, sliced by the service's own duration — nothing to keep in
  sync, nothing that can go stale.
- **Double-booking is prevented at the database, not just in application
  code.** The free-slot read is intentionally "optimistic" (it can
  theoretically race between two customers); the real guard is a unique
  constraint on `(Date, StartTime)` enforced by PostgreSQL. The second
  concurrent insert is rejected by the database itself and mapped to a
  `409`, instead of trusting a check-then-insert in C# to never race.
- **Password hashes never leave the write database.** Not "unmapped in C#"
  — physically absent: the replication publication lists every column
  explicitly for `StaffUsers`/`Customers`, so the hash column was never part
  of what gets replicated. The trade-off (any new sensitive column needs
  this list updated by hand, or it silently never shows up on the read side
  either) was chosen deliberately over the alternative — a password hash
  sitting on a database that's meant to be query-only, even if just left
  unmapped in C#.
- **Hard delete vs. soft delete, decided per entity, not by convention.** A
  `Customer` or `Appointment` is soft-deleted/cancelled, because other rows
  reference them and their history matters (a cancelled appointment stays
  visible as "Cancelled", not gone). An `Availability` row or
  `AvailabilityException` is hard-deleted, because nothing ever references
  one by id — each appointment freezes its own start/end time rather than
  pointing back at the availability slot it came from — so there's no
  history to lose.
- **No `Completed` status on `Appointment`.** Nobody in this domain would
  actually set it: no manual "mark as done" workflow exists, and a
  background job that scans for expired `Confirmed` appointments just to
  flip a status would be real infrastructure built for a status that's
  already derivable at read time (`Confirmed && EndTime < now`). Added only
  if a real need (billing, no-show tracking) requires distinguishing it from
  a job — not speculatively.
- **Ownership is enforced at the API layer, not baked into the command.**
  `RescheduleAppointmentCommand`/`CancelAppointmentCommand` take only an
  `AppointmentId`, because staff can legitimately act on any appointment —
  so the public, customer-facing controller loads the appointment first and
  compares its `CustomerId` against the caller's own id (read from the JWT,
  never from the route) before delegating to the same command staff use.
  Keeps the Application layer ignorant of "who's calling", and still fails
  closed (`403`) on a mismatch.
- **Logout invalidates only the current session**, not every session for
  that user — "log out everywhere" is a real feature, just not one with a
  use case here yet; adding it later is additive, not a redesign.

## Tech stack

- **.NET 9** (ASP.NET Core, EF Core) — SDK version pinned via `global.json`
- **PostgreSQL 16** × 2 (write + read), via Docker Compose
- **xUnit** + **Moq** for unit tests, **Testcontainers** for real-database
  integration tests
- **Serilog** (console, file, and PostgreSQL sinks)

## Project structure

```
src/
├── BookingSystem.Domain/          # Entities, enums, domain exceptions — zero external deps
├── BookingSystem.Application/     # Commands, queries, handlers, repository interfaces (ports)
├── BookingSystem.Infrastructure/  # EF Core, repositories, JWT/password services, DI wiring
├── BookingSystem.Shared/          # Custom mediator (IRequest/IRequestHandler/IMediator)
└── BookingSystem.Api/             # Controllers, auth schemes, middleware, Program.cs

tests/
├── BookingSystem.Domain.Tests/
├── BookingSystem.Application.Tests/
├── BookingSystem.Infrastructure.Tests/   # Testcontainers — real, ephemeral Postgres
├── BookingSystem.Shared.Tests/
└── BookingSystem.Api.Tests/              # WebApplicationFactory, full host boot

docker/                            # Postgres init scripts (replication publication)
scripts/                           # One-time replication subscription setup
```

## Getting started

### Prerequisites

- .NET SDK (see `global.json`)
- Docker (for the two PostgreSQL containers)

### Setup

```bash
# 1. Start both databases
docker compose up -d

# 2. Local secrets: copy the example and fill in your own JWT signing keys
cp src/BookingSystem.Api/appsettings.Development.json.example \
   src/BookingSystem.Api/appsettings.Development.json
# edit the Jwt:Backoffice:Key / Jwt:Public:Key values — any two distinct
# random strings of at least 32 bytes will do for local use

# 3. Apply EF Core migrations to both contexts (run from this exact directory:
#    design-time factories let `dotnet ef` build each context with no
#    startup project needed)
cd src/BookingSystem.Infrastructure
dotnet ef database update --context WriteDbContext
dotnet ef database update --context ReadDbContext
cd ../..

# 4. Create the logical-replication subscription (one-time; requires the
#    tables above to already exist on both databases)
./scripts/setup-replication.sh

# 5. Run the Api
cd src/BookingSystem.Api
dotnet run
```

## API surface

| Surface | Base route | Notes |
|---|---|---|
| Backoffice auth | `POST /api/backoffice/auth/{login,refresh,logout}` | Rate-limited login |
| Public auth | `POST /api/public/auth/{login,refresh,logout}` | Rate-limited login, independent quota from backoffice |
| Backoffice staff user | `/api/backoffice/staff-users` | Singleton: `POST` to bootstrap (once), rest is `/me` |
| Public customers | `/api/public/customers` | `POST` to sign up (anonymous), rest is `/me` |
| Backoffice customers | `/api/backoffice/customers` | Staff: list/view/delete any customer |
| Services (catalog) | `/api/services` | Fully anonymous — public browsing |
| Backoffice services | `/api/backoffice/services` | Staff-only management, one `PUT` per field |
| Backoffice availabilities | `/api/backoffice/availabilities` | Staff-only weekly schedule |
| Backoffice availability exceptions | `/api/backoffice/availability-exceptions` | Staff-only one-off closures |
| Public appointments | `/api/public/appointments` | Book/reschedule/cancel own appointments, `/me` for own list |
| Backoffice appointments | `/api/backoffice/appointments` | Staff: full schedule, act on any appointment |

## Testing

```bash
dotnet test
```

259 tests across five projects: 128 Domain, 121 Application, 6 Shared, 2 Api
(full host boot via `WebApplicationFactory`), 2 Infrastructure (real,
ephemeral Postgres via Testcontainers).

The full application was also exercised end-to-end against a live instance:
signup/login on both surfaces, catalog browsing, booking, double-booking
rejection, ownership enforcement across customers, cross-scheme token
rejection, and rate limiting.

---

*Built with guidance and code review assistance from Claude (Sonnet 5)
throughout development — noted here for transparency.*
