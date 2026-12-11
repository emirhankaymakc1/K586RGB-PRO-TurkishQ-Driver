<#
.SYNOPSIS
    Redragon Brahma K586RGB-PRO (Turkce Q / VID_320F&PID_5000) Yazilim Yamasi
.DESCRIPTION
    Resmi Redragon K586RGB-PRO yazilimindaki varsayilan VID_0C45&PID_5004 (45 0C 04 50)
    degerlerini Turkce Q Sonix/Evision kontrolcusu olan VID_320F&PID_5000 (0F 32 00 50)
    ile degistirir ve arayuze GitHub baglantili imzayi ekler.

    Duzenleyen: Emirhan KAYMAKCiOGLU
    GitHub    : https://github.com/emirhankaymakc1
#>

param(
    [string]$InstallDir = ""
)

$ErrorActionPreference = "Stop"

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " Redragon Brahma K586RGB-PRO (TR-Q) VID/PID Yamasi" -ForegroundColor Cyan
Write-Host " Duzenleyen: Emirhan KAYMAKCiOGLU" -ForegroundColor Yellow
Write-Host " GitHub    : https://github.com/emirhankaymakc1" -ForegroundColor Yellow
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host ""

# Yonetici yetkisi kontrolu (Program Files (x86) yazma izni icin)
$principal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Host "[*] Yonetici izni isteniyor..." -ForegroundColor Yellow
    $argList = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    if ($InstallDir) { $argList += " -InstallDir `"$InstallDir`"" }
    Start-Process -FilePath "powershell.exe" -ArgumentList $argList -Verb RunAs -Wait
    exit $LASTEXITCODE
}

# Kurulu klasoru otomatik bul
$candidates = @(
    $InstallDir,
    "C:\Program Files (x86)\Redragon K586RGB-PRO Mechanical Keyboard",
    "C:\Program Files (x86)\Redragon K586RGB-PRO Keyboard",
    "C:\Program Files\Redragon K586RGB-PRO Mechanical Keyboard",
    "C:\Program Files\Redragon K586RGB-PRO Keyboard"
) | Where-Object { $_ -and (Test-Path $_) }

$targetDir = $candidates | Select-Object -First 1

if (-not $targetDir) {
    Add-Type -AssemblyName System.Windows.Forms
    $dlg = New-Object System.Windows.Forms.FolderBrowserDialog
    $dlg.Description = "Redragon K586RGB-PRO kurulu klasorunu secin"
    if ($dlg.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
        $targetDir = $dlg.SelectedPath
    } else {
        Write-Host "[!] Klasor secilmedi, cikiliyor." -ForegroundColor Red
        exit 1
    }
}

$exeFile = Get-ChildItem -Path $targetDir -Filter "Redragon K586RGB-PRO*.exe" |
    Where-Object { $_.Name -notlike "*.bak" -and $_.Name -notlike "unins*" } |
    Select-Object -First 1

if (-not $exeFile) {
    Write-Host "[!] Hedef klasorde Redragon K586RGB-PRO .exe dosyasi bulunamadi: $targetDir" -ForegroundColor Red
    Read-Host "Devam etmek icin Enter'a basin"
    exit 1
}

Write-Host "[+] Hedef dosya: $($exeFile.FullName)" -ForegroundColor Green

# Calisan Redragon sureclerini kapat
Get-Process -Name "Redragon*" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 500

# Yedek al
$bakPath = "$($exeFile.FullName).bak"
if (-not (Test-Path $bakPath)) {
    Copy-Item -Path $exeFile.FullName -Destination $bakPath -Force
    Write-Host "[+] Yedek olusturuldu: $bakPath" -ForegroundColor Green
}

# Binary VID/PID yamasi: 45 0C 04 50 (0C45:5004) -> 0F 32 00 50 (320F:5000)
[byte[]]$bytes = [System.IO.File]::ReadAllBytes($bakPath)
$count = 0
for ($i = 0; $i -le $bytes.Length - 4; $i++) {
    if ($bytes[$i] -eq 0x45 -and $bytes[$i+1] -eq 0x0C -and $bytes[$i+2] -eq 0x04 -and $bytes[$i+3] -eq 0x50) {
        $bytes[$i]   = 0x0F
        $bytes[$i+1] = 0x32
        $bytes[$i+2] = 0x00
        $bytes[$i+3] = 0x50
        $count++
    }
}

if ($count -eq 0) {
    Write-Host "[!] 45 0C 04 50 deseni bulunamadi. Dosya zaten yamali veya farkli surum olabilir." -ForegroundColor Yellow
} else {
    [System.IO.File]::WriteAllBytes($exeFile.FullName, $bytes)
    Write-Host "[+] $count adet VID/PID kaydi basariyla yamalandi (320F:5000)." -ForegroundColor Green
}

# Arayuz imzasi ve tiklanabilir GitHub baglantisi
$skinsDir = Join-Path $targetDir "Skins"
$bgPath = Join-Path $skinsDir "main_normal.jpg"
$iniPath = Join-Path $skinsDir "Main.ini"

if (Test-Path $bgPath) {
    $bgBak = "$bgPath.bak"
    if (-not (Test-Path $bgBak)) { Copy-Item $bgPath $bgBak -Force }
    Add-Type -AssemblyName System.Drawing
    $srcImg = [System.Drawing.Image]::FromFile($bgBak)
    $bmp = New-Object System.Drawing.Bitmap($srcImg.Width, $srcImg.Height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::ClearTypeGridFit
    $g.DrawImage($srcImg, 0, 0, $srcImg.Width, $srcImg.Height)
    $srcImg.Dispose()

    $font = New-Object System.Drawing.Font("Segoe UI", 9.5, [System.Drawing.FontStyle]::Bold)
    $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(220, 220, 220))
    $text = "D$([char]0x00FC)zenleyen: Emirhan KAYMAK$([char]0x00C7)IO$([char]0x011E)LU"
    $g.DrawString($text, $font, $brush, 465, 592)

    $font.Dispose()
    $brush.Dispose()
    $g.Dispose()
    $bmp.Save($bgPath, [System.Drawing.Imaging.ImageFormat]::Jpeg)
    $bmp.Dispose()
    Write-Host "[+] Arayuz gorseline imza eklendi." -ForegroundColor Green
}

if (Test-Path $iniPath) {
    $iniBak = "$iniPath.bak"
    if (-not (Test-Path $iniBak)) { Copy-Item $iniPath $iniBak -Force }
    $iniText = Get-Content -Path $iniBak -Raw
    $iniText = $iniText -replace "(?m)^Link\s*=.*$", "Link = https://github.com/emirhankaymakc1"
    if ($iniText -notmatch "(?m)^DEARMO_LINK\s*=") {
        $iniText = $iniText -replace "(?m)^(\[BUTTONINFO\])", "`$1`r`nDEARMO_LINK = 465,588,275,24,`"GitHub`""
    }
    [System.IO.File]::WriteAllText($iniPath, $iniText, [System.Text.Encoding]::Unicode)
    Write-Host "[+] Tiklanabilir GitHub baglantisi eklendi (https://github.com/emirhankaymakc1)." -ForegroundColor Green
}

Write-Host ""
Write-Host "[OK] Tum islemler tamamlandi!" -ForegroundColor Cyan
$launch = Read-Host "Programi simdi baslatmak ister misiniz? (E/H)"
if ($launch -match "^[EeYy]") {
    Start-Process -FilePath $exeFile.FullName -WorkingDirectory $targetDir
}
