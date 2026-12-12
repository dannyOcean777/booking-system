#!/usr/bin/env bash
# Run once, after applying EF Core migrations to BOTH WriteDbContext and
# ReadDbContext (the subscription requires matching tables to already exist
# on the read side).
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

docker exec -i booking_db_read psql -U postgres -d booking_read < "$SCRIPT_DIR/create-subscription.sql"

echo "Subscription created. Check status with:"
echo "  docker exec -it booking_db_read psql -U postgres -d booking_read -c \"SELECT * FROM pg_stat_subscription;\""
