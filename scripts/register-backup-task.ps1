# ============================================================
# register-backup-task.ps1 — Dat lich backup tu dong
# ============================================================
# Chay voi quyen Admin:
#   Right-click PowerShell -> Run as Administrator
#   .\scripts\register-backup-task.ps1
# ============================================================

param(
    [string]$ProjectPath = (Get-Location).Path,
    [string]$BackupTime  = "02:00AM"
)

$TaskName   = "PhuongNam_DB_Backup"
$ScriptPath = Join-Path $ProjectPath "scripts\backup-db.ps1"

Write-Host ""
Write-Host "Dang ky Windows Scheduled Task..." -ForegroundColor Cyan
Write-Host "  Task   : $TaskName" -ForegroundColor Cyan
Write-Host "  Script : $ScriptPath" -ForegroundColor Cyan
Write-Host "  Gio    : $BackupTime moi ngay" -ForegroundColor Cyan

# Kiem tra quyen Admin
if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltinRole]::Administrator)) {
    Write-Host ""
    Write-Host "[LOI] Can chay voi quyen Administrator!" -ForegroundColor Red
    Write-Host "  Right-click PowerShell -> Run as Administrator" -ForegroundColor Yellow
    exit 1
}

$action  = New-ScheduledTaskAction `
    -Execute "powershell.exe" `
    -Argument "-NonInteractive -ExecutionPolicy Bypass -File `"$ScriptPath`"" `
    -WorkingDirectory $ProjectPath

$trigger  = New-ScheduledTaskTrigger -Daily -At $BackupTime
$settings = New-ScheduledTaskSettingsSet `
    -ExecutionTimeLimit (New-TimeSpan -Hours 1) `
    -RestartCount 2 `
    -RestartInterval (New-TimeSpan -Minutes 5)

# Xoa task cu neu co
Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue

Register-ScheduledTask `
    -TaskName $TaskName `
    -Action   $action `
    -Trigger  $trigger `
    -Settings $settings `
    -RunLevel Highest `
    -Description "Tu dong backup SQL Server PhuongNam CRM moi ngay luc $BackupTime" | Out-Null

Write-Host ""
Write-Host "OK! Da dang ky Scheduled Task thanh cong." -ForegroundColor Green
Write-Host "  Backup se tu dong chay luc $BackupTime moi ngay." -ForegroundColor Green
Write-Host "  File backup luu tai: $ProjectPath\backups\" -ForegroundColor Green
Write-Host ""
Write-Host "Quan ly task:" -ForegroundColor Cyan
Write-Host "  Xem   : Get-ScheduledTask -TaskName '$TaskName'" -ForegroundColor White
Write-Host "  Chay ngay: Start-ScheduledTask -TaskName '$TaskName'" -ForegroundColor White
Write-Host "  Xoa   : Unregister-ScheduledTask -TaskName '$TaskName'" -ForegroundColor White
