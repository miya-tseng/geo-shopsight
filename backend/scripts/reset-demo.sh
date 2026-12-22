#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

docker compose exec -T db psql -v ON_ERROR_STOP=1 -U shopsight -d shopsight <<'SQL'
DELETE FROM health_checks WHERE "ShopId" = '8f6f1a4e-2b8c-4d3e-9a1f-0c5d7e3b2a11';

UPDATE shops SET "Name" = '巷口小館', "Category" = '台菜餐廳', "City" = '臺北市', "District" = '大安區',
  "Address" = '復興南路一段 50 號', "Telephone" = '02-0000-0001', "OpenTime" = '11:30', "CloseTime" = '21:00',
  "ClosedDays" = '{1}', "Reservation" = 'phone', "TimeLimitMinutes" = 90, "PriceRange" = '300_600'
WHERE "Id" = '8f6f1a4e-2b8c-4d3e-9a1f-0c5d7e3b2a11';
SQL

echo "Demo shop reset."
