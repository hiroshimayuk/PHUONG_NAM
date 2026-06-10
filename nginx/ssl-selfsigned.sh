#!/usr/bin/env bash
# =============================================================================
# ssl-selfsigned.sh — Tạo Self-Signed SSL Certificate cho DEV/STAGING
# =============================================================================
# Dùng script này khi chưa có domain thật hoặc trong môi trường dev
# Với production có domain thật → dùng Let's Encrypt (xem README.md)
#
# Chạy: bash nginx/ssl-selfsigned.sh
# =============================================================================

set -euo pipefail

CERT_DIR="nginx/certs"
DOMAIN="${1:-localhost}"
DAYS=365

echo "================================================="
echo "  Tạo Self-Signed SSL Certificate"
echo "  Domain: $DOMAIN"
echo "  Thư mục: $CERT_DIR"
echo "  Hiệu lực: $DAYS ngày"
echo "================================================="

mkdir -p "$CERT_DIR"

# Sinh private key + certificate trong 1 lệnh
openssl req -x509 \
    -newkey rsa:4096 \
    -keyout "$CERT_DIR/privkey.pem" \
    -out    "$CERT_DIR/fullchain.pem" \
    -days   "$DAYS" \
    -nodes \
    -subj "/C=VN/ST=Ho Chi Minh/L=Ho Chi Minh City/O=Phuong Nam Real Estate/OU=IT/CN=$DOMAIN" \
    -addext "subjectAltName=DNS:$DOMAIN,DNS:www.$DOMAIN,IP:127.0.0.1"

echo ""
echo "✅ Đã tạo certificates tại $CERT_DIR/"
echo "   - fullchain.pem  (certificate)"
echo "   - privkey.pem    (private key)"
echo ""
echo "⚠️  Self-signed cert sẽ bị browser cảnh báo — chỉ dùng cho dev!"
echo "   Với production, dùng Let's Encrypt (xem nginx/README.md)"
