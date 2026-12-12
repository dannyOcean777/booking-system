# Booking System

Un backend CQRS per la prenotazione di appuntamenti pensato per un singolo
professionista (es. un medico o un parrucchiere, un solo "posto") con un
numero qualsiasi di clienti — scritto in ASP.NET Core come progetto
portfolio per mostrare un'architettura a layer pulita, una vera separazione
fisica tra database di scrittura e di lettura sincronizzati via replica
logica nativa di PostgreSQL, e un'autenticazione JWT doppia fatta bene:
chiavi di firma separate, durate separate, access+refresh con rotazione.

*[Read this README in English](README.md)*

## Dominio

Un professionista, N clienti — una relazione 1:N, non un SaaS
multi-tenant. L'app ha due superfici di autenticazione separate
(**backoffice** per il professionista, **pubblica** per i clienti), ma è
un isolamento per ruolo dentro un'unica installazione, non un isolamento
tra più attività indipendenti sullo stesso deployment — quindi nessun
`TenantId` in giro, nessun query filter cross-tenant, nessuna risoluzione
di tenant prima del login. L'identità dell'attività (nome, indirizzo,
contatti) vive in configurazione, non come entità persistita, perché ne
esiste esattamente una.

I clienti consultano il catalogo dei servizi e gli slot liberi in forma
anonima, si registrano, accedono e prenotano/riprogrammano/cancellano i
propri appuntamenti. Il professionista gestisce l'elenco dei servizi, la
disponibilità settimanale, le chiusure puntuali e l'agenda completa dal
lato backoffice.

## Architettura

- **Layer Clean/Onion**: `Domain` (zero dipendenze esterne) →
  `Application` → `Infrastructure` → `Api`, più un piccolo progetto
  `Shared` che contiene un mediator custom.
- **CQRS con database di scrittura e lettura fisicamente separati**: due
  istanze PostgreSQL sincronizzate via **replica logica nativa di
  PostgreSQL** (`CREATE PUBLICATION` / `CREATE SUBSCRIPTION`) — nessun
  codice applicativo nel percorso di sincronizzazione: niente domain
  event, niente worker in background, niente message broker, ci pensa il
  database. Il compromesso è una consistenza eventuale (il lag di replica,
  normalmente millisecondi) in cambio di un lato lettura che può scalare
  ed essere indicizzato in modo indipendente, a costo zero di codice
  applicativo.
- **Mediator custom**, non una libreria di terze parti: `IRequest<T>`/
  `IRequestHandler<,>` risolti via assembly scanning — una classe handler
  per ogni comando/query, niente da registrare a mano.
- **Doppia autenticazione JWT nella stessa app**: schemi `Backoffice` e
  `Public` con chiavi di firma, issuer, audience e policy di
  autorizzazione nominate indipendenti — un token emesso per una
  superficie non può autenticarsi sull'altra, perché le chiavi stesse
  sono diverse, non solo un claim controllato diversamente.
- **Access + refresh token**: access token JWT a vita breve (15 minuti);
  refresh token opachi e casuali a vita lunga (7 giorni), hashati con
  SHA-256 prima di essere persistiti (mai salvati in chiaro), consegnati
  via cookie `HttpOnly` / `SameSite=Strict`, e **ruotati a ogni refresh**
  — il token appena usato viene revocato e ne viene emesso uno nuovo, così
  un token rubato e ri-usato fallisce sempre.
- **Rate limiting sul login**, partizionato per `{IP}:{path}` e non per
  sola IP — verificato con uno smoke test live che una raffica di login su
  una superficie non possa esaurire la quota dell'altra per chiunque si
  trovi dietro lo stesso IP (es. una rete d'ufficio condivisa).
- **Eccezioni di dominio piatte** (`ConflictException`,
  `NotFoundException`, `UnauthorizedException`, ...) mappate centralmente
  a `ProblemDetails` da un unico `IExceptionHandler`, usate insieme alle
  eccezioni native di .NET (`ArgumentException`,
  `UnauthorizedAccessException`) e non in sostituzione.
- **Logging strutturato** (Serilog) su console, file con rotazione e uno
  schema PostgreSQL dedicato — a sua volta escluso dalla replica, perché i
  log non hanno motivo di esistere sul lato lettura.

## Scelte progettuali deliberate

Alcune decisioni che vale la pena spiegare, perché il ragionamento conta
più delle righe di codice:

- **Il setup della replica è one-shot, non idempotente a ogni avvio.** La
  publication viene creata una volta dal meccanismo di init di Postgres
  stesso (`docker-entrypoint-initdb.d`); la subscription viene creata una
  volta da uno script manuale, dopo le migration. Un servizio ridistribuito
  di continuo beneficia di uno stato di replica che si ricostruisce da zero
  a ogni avvio, così non si accumula drift di schema; qui, dove la topologia
  si imposta una volta e i volumi del database restano tra un riavvio e
  l'altro, uno script one-time evita di ricreare uno slot di replica logica
  e ricopiare ogni tabella a ogni `dotnet run` senza alcun beneficio.
- **Nessuna entità "slot" persistita.** Gli slot liberi si calcolano al
  volo combinando disponibilità settimanale, chiusure puntuali e
  appuntamenti già confermati, tagliati per la durata del servizio —
  niente da tenere sincronizzato, niente che possa diventare stantio.
- **Il doppio booking è prevenuto a livello di database, non solo in
  applicazione.** La lettura degli slot liberi è volutamente
  "ottimistica" (può teoricamente andare in race tra due clienti); la
  vera protezione è un vincolo univoco su `(Date, StartTime)` imposto da
  PostgreSQL. Il secondo insert concorrente viene rifiutato dal database
  stesso e mappato a un `409`, invece di fidarsi di un controllo-poi-insert
  in C# perché non vada mai in race.
- **Gli hash delle password non lasciano mai il database di scrittura.**
  Non "non mappati in C#" — fisicamente assenti: la publication di
  replica elenca ogni colonna esplicitamente per `StaffUsers`/`Customers`,
  quindi la colonna dell'hash non è mai stata parte di ciò che viene
  replicato. Il compromesso (ogni nuova colonna sensibile richiede di
  aggiornare questa lista a mano, altrimenti non compare nemmeno sul lato
  lettura) è stato scelto deliberatamente rispetto all'alternativa — un
  hash di password presente su un database pensato per essere solo in
  lettura, anche se lasciato non mappato in C#.
- **Hard delete contro soft delete, deciso entità per entità, non per
  convenzione.** Un `Customer` o un `Appointment` vengono
  soft-deleted/cancellati, perché altre righe li referenziano e la loro
  storia conta (un appuntamento cancellato resta visibile come
  "Cancelled", non sparisce). Una riga di `Availability` o
  `AvailabilityException` viene invece cancellata fisicamente, perché
  nessuno la referenzia per id — ogni appuntamento congela il proprio
  orario di inizio/fine invece di puntare alla fascia di disponibilità da
  cui proviene — quindi non c'è storia da perdere.
- **Nessuno stato `Completed` su `Appointment`.** Nessuno in questo
  dominio lo imposterebbe davvero: non esiste un flusso manuale di "segna
  come completato", e un job in background che scansiona i `Confirmed`
  scaduti solo per cambiare uno stato sarebbe infrastruttura reale
  costruita per uno stato già derivabile al momento della lettura
  (`Confirmed && EndTime < now`). Si aggiunge solo se emerge un bisogno
  reale (fatturazione, tracciamento dei no-show) che richieda di
  distinguerlo — non in via speculativa.
- **L'ownership si controlla nello strato Api, non dentro il comando.**
  `RescheduleAppointmentCommand`/`CancelAppointmentCommand` prendono solo
  un `AppointmentId`, perché lo staff può legittimamente agire su
  qualsiasi appuntamento — quindi il controller pubblico, lato cliente,
  carica prima l'appuntamento e confronta il suo `CustomerId` con l'id del
  chiamante (letto dal JWT, mai dalla route) prima di delegare allo stesso
  comando usato dallo staff. Mantiene lo strato Application ignaro di
  "chi sta chiamando", e fallisce comunque in modo sicuro (`403`) se i due
  non coincidono.
- **Il logout invalida solo la sessione corrente**, non tutte le sessioni
  di quell'utente — "logout ovunque" è una funzionalità reale, solo senza
  un caso d'uso concreto per ora; aggiungerla dopo sarebbe un'estensione,
  non una riscrittura.

## Stack tecnico

- **.NET 9** (ASP.NET Core, EF Core) — versione SDK pinnata via
  `global.json`
- **PostgreSQL 16** × 2 (scrittura + lettura), via Docker Compose
- **xUnit** + **Moq** per gli unit test, **Testcontainers** per i test di
  integrazione contro un database reale
- **Serilog** (sink console, file e PostgreSQL)

## Struttura del progetto

```
src/
├── BookingSystem.Domain/          # Entità, enum, eccezioni di dominio — zero dipendenze esterne
├── BookingSystem.Application/     # Comandi, query, handler, interfacce dei repository (porte)
├── BookingSystem.Infrastructure/  # EF Core, repository, servizi JWT/password, wiring DI
├── BookingSystem.Shared/          # Mediator custom (IRequest/IRequestHandler/IMediator)
└── BookingSystem.Api/             # Controller, schemi di auth, middleware, Program.cs

tests/
├── BookingSystem.Domain.Tests/
├── BookingSystem.Application.Tests/
├── BookingSystem.Infrastructure.Tests/   # Testcontainers — Postgres reale ed effimero
├── BookingSystem.Shared.Tests/
└── BookingSystem.Api.Tests/              # WebApplicationFactory, avvio completo dell'host

docker/                            # Script di init Postgres (publication di replica)
scripts/                           # Setup one-time della subscription di replica
```

## Come avviarlo

### Prerequisiti

- SDK .NET (vedi `global.json`)
- Docker (per i due container PostgreSQL)

### Setup

```bash
# 1. Avvia entrambi i database
docker compose up -d

# 2. Segreti locali: copia l'esempio e inserisci le tue chiavi di firma JWT
cp src/BookingSystem.Api/appsettings.Development.json.example \
   src/BookingSystem.Api/appsettings.Development.json
# modifica i valori di Jwt:Backoffice:Key / Jwt:Public:Key — per uso locale
# bastano due stringhe casuali distinte di almeno 32 byte

# 3. Applica le migrazioni EF Core a entrambi i context (da questa esatta
#    cartella: le design-time factory permettono a `dotnet ef` di costruire
#    ogni context senza bisogno di uno startup project)
cd src/BookingSystem.Infrastructure
dotnet ef database update --context WriteDbContext
dotnet ef database update --context ReadDbContext
cd ../..

# 4. Crea la subscription di replica logica (una tantum; richiede che le
#    tabelle sopra esistano già su entrambi i database)
./scripts/setup-replication.sh

# 5. Avvia l'Api
cd src/BookingSystem.Api
dotnet run
```

## Superficie delle API

| Superficie | Route base | Note |
|---|---|---|
| Auth backoffice | `POST /api/backoffice/auth/{login,refresh,logout}` | Login con rate limiting |
| Auth pubblica | `POST /api/public/auth/{login,refresh,logout}` | Login con rate limiting, quota indipendente dal backoffice |
| Staff user (backoffice) | `/api/backoffice/staff-users` | Singleton: `POST` per il bootstrap (una volta), il resto è `/me` |
| Clienti (pubblico) | `/api/public/customers` | `POST` per la registrazione (anonimo), il resto è `/me` |
| Clienti (backoffice) | `/api/backoffice/customers` | Staff: elenco/dettaglio/cancellazione di qualsiasi cliente |
| Servizi (catalogo) | `/api/services` | Completamente anonimo — consultazione pubblica |
| Servizi (backoffice) | `/api/backoffice/services` | Gestione solo staff, un `PUT` per campo |
| Disponibilità (backoffice) | `/api/backoffice/availabilities` | Orario settimanale, solo staff |
| Eccezioni di disponibilità (backoffice) | `/api/backoffice/availability-exceptions` | Chiusure puntuali, solo staff |
| Appuntamenti (pubblico) | `/api/public/appointments` | Prenota/riprogramma/cancella i propri appuntamenti, `/me` per il proprio elenco |
| Appuntamenti (backoffice) | `/api/backoffice/appointments` | Staff: agenda completa, può agire su qualsiasi appuntamento |

## Testing

```bash
dotnet test
```

259 test su cinque progetti: 128 Domain, 121 Application, 6 Shared, 2 Api
(avvio completo dell'host via `WebApplicationFactory`), 2 Infrastructure
(Postgres reale ed effimero via Testcontainers).

L'applicazione completa è stata anche verificata end-to-end contro
un'istanza live: signup/login su entrambe le superfici, consultazione del
catalogo, prenotazione, rifiuto del doppio booking, controllo di ownership
tra clienti diversi, rifiuto dei token cross-schema, e rate limiting.

---

*Realizzato con il supporto e la revisione del codice di Claude (Sonnet 5)
durante lo sviluppo — segnalato qui per trasparenza.*
