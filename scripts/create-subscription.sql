-- Run this once, AFTER migrations have created matching tables on both the
-- write and the read database. Creating the subscription before the tables
-- exist on the read side will fail.
CREATE SUBSCRIPTION booking_sub
CONNECTION 'host=booking_db_write port=5432 dbname=booking_write user=postgres password=postgres'
PUBLICATION booking_pub;
