# Участие в разработке

Ниже — как подготовить окружение, внести изменение и отправить его на ревью.

## Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker и Docker Compose — для запуска бота с PostgreSQL
- Git

## Быстрый старт

```bash
git clone <repo-url>
cd announcement-bot

dotnet restore Announcementbot.slnx
dotnet build Announcementbot.slnx
dotnet test Announcementbot.slnx
```

Запуск бота с базой данных:

```bash
cp .env.example .env
# заполните BOT_TOKEN, DB_NAME, DB_USER, DB_PASSWORD (владелец),
# DB_APP_PASSWORD (роль бота) и DB_MIGRATOR_USER
docker compose up --build
```

Compose поднимает PostgreSQL, `migrator` и `bot`. Мигратор создаёт роль приложения,
применяет миграции и завершается, после чего запускается бот.

## Структура проекта

- `src/AnnouncementBot.Domain` — сущности, перечисления, интерфейсы и лимиты строк
- `src/AnnouncementBot.Application` — команды, запросы, DTO, валидаторы, MediatR behaviors
- `src/AnnouncementBot.Infrastructure` — EF Core, репозитории, конфигурация БД, фоновые сервисы
- `src/AnnouncementBot.Presentation` — Telegram-слой и точка входа
- `tests/AnnouncementBot.Tests` — модульные тесты конфигурации, валидации и EF-модели
- `db/init/01-app-role.sql` — идемпотентная роль приложения для PostgreSQL
- `.github/workflows/ci.yml` — сборка и тесты в GitHub Actions
- `.github/workflows/reuse.yml` — проверка лицензий REUSE

## Правила кода

- Соблюдайте настройки `.editorconfig`.
- Namespace проекта совпадает с именем сборки; используйте file-scoped namespace.
- Держите включёнными nullable-аннотации, избегайте `!` без необходимости.
- Публичные контракты описывайте интерфейсами; регистрацию зависимостей размещайте в `Extensions.cs` соответствующего проекта.
- Не коммитьте секреты. Локальные значения храните в `.env` или user secrets.
- Новое поведение сопровождайте тестами.

## Секреты

- Реальные токены и пароли не попадают в Git.
- Для Docker используйте `.env` на основе `.env.example`.
- Для локального запуска без Docker используйте .NET User Secrets.
- `appsettings.json` не версионируется; в репозитории есть только `appsettings.example.json`.

## Ветки и коммиты

- Создавайте ветку от `main`: `feature/<short-name>`, `fix/<short-name>` или `docs/<short-name>`.
- Используйте [Conventional Commits](https://www.conventionalcommits.org/):
  `feat: ...`, `fix: ...`, `refactor: ...`, `test: ...`, `docs: ...`, `chore: ...`.
- Делайте коммиты атомарными, а историю перед PR — линейной (rebase).

## Тесты

```bash
dotnet test Announcementbot.slnx
```

- Тесты должны проходить без реальной БД и Docker.
- Изменения в валидации, конфигурации или бизнес-логике сопровождайте тестами.
- Отчёт о покрытии:

```bash
dotnet test Announcementbot.slnx --collect:"XPlat Code Coverage"
```

## Миграции EF Core

```bash
dotnet tool install --global dotnet-ef
export ANNOUNCEMENT_BOT_CONNECTION="Host=localhost;Database=announcement_bot;Username=owner;Password=..."
dotnet ef migrations add <MigrationName> \
  --project src/AnnouncementBot.Infrastructure/AnnouncementBot.Infrastructure.csproj \
  --startup-project src/AnnouncementBot.Presentation/AnnouncementBot.Presentation.csproj \
  --output-dir Migrations
```

- Не редактируйте уже применённые миграции — создавайте новую.
- Проверяйте сгенерированный `AppDbContextModelSnapshot.cs`.
- В Docker миграции применяет отдельный сервис `migrator`.
- Пароль для `dotnet ef` не храните в исходниках: только переменная окружения.

## Pull request

- Опишите проблему и решение, привяжите связанные issue.
- Убедитесь, что `dotnet build` и `dotnet test` проходят локально и в CI.
- Обновите README и docs, если меняется поведение или структура проекта.
- Держите PR небольшим и сфокусированным, отвечайте на замечания ревьюера.

## Лицензия

Проект распространяется под лицензией [MIT](LICENSES/MIT.txt).
Отправляя PR, вы соглашаетесь, что ваш вклад распространяется под той же лицензией.
