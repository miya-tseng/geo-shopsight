#!/usr/bin/env bash
# 匯入「巷子龍家常菜」的真實健檢快照，不需要 SerpApi 金鑰、不花額度。可重複執行（已存在的資料會略過）。
# 預設連 docker compose 的 db；用其他 PostgreSQL 時設定 PSQL（見 export-real-shop.sh）。
set -euo pipefail

cd "$(dirname "$0")/.."

PSQL=${PSQL:-docker compose exec -T db psql -U shopsight -d shopsight}

$PSQL -v ON_ERROR_STOP=1 -q < scripts/real-shop-snapshot.sql

echo "Real shop snapshot loaded."
