#!/usr/bin/env bash
# ============================================================
# backup-db.sh — Backup SQL Server Database (Linux/Production)
# ============================================================
# Chay: bash scripts/backup-db.sh
# Dat lich: xem phan cuoi file
# ============================================================

set -euo pipefail

CONTAINER="${CONTAINER_NAME:-phuongnam_db_prod}"
DATABASE="${DB_NAME:-PhuongNamCRM}"
BACKUP_DIR="${BACKUP_DIR:-/var/backups/phuongnam}"
KEEP_DAYS="${KEEP_DAYS:-30}"
TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
BACKUP_FILE="${DATABASE}_${TIMESTAMP}.bak"

# Doc password
DB_PASS="${DB_PASSWORD:-}"
if [ -z "$DB_PASS" ] && [ -f ".env.prod" ]; then
    DB_PASS=$(grep "^DB_PASSWORD=" .env.prod | cut -d= -f2-)
fi
if [ -z "$DB_PASS" ]; then
    echo "[LOI] DB_PASSWORD chua duoc set. Dat bien moi truong hoac .env.prod"
    exit 1
fi

echo ""
echo "============================================="
echo "  Backup SQL Server Database"
echo "  Container : $CONTAINER"
echo "  Database  : $DATABASE"
echo "  File      : $BACKUP_FILE"
echo "  Giu lai   : $KEEP_DAYS ngay"
echo "============================================="

mkdir -p "$BACKUP_DIR"

echo ""
echo "[1/3] Thuc hien BACKUP DATABASE..."

CONTAINER_PATH="/var/opt/mssql/data/$BACKUP_FILE"

docker exec "$CONTAINER" \
    /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$DB_PASS" \
    -No -Q "BACKUP DATABASE [$DATABASE] TO DISK = N'$CONTAINER_PATH' WITH FORMAT, INIT, COMPRESSION, STATS = 10"

echo ""
echo "[2/3] Copy backup sang host..."
docker cp "${CONTAINER}:${CONTAINER_PATH}" "${BACKUP_DIR}/${BACKUP_FILE}"

# Xoa file tam
docker exec "$CONTAINER" rm -f "$CONTAINER_PATH"

SIZE=$(du -sh "${BACKUP_DIR}/${BACKUP_FILE}" | cut -f1)
echo "  Luu tai: ${BACKUP_DIR}/${BACKUP_FILE} ($SIZE)"

echo ""
echo "[3/3] Don dep backup cu (> $KEEP_DAYS ngay)..."
DELETED=$(find "$BACKUP_DIR" -name "*.bak" -mtime +"$KEEP_DAYS" -delete -print | wc -l)
echo "  Da xoa $DELETED file backup cu."

echo ""
echo "HOAN TAT! $(date '+%d/%m/%Y %H:%M:%S')"
echo "  File: ${BACKUP_DIR}/${BACKUP_FILE} ($SIZE)"

# ============================================================
# Dat lich tu dong voi Crontab (chay luc 2:00 AM moi ngay):
#
# crontab -e
# Them dong:
# 0 2 * * * cd /path/to/phuongnam && bash scripts/backup-db.sh >> /var/log/phuongnam-backup.log 2>&1
# ============================================================
