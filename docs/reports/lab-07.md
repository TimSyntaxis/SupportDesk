# ЛР7. Каркас ASP.NET Core Web API для SupportDesk

КГЭУ · «Разработка информационных систем и Web-приложений» · 2026/2027

Выполнил Шафиков Тимур Фидаилевич, группа ТРИС-3-23.

## Цель

Подготовить первый сервер SupportDesk на ASP.NET Core. Настроить локальный HTTP-порт 5000, описать служебные маршруты в Swagger и проверить запуск по инструкции из README.

## Реализация

| Файл или папка | Назначение |
|---|---|
| [backend.csproj](../../backend/backend.csproj) | Проект ASP.NET Core для .NET 8 с пакетом Swashbuckle. |
| [Program.cs](../../backend/Program.cs) | Регистрирует `GET /health` через `MapGet`, подключает контроллеры, сервис приложения и Swagger для среды Development. |
| [Properties/launchSettings.json](../../backend/Properties/launchSettings.json) | Профиль `http` задаёт адрес `http://localhost:5000` и среду `Development`. |
| [Controllers/SystemController.cs](../../backend/Controllers/SystemController.cs) | Обрабатывает запрос `GET /info`. |
| [Services](../../backend/Services) | Сервис сведений о приложении читает текущую среду исполнения. |
| [Models/ApplicationInfo.cs](../../backend/Models/ApplicationInfo.cs) | Определяет поля ответа `name`, `environment` и `stage`. |
| [Data](../../backend/Data) | Папка для слоя доступа к данным в следующих работах. |

`Program.cs` регистрирует `ApplicationInfoService` для интерфейса `IApplicationInfoService`. Контейнер DI передаёт экземпляр контроллеру через конструктор, а сервис получает из контейнера `IHostEnvironment`. [Настройка Swagger для ASP.NET Core 8](https://learn.microsoft.com/en-us/previous-versions/aspnet/core/tutorials/getting-started-with-swashbuckle?view=aspnetcore-8.0)

## Запуск

Из корня репозитория выполните команды последовательно.

```bash
cd backend
dotnet restore
dotnet run
```

Для проверки доступны [Swagger](http://localhost:5000/swagger), [GET /health](http://localhost:5000/health) и [GET /info](http://localhost:5000/info).

Проверка из отдельного терминала Windows после запуска API:

```powershell
curl.exe -i http://localhost:5000/health
```

Ожидаемый результат — `HTTP/1.1 200 OK`, `Content-Type: text/plain` и тело `ok`. В Swagger маршрут `GET /health` также описан с ответом `200` и типом `text/plain`.

## Проверки

| Проверка | Результат |
|---|---|
| Восстановление зависимостей и запуск | `dotnet restore` прошёл, сервер запустился на `http://localhost:5000`. Повторный запуск по README дал те же ответы служебных маршрутов. |
| `GET /health` напрямую | Сервер вернул `200 OK`, `text/plain` и `ok`. |
| `GET /info` напрямую | Сервер вернул `200 OK` и поля `name: SupportDesk`, `environment: Development`, `stage: ЛР7`. |
| Swagger в Development | Страница открылась в Edge. Оба GET-запроса выполнились из интерфейса и вернули `200`. |
| Swagger в Production | По адресу `/swagger/index.html` получен `404`. Служебные GET-запросы вернули `200`, а `/info` показал `Production`. |

### Чек-лист проверки `/health`

| Утверждение | Результат |
|---|---|
| `GET /health` возвращает `200` с коротким текстовым ответом | Да. |
| У маршрута в Swagger отсутствуют поля обращения и тело запроса | Да. |
| Ответ `200` подтверждает доступность процесса | Да. |
| Создание обращения запланировано на ЛР8 | Да. |
| В README объяснено назначение проверки живости | Да. |
| Swagger и прямой запрос к `/health` проверены отдельно | Да. |

20.12.2026 после регистрации маршрута через `MapGet` проверены прямой запрос на порту 5000 и наличие `GET /health` с ответом `200` и типом `text/plain` в документе Swagger.

На этапе ЛР7 обращения оставались в памяти Vue-клиента. В текущей версии обращения хранятся в PostgreSQL.

## Вопросы к защите

1. **Чем C# отличается от ASP.NET Core?** C# — язык, на котором написан код. ASP.NET Core — фреймворк, который принимает HTTP-запросы и передаёт их контроллерам.
2. **Зачем нужен DI?** Контейнер создаёт сервис и передаёт его контроллеру. Реализацию сервиса можно заменить в его регистрации.
3. **Что означает ответ `200` от `/health`?** Процесс запущен и отвечает на служебный HTTP-запрос.
4. **На каком этапе появится создание обращений?** В ЛР8, где в сервер добавляется ресурс обращений.

[Методичка ЛР7](https://raw.githubusercontent.com/martitrofan/ris-web-labs-2026/main/docs/labs/07/method.md)
