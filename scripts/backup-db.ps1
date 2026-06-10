# ============================================================
# backup-db.ps1 — Backup SQL Server Database (Windows Dev)
# ============================================================
# Dung docker exec de chay BACKUP DATABASE ben trong container
# Yeu cau: Docker Desktop dang chay + container phuongnam_db
#
# Chay thu cong: .\scripts\backup-db.ps1
# Dat lich tu dong: xem huong dan o cuoi file
# ============================================================

param(
    [string]$ContainerName = "phuongnam_db",
    [string]$Database      = "PhuongNamCRM",
    [string]$BackupDir     = "backups",
    [int]   $KeepDays      = 30    # Xoa backup cu hon N ngay
)

$Timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$BackupFile = "${Database}_${Timestamp}.bak"

Write-Host ""
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "  Backup SQL Server Database" -ForegroundColor Cyan
Write-Host "  Container : $ContainerName" -ForegroundColor Cyan
Write-Host "  Database  : $Database" -ForegroundColor Cyan
Write-Host "  File      : $BackupFile" -ForegroundColor Cyan
Write-Host "  Giu lai   : $KeepDays ngay" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan

# Tao thu muc backups neu chua co
New-Item -ItemType Directory -Force -Path $BackupDir | Out-Null

# Kiem tra container dang chay
$running = docker ps --filter "name=$ContainerName" --filter "status=running" -q 2>&1
if (-not $running) {
    Write-Host ""
    Write-Host "[LOI] Container '$ContainerName' khong chay." -ForegroundColor Red
    Write-Host "      Chay: docker-compose up -d sqlserver" -ForegroundColor Yellow
    exit 1
}

# Lay DB_PASSWORD tu .env hoac env var
$DbPassword = $env:DB_PASSWORD
if (-not $DbPassword) {
    $envFile = ".env"
    if (Test-Path $envFile) {
        $DbPassword = (Get-Content $envFile | Where-Object { $_ -match "^DB_PASSWORD=" } | Select-Object -First 1) -replace "^DB_PASSWORD=", ""
    }
}
if (-not $DbPassword) {
    $DbPassword = "PhuongNam@2025"  # fallback default
    Write-Host "[WARN] Dung mat khau mac dinh. Dat DB_PASSWORD trong .env de bao mat hon." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "[1/3] Thuc hien BACKUP DATABASE..." -ForegroundColor Yellow

# Backup vao thu muc /var/opt/mssql/data/ ben trong container (noi mssql user chac chan co quyen write)
$ContainerPath = "/var/opt/mssql/data/$BackupFile"
$SqlCmd = "BACKUP DATABASE [$Database] TO DISK = N'$ContainerPath' WITH FORMAT, INIT, COMPRESSION, STATS = 10"

docker exec $ContainerName `
    /opt/mssql-tools18/bin/sqlcmd `
    -S localhost -U sa -P $DbPassword `
    -No -Q $SqlCmd

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "[LOI] Backup that bai. Kiem tra log o tren." -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "[2/3] Copy file backup tu container sang host..." -ForegroundColor Yellow

docker cp "${ContainerName}:${ContainerPath}" "${BackupDir}\${BackupFile}"

if ($LASTEXITCODE -ne 0) {
    Write-Host "[LOI] Khong the copy backup file tu container." -ForegroundColor Red
    exit 1
}

# Xoa file tam trong container
docker exec $ContainerName rm -f $ContainerPath

$filePath = Join-Path $BackupDir $BackupFile
$fileSize = [math]::Round((Get-Item $filePath).Length / 1MB, 2)
Write-Host "  Luu tai : $filePath ($fileSize MB)" -ForegroundColor Green

Write-Host ""
Write-Host "[3/3] Don dep backup cu (> $KeepDays ngay)..." -ForegroundColor Yellow

$oldFiles = Get-ChildItem -Path $BackupDir -Filter "*.bak" |
    Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-$KeepDays) }

if ($oldFiles.Count -gt 0) {
    $oldFiles | Remove-Item -Force
    Write-Host "  Da xoa $($oldFiles.Count) file backup cu." -ForegroundColor Gray
} else {
    Write-Host "  Khong co backup cu can xoa." -ForegroundColor Gray
}

Write-Host ""
Write-Host "HOAN TAT! Backup thanh cong." -ForegroundColor Green
Write-Host "  File: $BackupDir\$BackupFile ($fileSize MB)" -ForegroundColor Green
Write-Host "  Thoi gian: $(Get-Date -Format 'dd/MM/yyyy HH:mm:ss')" -ForegroundColor Green
Write-Host ""

# ============================================================
# Dat lich tu dong voi Windows Task Scheduler:
#
# Chay 1 lan de dang ky (run as Admin):
#   $action  = New-ScheduledTaskAction -Execute "powershell.exe" `
#                -Argument "-NonInteractive -File D:\PHUONG_NAM\scripts\backup-db.ps1"
#   $trigger = New-ScheduledTaskTrigger -Daily -At "02:00AM"
#   $settings = New-ScheduledTaskSettingsSet -ExecutionTimeLimit (New-TimeSpan -Hours 1)
#   Register-ScheduledTask -TaskName "PhuongNam_DB_Backup" `
#                          -Action $action -Trigger $trigger `
#                          -Settings $settings -RunLevel Highest
# ============================================================
