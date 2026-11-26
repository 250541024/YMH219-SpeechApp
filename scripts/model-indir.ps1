# Vosk Türkçe konuşma tanıma modelini indirir ve "models" klasörüne açar.
# Kullanım (depo kök klasöründe):  powershell -ExecutionPolicy Bypass -File scripts\model-indir.ps1
#
# Model: vosk-model-small-tr-0.3 (~35 MB indirme, açılınca ~56 MB, Apache 2.0 lisanslı)
# Kaynak: https://alphacephei.com/vosk/models

$ErrorActionPreference = "Stop"

$modelName = "vosk-model-small-tr-0.3"
$url = "https://alphacephei.com/vosk/models/$modelName.zip"
$root = Split-Path -Parent $PSScriptRoot
$modelsDir = Join-Path $root "models"
$target = Join-Path $modelsDir $modelName
$zip = Join-Path $modelsDir "$modelName.zip"

# Modelin akustik model dosyası (eski modellerde kökte, yenilerinde "am" klasöründe)
function Test-Model([string]$dir) {
    return (Test-Path (Join-Path $dir "final.mdl")) -or (Test-Path (Join-Path $dir "am\final.mdl"))
}

if (Test-Model $target) {
    Write-Host "Model zaten indirilmiş: $target"
    exit 0
}

New-Item -ItemType Directory -Force $modelsDir | Out-Null

Write-Host "İndiriliyor: $url"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing

Write-Host "Açılıyor: $zip"
Expand-Archive -Path $zip -DestinationPath $modelsDir -Force
Remove-Item $zip

if (-not (Test-Model $target)) {
    throw "Model beklenen klasöre açılamadı: $target"
}

Write-Host "Tamamlandı. Model klasörü: $target"
