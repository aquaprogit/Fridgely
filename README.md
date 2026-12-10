# Fridgely

Food inventory with expiry reminders, plus family recipes.

## Requirements

- .NET 10 SDK
- Node.js 24
- Docker

## Run the server

```bash
docker compose up -d
dotnet run --project server/Fridgely.Api
```

The API listens on http://localhost:5127. Check it at `/health` and `/health/ready`.

## Run the mobile app

```bash
cd mobile
npm install
npx expo start
```

## Test

```bash
dotnet test server/Fridgely.sln
cd mobile
npm run lint
npx tsc --noEmit
```
