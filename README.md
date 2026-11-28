# Progect_A — модуль управления конференциями

Веб-приложение для ведения общей информации о научных конференциях: конференции и их статусы, площадки проведения, комитеты, персоны, организации и состав комитетов. Учебный проект по дисциплине «Предметно-ориентированное проектирование автоматизированных систем управления» (СПбГУТ).

## Состав решения

| Проект | Назначение |
|---|---|
| Progect_A.Domain | Классы предметной области и интерфейсы репозиториев |
| Progect_A.Infrastructure | EF Core, контекст, миграции, репозитории |
| Progect_A.API | REST API: семь контроллеров |
| Progect_A.Front | Веб-интерфейс на Blazor (Interactive Server) |

## Технологии

.NET 10, ASP.NET Core, Entity Framework Core, PostgreSQL (Npgsql), Blazor.

## Запуск

1. Установи .NET 10 SDK и PostgreSQL, создай пустую базу данных.
2. Задай строку подключения в user secrets (в репозиторий она не попадает):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=<имя_базы>;Username=<пользователь>;Password=<пароль>" --project Progect_A.API
```

3. Примени миграции (нужен `dotnet-ef`):

```powershell
dotnet ef database update --project Progect_A.Infrastructure --startup-project Progect_A.API
```

4. Запусти API, затем интерфейс (в двух окнах терминала):

```powershell
dotnet run --project Progect_A.API --launch-profile https
dotnet run --project Progect_A.Front
```

API по умолчанию слушает `https://localhost:7225`, интерфейс — `https://localhost:7213`. Адрес API для интерфейса задан в `Progect_A.Front/Program.cs`.

## Страницы интерфейса

Конференции, Статусы, Площадки, Организации, Люди, Комитеты, Участие в комитетах, Площадки конференций.

## API

Маршруты: `api/conferences`, `api/conference-statuses`, `api/venues`, `api/organizations`, `api/persons`, `api/conferences/{id}/committees`, `api/committees/{id}/memberships`. Коды ответов: 200, 201, 204, 400, 404, 409 (удаление связанных данных запрещено). Примеры запросов — в файле `Progect_A.API/Progect_A.API.http`.

## Ограничения текущей версии

Нет поиска и фильтрации конференций, регистрации и разграничения ролей пользователей. Допустимые значения формата, уровня, типа комитета и роли не ограничены справочниками.
