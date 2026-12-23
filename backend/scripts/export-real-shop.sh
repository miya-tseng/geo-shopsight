#!/usr/bin/env bash
# 把資料庫裡「巷子龍家常菜」的店家資料與健檢紀錄匯出成 real-shop-snapshot.sql。
# 預設連 docker compose 的 db；用其他 PostgreSQL 時設定 PSQL，例如：
#   PSQL="psql -h localhost -p 5433 -U shopsight -d shopsight" backend/scripts/export-real-shop.sh
set -euo pipefail

cd "$(dirname "$0")/.."

PSQL=${PSQL:-docker compose exec -T db psql -U shopsight -d shopsight}
OUT=scripts/real-shop-snapshot.sql

$PSQL -v ON_ERROR_STOP=1 -At > "$OUT" <<'SQL'
SELECT '-- 巷子龍家常菜的真實健檢快照（SerpApi 取得的 AI 回答），由 export-real-shop.sh 產生，請勿手改。'
UNION ALL SELECT '-- 匯出時間：' || to_char(now() AT TIME ZONE 'Asia/Taipei', 'YYYY-MM-DD HH24:MI') || '（台北時間）'
UNION ALL SELECT 'BEGIN;';

SELECT format(
  'INSERT INTO shops ("Id", "Name", "Category", "City", "District", "Address", "Telephone", "OpenTime", "CloseTime", "ClosedDays", "Reservation", "TimeLimitMinutes", "PriceRange", "IsDemo") VALUES (%L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L, %L) ON CONFLICT ("Id") DO NOTHING;',
  "Id", "Name", "Category", "City", "District", "Address", "Telephone", "OpenTime", "CloseTime", "ClosedDays", "Reservation", "TimeLimitMinutes", "PriceRange", "IsDemo")
FROM shops WHERE "Name" = '巷子龍家常菜' AND NOT "IsDemo";

SELECT format(
  'INSERT INTO health_checks ("Id", "ShopId", "CreatedAt", "VisibilityRate", "AccuracyRate", "Results") VALUES (%L, %L, %L, %L, %L, %L) ON CONFLICT ("Id") DO NOTHING;',
  h."Id", h."ShopId", h."CreatedAt", h."VisibilityRate", h."AccuracyRate", h."Results")
FROM health_checks h JOIN shops s ON s."Id" = h."ShopId"
WHERE s."Name" = '巷子龍家常菜' AND NOT s."IsDemo"
ORDER BY h."CreatedAt";

SELECT 'COMMIT;';
SQL

echo "Exported to backend/$OUT"
