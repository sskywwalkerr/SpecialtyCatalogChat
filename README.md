# Каталог специальностей с обсуждениями

Веб-приложение для просмотра и обсуждения специальностей.
У каждой специальности отдельный чат с сохранением истории сообщений.

**Технологии:** ASP.NET Core, SignalR, Entity Framework Core, SQLite.

## Запуск

В двух терминалах из папки проекта:

```bash
dotnet run --project SpecialtyCatalog.Api --launch-profile http
```

```bash
dotnet run --project SpecialtyCatalog.Client --launch-profile http
```

Откройте http://localhost:5113/Specialties и выберите обсуждение.
Для запуска нужен .NET 8 SDK и доступ к интернету.
