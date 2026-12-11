# Fridgely

Food inventory with expiry reminders, plus family recipes.

## Requirements

- .NET 10 SDK
- Node.js 24
- Docker

## Run the server

```bash
docker compose up -d
dotnet tool restore
dotnet ef database update --project server/Fridgely.Api
dotnet run --project server/Fridgely.Api
```

The API listens on http://localhost:5127. Check it at `/health` and `/health/ready`.

## API

Sign-in is ASP.NET Core Identity under `/auth`: `POST /auth/register` and `POST /auth/login` take `email` and `password` (8 characters or more), and `POST /auth/refresh` renews a token. Send the access token as `Authorization: Bearer <token>`. No email is sent yet, so password reset does not work.

| Request | Purpose |
| --- | --- |
| `POST /families` `{ "name" }` | Create a family and join it |
| `POST /families/join` `{ "inviteCode" }` | Join a family |
| `GET /families/current` | Your family, its members and invite code (404 if none) |
| `GET /products/{barcode}` | Look a barcode up (404 if unknown) |
| `GET /inventory` | Your family's food, soonest expiry first |
| `GET /inventory/{id}` | One item, with the product's nutrition |
| `PUT /inventory/{id}` `{ "barcode", "expiresOn", "quantity" }` | Add an item under an ID the app chooses; safe to repeat |
| `PATCH /inventory/{id}` `{ "expiresOn", "quantity" }` | Change an item |
| `DELETE /inventory/{id}?reason=used\|discarded` | Remove an item, noting whether it was eaten or thrown away |
| `PUT /inventory/{id}/uses/{useId}` `{ "amount" }` | Use part of an item under an ID the app chooses; safe to repeat |
| `DELETE /inventory/{id}/uses/{useId}` | Undo a use |
| `PUT /devices` `{ "token", "timeZone" }` | Send your reminders to this phone (an Expo push token) |
| `DELETE /devices?token=` | Stop sending them |

An item's `quantity` counts packages, and a fraction is an opened one: `1.75` is one full package and one three quarters full. A use subtracts its `amount` in packages, so `0.5` is half a package; using more than is left uses the item up and removes it. Uses by several family members at once all count.

Product names come from [Open Food Facts](https://world.openfoodfacts.org) (data under the ODbL) and are kept in our database after the first lookup, with the package amount in g or ml, the Nutri-Score and nutrition per 100 g or 100 ml, where Open Food Facts has them. Products saved before nutrition was kept get it when an item is first opened in detail. Open Food Facts allows 15 lookups a minute per server and asks for a contact in the `User-Agent`: set `OpenFoodFacts:UserAgent`, for example `Fridgely/0.1 (contact@example.com)`.

## Expiry reminders

Once a day, from 09:00 in the family's time zone, the server sends one notification listing food that expires within 3 days. Each item is mentioned then and again on its last day. Change this with `Reminders:Hour` and `Reminders:DaysBefore`; `Reminders:Enabled=false` turns it off. If the server is off at 09:00, the reminder goes out when it next runs that day.

Notifications go through [Expo's push service](https://docs.expo.dev/push-notifications/sending-notifications/). Set `Expo:AccessToken` only if enhanced push security is on for the Expo project.

### Setting up push on a phone

Without this the app works, but gets no reminders. Android needs a development build, because Expo Go cannot receive push there. An iPhone needs a paid Apple Developer account.

The app is already linked to its Expo project (`extra.eas.projectId` in `app.json`). For Android:

1. In a [Firebase](https://console.firebase.google.com) project, add an Android app with the package name `com.aquaprogit.fridgely`. Save its `google-services.json` in `mobile/` and set `expo.android.googleServicesFile` to `./google-services.json` in `app.json`.
2. In Firebase, under Project settings > Service accounts, generate a private key. Upload it at expo.dev under the project's Credentials, as the [FCM V1 service account key](https://docs.expo.dev/push-notifications/fcm-credentials/). It is a secret: do not commit it.
3. In `mobile/`, run `npx eas-cli@latest build --platform android --profile development` and install the APK on the phone.
4. Run `npx expo start` and open the project in the installed Fridgely app.

An iPhone also needs a paid Apple Developer account.

To try it without waiting for the morning, add an item that expires today and start the server with `Reminders__Hour=0`. A family gets one reminder a day.

## Run the mobile app

```bash
cd mobile
npm install
npx expo start
```

### Preview in a browser

With the server running, `npm run web` in `mobile/` opens the same screens at http://localhost:8081 and reloads as the code changes. Use the browser's device toolbar (F12, then Ctrl+Shift+M) for a phone-sized view. Camera and other device features still need checking on a phone.

### Run on a phone

Connect the phone to the same Wi-Fi as the computer and start the server so the network can reach it:

```bash
dotnet run --project server/Fridgely.Api --launch-profile lan
```

Then run `npx expo start --go` in `mobile/` and open the QR code with Expo Go. The app finds the server on the computer that runs Expo; set `EXPO_PUBLIC_API_URL` to use another one. Expo Go from the app store runs the project (it asks you to sign in to an Expo account).

If the app says it cannot reach the server, Windows Firewall is blocking port 5127. Allow it for devices on your own network, from PowerShell run as administrator:

```powershell
New-NetFirewallRule -DisplayName "Fridgely API (dev)" -Direction Inbound -Protocol TCP -LocalPort 5127 -RemoteAddress LocalSubnet -Action Allow
```

If the PC has several network adapters (a VPN, for example) and Expo picks the wrong one, set `REACT_NATIVE_PACKAGER_HOSTNAME` to the PC's Wi-Fi address before `npx expo start`.

## Test

The server tests start their own PostgreSQL container, so Docker has to be running.

```bash
dotnet test server/Fridgely.sln
cd mobile
npm run lint
npx tsc --noEmit
```
