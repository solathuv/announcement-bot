<p align="center">
  <image width="600" src="assets/Frame.png"/>
<p/>
  
# Бот для объявлений (Announcement Bot)

## Описание

Telegram-бот для рассылки объявлений по категориям. Администраторы создают объявления для своих категорий, пользователи подписываются и получают уведомления через очередь доставки.

## Роли

### Пользователь

Может подписываться на категории и получать уведомления. Подать заявку на роль администратора.

| Команда | Описание |
|---------|----------|
| `/start` | Активация бота, отображение главного меню |
| `/profile` | Просмотр профиля и списка подписок |
| `/subscribe` | Подписка / отписка от категорий через инлайн-кнопки |
| `/list_announcement` | Просмотр последних объявлений по своим подпискам |
| `/admin_request` | Подача заявки на роль администратора |

### Администратор

Назначается SuperAdmin'ом. Создаёт объявления для назначенных категорий, управляет личными шаблонами. Может передать права другому пользователю через заявку на переназначение.

| Команда | Описание |
|---------|----------|
| `/profile` | Просмотр профиля, назначенных категорий и подписок |
| `/make_announcement` | Создать объявление (выбор категории → шаблон → текст → превью → отправка) |
| `/list_announcement` | Просмотр объявлений своих категорий со статистикой доставки |
| `/list_template` | Список своих шаблонов |
| `/add_template` | Создать шаблон с поддержкой плейсхолдеров `{Переменная}` |
| `/update_template` | Изменить название и/или текст шаблона |
| `/remove_template` | Удалить шаблон с подтверждением |
| `/admin_request` | Подать заявку на переназначение прав другому пользователю |

### Супер Администратор

Назначается через конфиг (`SuperAdmin.UserId`) при старте приложения — не может быть разжалован через бота. Управляет категориями, администраторами и заявками. Видит все объявления.

| Команда | Описание |
|---------|----------|
| `/profile` | Просмотр профиля и подписок |
| `/make_announcement` | Создать объявление для любой категории |
| `/list_announcement` | Просмотр всех объявлений со статистикой доставки |
| `/list_category` | Список всех категорий |
| `/add_category` | Добавить категорию (с проверкой уникальности) |
| `/update_category` | Переименовать категорию через инлайн-кнопки |
| `/remove_category` | Удалить категорию — подписчики уведомляются, объявления теряют привязку (CategoryId → null) |
| `/list_admin` | Список всех администраторов |
| `/remove_admin` | Понизить администратора до роли User через инлайн-кнопки |
| `/list_admin_request` | Просмотр и обработка входящих заявок |
| `/list_template` | Список своих шаблонов |
| `/add_template` | Создать шаблон |
| `/update_template` | Изменить шаблон |
| `/remove_template` | Удалить шаблон |

## Технологии

| Компонент | Технология |
|-----------|------------|
| Язык | C# / .NET 10 |
| ORM | Entity Framework Core 10 |
| База данных | PostgreSQL (Npgsql) |
| Telegram | Telegram.Bot 22.x |
| CQRS | MediatR 12.5 |
| Валидация | FluentValidation 12 |
| Хостинг | Worker Service (Long Polling, без HTTP) |


## Запуск через Docker

```bash
cp .env.example .env
# заполните BOT_TOKEN, DB_NAME, DB_USER, DB_PASSWORD (владелец),
# DB_APP_PASSWORD (роль бота) и DB_MIGRATOR_USER
docker compose up --build
```

Compose поднимает три контейнера:

- `db` — PostgreSQL 17 с volume `pgdata`; порт привязан только к `127.0.0.1:${DB_EXPOSED_PORT}` (по умолчанию `5433`) и недоступен из интернета или локальной сети;
- `migrator` — ждёт готовности БД, идемпотентно создаёт/обновляет роль приложения по `db/init/01-app-role.sql`, применяет миграции от роли-владельца схемы и завершается;
- `bot` — запускается только после успешного завершения `migrator` и работает под ролью приложения с DML-правами.

При первой инициализации пустого кластера тот же скрипт роли выполняет сам PostgreSQL через `docker-entrypoint-initdb.d`; повторный запуск мигратора обновляет пароль и права для уже существующего volume.

Все секреты передаются через `.env` и переменные окружения. `.env` и
`docker-compose.override.yml` исключены из Git. Пример настроен на локальную БД без TLS:
`DOTNET_ENVIRONMENT=Development`, `DB_SSL_MODE=Prefer`. В production используйте
`DOTNET_ENVIRONMENT=Production` и `DB_SSL_MODE=VerifyCA` или `VerifyFull`.


## Конфигурация

### Подключение к PostgreSQL

Параметры БД читаются из секции `DatabaseConfiguration` (переменные окружения `DatabaseConfiguration__*`,
User Secrets или внешний secret store). В Git хранится только `appsettings.example.json` с placeholder-значениями.

| Параметр | По умолчанию | Назначение |
|----------|--------------|------------|
| `Host` | — | Хост PostgreSQL |
| `Port` | `5432` | Порт, допустимый диапазон 1–65535 |
| `Database` | — | Имя базы |
| `Username` | — | Пользователь БД (для работы — с минимальными правами) |
| `Password` | — | Пароль, в лог не выводится |
| `SslMode` | `Prefer` | Для production обязателен `VerifyCA` или `VerifyFull` |
| `ConnectionTimeoutSeconds` | `15` | Таймаут установки соединения |
| `CommandTimeoutSeconds` | `30` | Таймаут выполнения команды |
| `Pooling` | `true` | Пул соединений |
| `ApplyMigrationsOnStartup` | `false` | Автомиграции только в Development |

Перед созданием `AppDbContext` конфигурация проверяется `DatabaseConfigurationValidator`: обязательные поля,
пустые/пробельные значения, порт, placeholder-значения (`your_*`, `change_me`, `placeholder`, `example` и т.п.),
недопустимые символы и SSL-режим. При ошибке приложение завершает запуск с понятным сообщением, не печатая пароль
или полную строку подключения.

После старта выполняется проверка доступности БД (`SELECT 1`). Если база недоступна, приложение завершается
с ненулевым кодом, а не продолжает работу в неработоспособном состоянии.

### Секреты локально

```bash
cp appsettings.example.json src/AnnouncementBot.Presentation/appsettings.json
dotnet user-secrets init --project src/AnnouncementBot.Presentation
dotnet user-secrets set "DatabaseConfiguration:Host" "localhost" --project src/AnnouncementBot.Presentation
dotnet user-secrets set "DatabaseConfiguration:Database" "announcement_bot" --project src/AnnouncementBot.Presentation
dotnet user-secrets set "DatabaseConfiguration:Username" "announcement_bot" --project src/AnnouncementBot.Presentation
dotnet user-secrets set "DatabaseConfiguration:Password" "<пароль>" --project src/AnnouncementBot.Presentation
dotnet user-secrets set "BotConfiguration:Token" "<токен>" --project src/AnnouncementBot.Presentation
```

В production те же значения передаются переменными окружения, например
`DatabaseConfiguration__Host`, `DatabaseConfiguration__Password`, `BotConfiguration__Token`.
`appsettings.json` не версионируется; в репозитории остаётся только example-файл.

### Миграции

Для команд `dotnet ef` design-time подключение задаётся только через переменную окружения
`ANNOUNCEMENT_BOT_CONNECTION`; пароль в исходниках не хранится.

```bash
export ANNOUNCEMENT_BOT_CONNECTION="Host=localhost;Database=announcement_bot;Username=announcement_bot;Password=..."
dotnet ef migrations add <Name> \
  --project src/AnnouncementBot.Infrastructure \
  --startup-project src/AnnouncementBot.Presentation \
  --output-dir Migrations
```

Применение миграций:

```bash
dotnet run --project src/AnnouncementBot.Presentation -- --migrate
```

В production миграции запускаются контролируемо (отдельным шагом деплоя или флагом `--migrate`).
Автоматическое применение при каждом старте (`ApplyMigrationsOnStartup`) работает только в Development.

### Минимальные права PostgreSQL

Не используйте суперпользователя (`postgres`) для работы бота. Скрипт `db/init/01-app-role.sql`
создаёт или обновляет роль приложения (`DB_USER`) с правами только на `SELECT/INSERT/UPDATE/DELETE`
и последовательности, без `SUPERUSER`, `CREATEDB` и `CREATEROLE`. Скрипт идемпотентен и выполняется:

- PostgreSQL при первой инициализации пустого кластера через `docker-entrypoint-initdb.d`;
- контейнером `migrator` при каждом запуске, до применения миграций.

Для внешней БД выполните скрипт вручную от роли-владельца схемы:

```bash
PGHOST=<host> PGUSER=<owner> PGPASSWORD=<owner-password> PGDATABASE=<db> \
DB_NAME=<db> DB_USER=announcement_bot DB_APP_PASSWORD=<app-password> \
psql -v ON_ERROR_STOP=1 -f db/init/01-app-role.sql
```

Миграции применяет роль `DB_MIGRATOR_USER` (владелец схемы с DDL-правами), а бот подключается
под `DB_USER` / `DB_APP_PASSWORD`. Роль бота не должна владеть таблицами и не должна иметь прав на изменение схемы.

### Тесты

```bash
dotnet test Announcementbot.slnx
```

Тесты покрывают `DatabaseConfigurationValidator`, ограничения длины пользовательских строк, экранирование HTML
и соответствие ограничений EF-модели значениям `FieldLimits`.


## Архитектура

Чистая архитектура (Clean Architecture) + CQRS через MediatR.

```
AnnouncementBot/
├── src/
│   ├── AnnouncementBot.Domain/              # Сущности, перечисления, интерфейсы репозиториев
│   │   ├── Constraints/                     # FieldLimits — единые лимиты строк
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Interfaces/
│   │
│   ├── AnnouncementBot.Application/         # Бизнес-логика, команды, запросы, DTOs
│   │   ├── Commands/
│   │   │   ├── AdminRequests/
│   │   │   ├── Announcements/
│   │   │   ├── Categories/
│   │   │   ├── Subscriptions/
│   │   │   ├── Templates/
│   │   │   └── Users/
│   │   ├── Common/
│   │   │   ├── Behaviors/                   # ValidationBehavior, AuditLogBehavior
│   │   │   ├── Interfaces/                  # IAuditableRequest, IConditionalAudit
│   │   │   └── Validation/                  # NotBlank и общие правила FluentValidation
│   │   ├── DTOs/
│   │   ├── Queries/
│   │   └── Validators/
│   │
│   ├── AnnouncementBot.Infrastructure/      # БД, репозитории, фоновые сервисы
│   │   ├── BackgroundServices/
│   │   │   ├── AnnouncementDeliveryWorker   # Рассылка (каждые N минут, до 3 попыток)
│   │   │   └── AnnouncementCleanerWorker    # Удаление устаревших объявлений (30 дней)
│   │   ├── Configurations/                  # BotConfiguration, SuperAdminConfiguration, DatabaseConfiguration
│   │   ├── Migrations/                      # EF Core migrations
│   │   └── Persistence/
│   │       ├── Configurations/              # EF Core entity configurations
│   │       ├── Repositories/
│   │       ├── AppDbContext.cs
│   │       ├── DatabaseInitializer.cs       # Проверка доступности БД и применение миграций
│   │       └── UnitOfWork.cs
│   │
│   └── AnnouncementBot.Presentation/        # Telegram-слой, точка входа
│       ├── Middlewares/                      # ExceptionHandling, UserRegistration, Authorization
│       └── Telegram/
│           ├── Callbacks/                    # ICallbackHandler реализации
│           ├── Commands/                     # IBotCommand реализации
│           ├── FSM/                          # Состояния диалогов (In-Memory FSM)
│           │   └── States/
│           ├── Keyboards/
│           ├── UpdateHandler.cs
│           └── TelegramBotWorker.cs
│
├── tests/
│   └── AnnouncementBot.Tests/               # xUnit: конфигурация, валидация, EF-модель
├── docs/
│   ├── specification.md
│   ├── database.md
│   └── database.dbml
│
├── assets/
├── appsettings.example.json
├── .env.example
├── .editorconfig
├── .dockerignore
├── docker-compose.yml
├── db/init/01-app-role.sql                # идемпотентная роль приложения
├── src/Dockerfile
├── src/migrate.sh                         # psql + --migrate для контейнера migrator
├── .github/workflows/                      # CI и REUSE
├── CONTRIBUTING.md
├── LICENSES/MIT.txt
├── .gitignore
├── README.md
└── Announcementbot.slnx
```

### Ключевые паттерны

**CQRS + MediatR** — каждая операция — отдельный Command или Query класс. Pipeline behaviors (`ValidationBehavior` → `AuditLogBehavior`) оборачивают все `IRequest<TResponse>` команды.

**IBotCommand / ICallbackHandler** — каждая Telegram-команда и каждый тип callback'а — отдельный класс. `UpdateHandler` роутит входящие события к нужному обработчику.

**In-Memory FSM** — многошаговые диалоги (создание объявления, заявки, шаблонов) хранятся как `IConversationState` в `ConversationStateStorage` (Singleton). Scope-зависимости получаются через `IServiceScopeFactory`.

**AuditLog через pipeline** — все команды, реализующие `IAuditableRequest` и `IRequest<TResponse>`, автоматически пишут запись в `AuditLogs` через `AuditLogBehavior` после выполнения. Важно: команды должны наследовать `IRequest<Unit>` (явный generic), а не `IRequest` (non-generic) — иначе MediatR не включает их в pipeline behaviors.


## Flow команд

### `/start`
- Регистрирует пользователя (если не существует) через `UserRegistrationMiddleware`
- Показывает главное меню с кнопками в зависимости от роли

### `/profile`
- Отображает ID, username, роль
- Для User: список подписанных категорий
- Для Admin: назначенные категории + подписки
- Для SuperAdmin: подписки + обновляет Reply-клавиатуру

### `/subscribe`
- Показывает все категории инлайн-кнопками
- 🔔 отмечены уже подписанные
- Нажатие переключает подписку (`ToggleSubscriptionCommand`) и обновляет кнопки на месте

### `/make_announcement`
1. Выбор категории инлайн-кнопками (доступные администратору/все для SA)
2. Выбор шаблона инлайн-кнопками или "Без шаблона"
3. Поочерёдный ввод значений для плейсхолдеров `{Переменная}`
4. Предпросмотр готового текста с кнопками "✅ Отправить" / "❌ Отмена"
5. `CreateAnnouncementCommand` — сохраняет объявление и создаёт `DeliveryStatus` для всех подписчиков

### `/remove_category`
1. Выбор категории инлайн-кнопками
2. Диалог подтверждения показывает количество подписчиков
3. При подтверждении — категория удаляется, `CategoryId` в объявлениях становится `null`, все подписчики получают уведомление в личку

### `/admin_request`
- **User** → подаёт заявку на назначение (Assignment): вводит причину
- **Admin** → подаёт заявку на переназначение (Reassignment): вводит целевого пользователя (ID или @username) и причину

### `/list_admin_request`
- SuperAdmin видит список ожидающих заявок
- **Assignment (одобрить)** → вводит название существующей или новой категории → пользователь получает роль Admin + доступ к категории
- **Reassignment (одобрить)** → категории переходят к новому пользователю, подавший теряет роль Admin
- **Отклонить** → заявитель получает уведомление об отказе

## Pipeline behaviors (MediatR)

| Behavior | Порядок | Назначение |
|----------|---------|------------|
| `ValidationBehavior<,>` | 1 (внешний) | Запускает FluentValidation перед хендлером |
| `AuditLogBehavior<,>` | 2 (внутренний) | Пишет AuditLog после успешного выполнения хендлера |

`AuditLogBehavior` срабатывает для команд, реализующих `IAuditableRequest`. Условная запись — через `IConditionalAudit.ShouldAudit(response)` (например, `EnsureUserExistsCommand` пишет лог только при первой регистрации).

## Фоновые сервисы

### AnnouncementDeliveryWorker
Запускается с интервалом, заданным в `BotConfiguration.SenderInterval` (минуты). Выбирает записи `DeliveryStatus` со статусом `Pending`/`Failed` и `RetryCount < 3`. Пытается отправить сообщение через Telegram API. Обрабатывает коды ошибок Telegram (400/401/403/404/429/500) и сетевые ошибки (`NetworkError`) — последние не увеличивают `RetryCount`.

### AnnouncementCleanerWorker
Запускается с тем же интервалом. Удаляет объявления старше 30 дней. `DeliveryStatus` удаляются каскадно.

## Участие в разработке

Как подготовить окружение, запустить Docker, тесты и оформить PR — в [CONTRIBUTING.md](CONTRIBUTING.md).

## Лицензия

Проект распространяется под лицензией [MIT](LICENSES/MIT.txt). Copyright (c) 2026 Stanislav.
