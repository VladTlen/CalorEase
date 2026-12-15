# CalorEase

Личный пет-проект для учёта покупок и КБЖУ. Собирает электронные чеки из почты, разбирает их на позиции, сопоставляет продукты и показывает веб-интерфейс и Telegram-бота.

## Принцип

Проект анализирует покупки, а не съеденную еду. В отчётах предполагается, что купленное съедено. Позиции без продукта или без КБЖУ в расчёт не входят.

## Возможности

- **Dashboard** — калории, БЖУ, средние значения, прогноз, категории и график по дням с переключением «калории / сумма чеков».
- **Чеки** — поиск, фильтры, состав, редактирование позиций, удаление и восстановление.
- **Продукты** — КБЖУ, категория, история покупок, график цены.
- **Аналитика** — подорожавшие товары, разброс цен, сравнение магазинов, корзина и график цены выбранного продукта.
- **Настройки** — параметры пользователя и дневные нормы.
- **Telegram-бот** — `/month`, `/last30`, `/weekly`, `/date`, `/receipts`, `/unmatched`, `/filled`.
- **Desktop** — отдельное Avalonia-приложение с локальной SQLite-базой.

## Как работает

Почта → `EmailFetchWorker` → парсеры чеков → `ProductMatcher` → PostgreSQL → веб-интерфейс и бот.

Неуверенные совпадения продуктов не привязываются автоматически. Продукт при необходимости может быть дополнен через OpenRouter/Tavily.

## Аналитика цен

- Только точное совпадение `ProductId`.
- Цена считается за кг, литр или штуку.
- Товары дешевле 1 ₽ не сравниваются.
- Корзина сравнивается по изменению цены за единицу, а не по сумме чека.
- Скидки не парсятся.

## Стек

.NET 10, ASP.NET Core, Blazor Web App, EF Core, PostgreSQL, MailKit/Gmail API, Telegram.Bot, Avalonia, SQLite.

## Запуск

Требования: .NET 10 SDK и PostgreSQL.

```bash
cp .env.example .env
dotnet restore
dotnet build CalorEase.slnx
dotnet ef database update --project Infrastucture --startup-project CalorEase/CalorEase.WebApi.csproj
dotnet run --project CalorEase/CalorEase.WebApi.csproj
```

Открой `https://localhost:7205/dashboard`. Неавторизованных перенаправит на `/account`.

API читает `.env` автоматически. Telegram-бот читает переменные окружения процесса.

Основные переменные: `POSTGRES_CONNECTION_STRING`, `GMAIL_ADDRESS`, `GMAIL_APP_PASSWORD`, `GMAIL_SENDERS`; остальные описаны в `.env.example`.

Для OAuth включи Gmail API и `gmail.readonly`, добавь redirect URI:

- `https://localhost:7205/auth/google/callback`
- `https://localhost:7205/auth/google/mail/callback`

## Структура

- `Domain/`, `Application/` — сущности, интерфейсы и сервисы.
- `Infrastucture/` — EF Core, репозитории, миграции, сидеры.
- `Receipts/` — парсеры чеков.
- `Products/` — сопоставление продуктов.
- `CalorEase/` — API, Blazor UI и фоновые воркеры.
- `CalorEase.TelegramBot/` — Telegram-бот.
- `CalorEase.Desktop/` — Avalonia-приложение.
- `Receipts.Tests/`, `Products.Tests/` — тесты.

## Ограничения

- Скидки из чеков не распознаются.
- Неуверенные совпадения продуктов не привязываются.
- OAuth-приложение в Testing требует добавления тестовых пользователей.
- Часть полей продуктов может перезаписываться сидером при старте API.

## Безопасность

Секреты хранятся только в переменных окружения или локальном `.env`. `.env`, базы, логи и ключи добавлены в `.gitignore`. Gmail-доступ запрашивается только на чтение.
