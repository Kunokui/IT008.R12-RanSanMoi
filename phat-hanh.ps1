# Tạo bản phát hành Rắn Săn Mồi chạy được trên máy KHÔNG cài .NET (self-contained, Windows 64-bit).
# Chạy ở thư mục gốc repo:  powershell -ExecutionPolicy Bypass -File .\phat-hanh.ps1
# Kết quả: publish\RanSanMoi-win-x64\ (SnakeGame.exe + Resources\Audio\) và publish\RanSanMoi-win-x64.zip
# Lần đầu, dotnet tự tải gói runtime .NET cho win-x64 từ nuget.org (khoảng 90 MB, chỉ tải một lần).

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$out = Join-Path $root 'publish\RanSanMoi-win-x64'
$zip = Join-Path $root 'publish\RanSanMoi-win-x64.zip'

if (Test-Path $out) { Remove-Item -Recurse -Force $out }
if (Test-Path $zip) { Remove-Item -Force $zip }

dotnet publish (Join-Path $root 'game\SnakeGame\SnakeGame.csproj') `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true -p:DebugType=None `
    -o $out
if ($LASTEXITCODE -ne 0) { throw "dotnet publish lỗi (mã $LASTEXITCODE)." }

$audio = Join-Path $out 'Resources\Audio'
$sounds = @(Get-ChildItem $audio -Filter *.wav | Where-Object Name -notlike 'music-*').Count
if ($sounds -lt 8) { throw "Thiếu file âm thanh: chỉ có $sounds/8 file tiếng trong Resources\Audio." }
$music = @(Get-ChildItem $audio -Filter 'music-*').Count
if ($music -lt 4) { throw "Thiếu nhạc nền: chỉ có $music/4 file music-* trong Resources\Audio." }

Compress-Archive -Path (Join-Path $out '*') -DestinationPath $zip
Write-Host "Xong: $out"
Write-Host "File nén để gửi: $zip ($([math]::Round((Get-Item $zip).Length / 1MB, 1)) MB)"
