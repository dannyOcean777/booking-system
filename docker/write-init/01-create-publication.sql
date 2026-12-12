-- Publishes every table in the "public" schema, but NOT every column: "StaffUsers"
-- and "Customers" each have a PasswordHash column that must never leave the write
-- database, so they get an explicit column list instead of the bare table name.
--
-- This is a deliberate trade-off against a schema-wide `FOR TABLES IN SCHEMA public`
-- (which needs no maintenance as the domain model grows): a column-list publication
-- means every new column on an already-published table is EXCLUDED from replication
-- until this file is updated to add it explicitly — a previous project hit exactly this
-- (a forgotten column silently never replicated, no error, just stale reads) on a
-- non-sensitive column. Chosen anyway here because the alternative (a password hash
-- physically present, even if unmapped, on a database meant to be query-only) is the
-- worse failure mode for the one case that actually matters.
--
-- The Serilog PostgreSQL sink writes to a separate "logging" schema, which is
-- deliberately outside this publication: log rows have no reason to exist in
-- the read database and should not consume replication bandwidth.
--
-- "StaffRefreshTokens"/"CustomerRefreshTokens" are deliberately absent from
-- the list below too, for the same reason as the logging schema: a
-- session/refresh token has no reason to exist on a database meant to be
-- query-only. ReadDbContext has no DbSet for either.
CREATE PUBLICATION booking_pub FOR TABLE
    "StaffUsers" ("Id", "Email", "Role"),
    "Customers" ("Id", "Name", "Surname", "FullName", "Email", "Phone", "DeletedAt"),
    "Services",
    "Availabilities",
    "AvailabilityExceptions",
    "Appointments";
