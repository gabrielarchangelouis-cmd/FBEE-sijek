# Docker quick start

## 1) API + SQL Server (deployment)

From repo root:

```powershell
$env:MSSQL_SA_PASSWORD="YourStrongPassword!123"
docker compose up -d --build
```

API will be available at:

- `http://localhost:5240`

Stop:

```powershell
docker compose down
```

Stop and remove DB volume:

```powershell
docker compose down -v
```

## 2) Build Flutter APK with Docker

From repo root:

```powershell
.\SIJEK.Api\sijek_mobile\build-apk-docker.ps1 -Mode release
```

Output APK:

- `SIJEK.Api\sijek_mobile\build\app\outputs\flutter-apk\app-release.apk`

For debug APK:

```powershell
.\SIJEK.Api\sijek_mobile\build-apk-docker.ps1 -Mode debug
```
