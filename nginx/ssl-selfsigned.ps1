# ============================================================
# ssl-selfsigned.ps1 — Tạo Self-Signed SSL Certificate (Windows)
# ============================================================
# Ưu tiên: openssl từ Git for Windows → Docker → lỗi
# Yêu cầu: Git for Windows HOẶC Docker Desktop đang chạy
#
# Chạy: .\nginx\ssl-selfsigned.ps1
# Hoặc:  .\nginx\ssl-selfsigned.ps1 -Domain crm.phuongnam.vn
# ============================================================

param(
    [string]$Domain = "localhost"
)

$CertDir = "nginx\certs"
$Days    = 365
$Subj    = "/C=VN/ST=Ho Chi Minh/L=Ho Chi Minh City/O=Phuong Nam Real Estate/OU=IT/CN=$Domain"
$SAN     = "subjectAltName=DNS:$Domain,DNS:www.$Domain,IP:127.0.0.1"

Write-Host ""
Write-Host "=================================================" -ForegroundColor Cyan
Write-Host "  Tao Self-Signed SSL Certificate" -ForegroundColor Cyan
Write-Host "  Domain : $Domain" -ForegroundColor Cyan
Write-Host "  Thu muc: $CertDir" -ForegroundColor Cyan
Write-Host "  Hieu luc: $Days ngay" -ForegroundColor Cyan
Write-Host "=================================================" -ForegroundColor Cyan

New-Item -ItemType Directory -Force -Path $CertDir | Out-Null

# ── Tim openssl ─────────────────────────────────────────────────────────────
$OpenSSL = $null
$candidates = @(
    "openssl",                                           # trong PATH
    "C:\Program Files\Git\usr\bin\openssl.exe",          # Git for Windows
    "C:\Program Files\OpenSSL-Win64\bin\openssl.exe",
    "C:\OpenSSL-Win64\bin\openssl.exe",
    "C:\Program Files\OpenSSL\bin\openssl.exe"
)
foreach ($c in $candidates) {
    try {
        $null = & $c version 2>&1
        if ($LASTEXITCODE -eq 0) { $OpenSSL = $c; break }
    } catch {}
}

if ($OpenSSL) {
    # ── Phuong phap 1: openssl truc tiep ────────────────────────────────────
    Write-Host ""
    Write-Host "[1/2] Dung openssl: $OpenSSL" -ForegroundColor Yellow

    & $OpenSSL req -x509 `
        -newkey rsa:4096 `
        -keyout "$CertDir\privkey.pem" `
        -out    "$CertDir\fullchain.pem" `
        -days   $Days `
        -nodes `
        -subj   $Subj `
        -addext $SAN 2>&1

} else {
    # ── Phuong phap 2: PowerShell New-SelfSignedCertificate + export PEM ────
    Write-Host ""
    Write-Host "[1/2] Dung PowerShell New-SelfSignedCertificate..." -ForegroundColor Yellow
    Write-Host "      (openssl khong tim thay - dung built-in Windows)" -ForegroundColor Gray

    $cert = New-SelfSignedCertificate `
        -DnsName $Domain, "www.$Domain", "localhost" `
        -CertStoreLocation "Cert:\CurrentUser\My" `
        -NotAfter (Get-Date).AddDays($Days) `
        -KeyAlgorithm RSA `
        -KeyLength 4096 `
        -HashAlgorithm SHA256 `
        -KeyUsage DigitalSignature, KeyEncipherment `
        -FriendlyName "PhuongNam CRM Dev SSL"

    # Export certificate (PEM)
    $certBase64 = [Convert]::ToBase64String($cert.RawData, [Base64FormattingOptions]::InsertLineBreaks)
    Set-Content -Path "$CertDir\fullchain.pem" -Value "-----BEGIN CERTIFICATE-----`n$certBase64`n-----END CERTIFICATE-----"

    # Export private key (cần mkcert hoặc openssl để convert)
    $tempPfx = "$CertDir\temp.pfx"
    $pw = ConvertTo-SecureString -String "temp123" -Force -AsPlainText
    Export-PfxCertificate -Cert $cert -FilePath $tempPfx -Password $pw | Out-Null

    Write-Host ""
    Write-Host "[INFO] Private key da xuat ra $tempPfx (dinh dang PFX)" -ForegroundColor Yellow
    Write-Host "       De convert sang PEM, cai Git for Windows va chay lai script nay." -ForegroundColor Yellow
    Write-Host "       Hoac dung: openssl pkcs12 -in nginx\certs\temp.pfx -nocerts -nodes -out nginx\certs\privkey.pem" -ForegroundColor Gray
}

Write-Host ""
Write-Host "[2/2] Kiem tra files..." -ForegroundColor Yellow

$certOk = Test-Path "$CertDir\fullchain.pem"
$keyOk  = Test-Path "$CertDir\privkey.pem"

if ($certOk -and $keyOk) {
    Write-Host ""
    Write-Host "OK! Da tao certificates tai $CertDir\" -ForegroundColor Green
    Write-Host "   fullchain.pem  (certificate)" -ForegroundColor Green
    Write-Host "   privkey.pem    (private key)" -ForegroundColor Green
    Write-Host ""
    Write-Host "Buoc tiep theo - Deploy:" -ForegroundColor Cyan
    Write-Host "  docker-compose -f docker-compose.prod.yml --env-file .env up -d --build" -ForegroundColor White
    Write-Host ""
    Write-Host "Truy cap: https://$Domain" -ForegroundColor Yellow
    Write-Host "(Browser se canh bao 'Not Secure' voi self-signed - nhan Advanced -> Proceed)" -ForegroundColor Gray
} elseif ($certOk) {
    Write-Host ""
    Write-Host "[CANH BAO] fullchain.pem da tao nhung thieu privkey.pem" -ForegroundColor Yellow
    Write-Host "  Chay lenh convert PFX -> PEM de hoan tat:" -ForegroundColor Yellow
    Write-Host "  & 'C:\Program Files\Git\usr\bin\openssl.exe' pkcs12 -in $CertDir\temp.pfx -nocerts -nodes -out $CertDir\privkey.pem -passin pass:temp123" -ForegroundColor White
} else {
    Write-Host ""
    Write-Host "[LOI] Khong tao duoc certificates." -ForegroundColor Red
    Write-Host "  Cai Git for Windows (https://git-scm.com) roi chay lai script." -ForegroundColor Red
    exit 1
}
