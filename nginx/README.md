# Nginx SSL — Hướng dẫn cài đặt HTTPS

## Môi trường Dev (Self-Signed)

### Windows (PowerShell) — Yêu cầu Docker Desktop đang chạy

```powershell
# Chạy từ thư mục gốc dự án
.\nginx\ssl-selfsigned.ps1

# Hoặc với domain cụ thể
.\nginx\ssl-selfsigned.ps1 -Domain crm.phuongnam.vn
```

### Linux / macOS

```bash
bash nginx/ssl-selfsigned.sh localhost
```

Sau đó cập nhật `docker-compose.prod.yml`:
```yaml
nginx:
  volumes:
    - ./nginx/nginx.ssl.conf:/etc/nginx/nginx.conf:ro
    - ./nginx/certs:/etc/nginx/certs:ro
  ports:
    - "80:80"
    - "443:443"
```

> ⚠️ Browser sẽ cảnh báo "Not secure" với self-signed — nhấn **Advanced → Proceed** để tiếp tục.

---

## Môi trường Production (Let's Encrypt — Miễn phí, Auto-renew)

### Bước 1: Chuẩn bị

Đảm bảo server đã có domain thật trỏ về IP server (A record DNS).

### Bước 2: Cài Certbot

```bash
# Ubuntu/Debian
sudo apt install certbot -y

# Hoặc chạy qua Docker (không cần install)
docker run --rm -p 80:80 \
  -v $(pwd)/nginx/certs:/etc/letsencrypt \
  -v $(pwd)/nginx/certbot-www:/var/www/certbot \
  certbot/certbot certonly --standalone \
  -d crm.phuongnam.vn \
  --email admin@phuongnam.vn \
  --agree-tos --non-interactive
```

### Bước 3: Copy cert vào thư mục nginx

```bash
DOMAIN="crm.phuongnam.vn"
mkdir -p nginx/certs
cp /etc/letsencrypt/live/$DOMAIN/fullchain.pem nginx/certs/fullchain.pem
cp /etc/letsencrypt/live/$DOMAIN/privkey.pem   nginx/certs/privkey.pem
chmod 600 nginx/certs/privkey.pem
```

### Bước 4: Deploy với SSL

```bash
# Tạo .env.prod với NGINX_DOMAIN
echo "NGINX_DOMAIN=crm.phuongnam.vn" >> .env.prod

docker-compose -f docker-compose.prod.yml --env-file .env.prod up -d --build
```

### Bước 5: Tự động renew cert (Crontab)

```bash
# Thêm vào crontab (renew mỗi 60 ngày)
crontab -e

# Thêm dòng này:
0 3 1 */2 * docker run --rm -p 80:80 \
  -v /path/to/project/nginx/certs:/etc/letsencrypt \
  certbot/certbot renew --quiet && \
  docker-compose -f /path/to/project/docker-compose.prod.yml restart nginx
```

---

## Cấu trúc thư mục Certificates

```
nginx/
├── certs/                    ← gitignored, chứa cert files
│   ├── fullchain.pem         ← Certificate chain
│   └── privkey.pem           ← Private key (KHÔNG share)
├── nginx.conf                ← HTTP only (dev local)
├── nginx.ssl.conf            ← HTTPS production
├── ssl-selfsigned.sh         ← Script tạo self-signed cert
└── README.md                 ← File này
```

---

## Checklist trước khi Go-Live

- [ ] Domain đã trỏ A record về IP server
- [ ] Let's Encrypt cert đã tạo và copy vào `nginx/certs/`
- [ ] `NGINX_DOMAIN` đã set trong `.env.prod`
- [ ] `docker-compose.prod.yml` dùng `nginx.ssl.conf` và port 443
- [ ] Kiểm tra HSTS header: `curl -I https://crm.phuongnam.vn`
- [ ] Test SSL grade tại: https://www.ssllabs.com/ssltest/
