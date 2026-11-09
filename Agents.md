# CalorEase — Agent Rules

## Hard rules (never break)
- Do NOT modify `Desktop/`, `Receipts/*Parser*`, EF migrations, or the unit-conversion logic without explicit approval.
- `Core/Contracts.csproj` is dead — do not reference it.
- No secrets in `appsettings*.json`; use env vars.

## Commands
- Build: `dotnet build CalorEase.slnx`
- Test: `dotnet test` (if test project exists)

## Architecture quick map
- API: `CalorEase.API/`
- Domain: `Domain/`
- Application: `Application/`
- Infrastructure: `Infrastructure/`
- Telegram bot (new): `CalorEase.TelegramBot/`

## API
- EmailFetchWorker работает в API, период 15 мин по умолчанию, статус — GET /api/sync/status.

## Known traps
- `Quantity / 100` logic is duplicated and inconsistent across `PurchasesController` and `DiaryViewModel`. Never "fix" it inline — extract to a converter with golden tests first.
- The seeder (`DatabaseSeeder.cs`) overwrites user edits on every API start.

## CalorEase.TelegramBot
- Console app, TFM `net10.0`, long polling via Telegram.Bot.
- Env: `TELEGRAM_BOT_TOKEN` (required), `TELEGRAM_ALLOWED_CHAT_IDS` (comma-separated; empty means the bot stays silent), `POSTGRES_CONNECTION_STRING`.
- The bot does NOT fetch mail (no `ImapMessageFetcher`/Gmail client).
- `/month` uses receipts only (`ReceiptItem`); Consumption is not read. The source label is hardcoded as "чеки покупок (куплено, не съедено)".
- No EF migrations and no schema changes in this project.