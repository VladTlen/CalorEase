# CalorEase — Agent Rules

## Hard rules (never break without explicit approval)
- Do NOT modify `CalorEase.Desktop/`, `Receipts/*Parser*`, EF migrations, or unit-conversion logic.
- No secrets in `appsettings*.json`, `launchSettings.json`, or any tracked file; use env vars or User Secrets.
- Do NOT recreate `Core/Contracts.csproj` — deleted intentionally.
- Do NOT add `UserId` / auth / multi-tenancy without an approved plan — the project is single-user today.
- Do NOT move `EmailFetchWorker` out of API into a separate project unless asked.
- The bot does NOT call the API over HTTP; it reads PostgreSQL directly.
- The bot does NOT fetch mail; only `EmailFetchWorker` (inside API) does.

## Commands
- Build: `dotnet build CalorEase.slnx`
- Build in DeepSeek Harness (MSBuild workaround, required):
  `DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER=1 AVALONIA_TELEMETRY_OPTOUT=1 dotnet build CalorEase.slnx -m:1 -nodeReuse:false -p:UseSharedCompilation=false`
- Tests: `dotnet test` — may fail in harness with VSTest Win32Exception; build-only is acceptable.

## Project layout (actual, TFM = net10.0)
- `Application/` — DTOs, interfaces, services
- `Domain/` — entities, enums
- `Infrastucture/` — EF DbContext, repositories, seeders
  (NOTE: spelled "Infrastucture", not "Infrastructure" — match the real folder)
- `Infrastucture.Mail/` — IMAP fetcher (MailKit; `IAsyncDisposable`)
- `Products/` — ProductMatcher, ProductNameNormalizer
- `Receipts/` — parsers (Kontur, LifeMart, Pyaterochka) + resolver
- `Shared/` — cross-cutting DTOs
- `CalorEase/` — Web API (controllers, EmailFetchWorker, SyncState)
- `CalorEase.TelegramBot/` — Telegram bot (console, long polling)
- `CalorEase.Desktop/` — Avalonia UI + local SQLite (`ConsumptionRecord` lives here only)
- `Products.Tests/`, `Receipts.Tests/` — tests

## Env vars
- API: `POSTGRES_CONNECTION_STRING`, `GMAIL_APP_PASSWORD`, `EMAIL_ENCRYPTION_KEY`, `OPENROUTER_API_KEY`, `OPENROUTER_MODEL`, `TAVILY_API_KEY`
- Bot: `POSTGRES_CONNECTION_STRING`, `TELEGRAM_BOT_TOKEN`, `TELEGRAM_ALLOWED_CHAT_IDS`
- `.env.example` documents all of them; `.env` and `launchSettings.json` are gitignored.

## API specifics
- `EmailFetchWorker` is a `BackgroundService` INSIDE the API process. First tick on startup, then every `Email:FetchIntervalMinutes` (default 15).
- `ProductCandidateCollectorWorker` runs every 10 minutes by default and fills `ProductCandidates` from `ReceiptItems` with `ProductId = null`.
- Non-food names are filtered by `IProductFoodFilter`; existing non-food candidates are set to `Ignored` and hidden from `/unmatched`.
- `ProductFillerWorker` runs every 10 minutes by default, uses OpenRouter + Tavily, and auto-creates `Product` only when all four macros and the unit are complete; `0` is valid, `null` means `NeedsReview`. Filled candidates store `SourceUrl`, `LookupModel`, `Confidence`, and `FilledAt` for audit.
- `ProductMatcher` checks exact alias → exact base name without package size/fat → fuzzy match with mandatory fat/package compatibility and score margin. Ambiguous or conflicting matches return no match; the item goes to the Filler/NeedsReview path instead of being linked to a lookalike.
- Web OAuth onboarding is served by the API: `/account`, `/auth/google/login`, `/auth/google/callback`, `/auth/google/mail`, `/auth/google/mail/callback`. Google mail uses Gmail API with `https://www.googleapis.com/auth/gmail.readonly`; refresh tokens are encrypted in `EmailAccounts`. App-password accounts still use IMAP.
- Groups are modeled by `UserEntity.GroupId` and `EmailAccountEntity.GroupId`; one user belongs to one group, one email belongs to one group.
- `.env` is loaded at API startup from the current directory or its parents; values already present in the process environment win.
- `GET /api/sync/status` → `{ lastFetchAt, lastErrorAt, lastErrorMessage, totalFetches, failedFetches, isStale }` (backed by `SyncState` singleton).
- `POST /api/processing/process` — manual fetch/parse/match trigger.
- `POST /api/processing/rematch` — re-run matcher on unmatched items.

## Web UI specifics
- Blazor Web App is hosted inside the API. Protected pages: `/dashboard`, `/receipts`, `/settings`, `/analytics`, `/products`, `/products/{id:guid}`.
- `/analytics` compares only exact product + normalized unit (kg/l/piece), shows movement, spread, store differences and month-over-month basket coverage.
- Cookie authentication is shared with `/account` and Google OAuth.
- `UserProfiles` stores weight/height/age/activity/goal and user-editable daily targets.
- `Receipts.IsDeleted`/`DeletedAt` implement soft delete; `StoreName` is parsed for Pyaterochka receipts.
- `ProductCategoryClassifier` provides automatic category fallback; product detail allows manual category editing.
- `ProductCatalogService` builds the catalog and purchase summaries; product detail combines KBJU, category, price history and store data.

## Bot specifics
- Console app, net10.0, Telegram.Bot long polling.
- Commands: `/start`, `/help`, `/month` (current calendar month, average per elapsed day; inline month buttons), `/last30` (last 30 days, /30), `/weekly` (last 7 days, /7), `/date YYYY-MM-DD` (receipts for the date; no argument — today), `/receipts` (last month from today), `/receipts_calendar [YYYY-MM]` (calendar month), `/unmatched` (unmatched product queue), `/filled [N]` (last filled products with source/model/confidence, default 10). Reports assume purchased = eaten and exclude unmatched/no-KBJU items from the nutrition total.
- Empty `TELEGRAM_ALLOWED_CHAT_IDS` = bot stays silent by design (warn in log is not a bug).

## Known traps (ask before fixing inline)
1. **Unit conversion is inconsistent.** `PurchasesController.GetPurchases` treats `"кг"` as-is (no ×1000), `ConvertToBase` does ×1000. Do NOT "fix" one side — Desktop and bot depend on current (buggy) numbers. Fix requires golden tests + `QuantityConverter`.
2. **`DatabaseSeeder.SeedAsync` runs on every API start** and overwrites `Products` (DisplayName, NameAliases, IsIgnored, Kcal/Protein/Fat/Carb, UnitSize, DefaultUnit, ShelfLifeDays, UpdatedAt, IsActive, ProductNutrients) and `Nutrients`. User edits to products roll back on next API restart. Product decision, not a code bug.
3. **Nutrients are stored twice**: denormalized `ProductEntity.Kcal/Protein/Fat/Carb` AND normalized `ProductNutrientEntity` rows. Unknown which is canonical. Ask before writing to either.
4. **Failed receipts are lost.** `ReceiptProcessingService` logs `LogWarning` on parse failures but marks the message as processed anyway. Worker will not retry. Awaiting `Status` field + migration.
5. **`ProductEntity.NameAliases` (jsonb `List<string>`) has no `ValueComparer`** — EF won't detect in-place list mutations. Warning is in EF logs.
6. **`Consumption` exists only in Desktop SQLite** (`CalorEase.Desktop.Models.ConsumptionRecord`). Not on server. Bot must never read it; `/month` uses receipts.

## When in doubt
Ask ONE clarifying question before writing code. Do not invent file paths — see "Project layout" above.