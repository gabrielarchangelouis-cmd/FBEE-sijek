param(
    [ValidateSet("debug", "release")]
    [string]$Mode = "release",
    [string]$FlutterImage = "ghcr.io/cirruslabs/flutter:stable"
)

$ErrorActionPreference = "Stop"

$projectDir = $PSScriptRoot
$buildCommand = if ($Mode -eq "debug") { "flutter build apk --debug" } else { "flutter build apk --release" }

Write-Host "Using image: $FlutterImage"
Write-Host "Building APK ($Mode) in Docker..."

docker run --rm `
  -v "${projectDir}:/app" `
  -w /app `
  $FlutterImage `
  bash -lc "flutter pub get && $buildCommand"

if ($LASTEXITCODE -ne 0) {
    throw "Docker APK build failed."
}

$apkPath = if ($Mode -eq "debug") {
    Join-Path $projectDir "build\app\outputs\flutter-apk\app-debug.apk"
} else {
    Join-Path $projectDir "build\app\outputs\flutter-apk\app-release.apk"
}

Write-Host "APK generated at: $apkPath"
