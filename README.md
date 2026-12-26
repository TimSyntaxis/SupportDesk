# SupportDesk — техническая поддержка и планирование смен

Учебный проект КГЭУ по дисциплине «Разработка информационных систем и Web-приложений» (Б1.В.ДЭ.01.02.02), 2026/2027.

| Поле | Значение |
|---|---|
| Студент | Шафиков Тимур Фидаилевич |
| Группа | ТРИС-3-23 |
| Тема | Разработка веб-системы обработки обращений технической поддержки и планирования численности смен на основе имитационного моделирования на примере АО «СимбирСофт» |
| Главная сущность | Обращение технической поддержки |
| Стек | Vue 3 + ASP.NET Core + PostgreSQL |
| Статус темы | На проверке |

## Лабораторные работы

| Работа | Материалы |
|---|---|
| ЛР1. Анализ и требования | [Заявка на тему](docs/project-proposal.md), [техническое задание](docs/lab-01-requirements.md) |
| ЛР2. Проектирование | [Архитектура](docs/architecture.md), [модель данных](docs/data-model.md), [контракт API](docs/api-contract.md), [матрица требований](docs/requirements-matrix.md) |
| ЛР3. Каркас и три экрана | [Клиент Vue 3](frontend/), [порядок запуска](#запуск-клиента) |
| ЛР4. Компоненты и маршруты | [Отчёт и результаты проверки](docs/reports/lab-04.md), [маршруты Vue Router](frontend/src/router.js) |
| ЛР5. Форма и список в памяти | [Отчёт и сценарии проверки](docs/reports/lab-05.md), [форма обращения](frontend/src/pages/TicketCreate.vue) |
| ЛР6. Клиент API и mock | [Отчёт и результаты проверки](docs/reports/lab-06.md), [API-модуль](frontend/src/api/tickets.js), [настройка режимов](#режимы-лр6) |
| ЛР7. Каркас ASP.NET Core Web API | [Отчёт и результаты проверки](docs/reports/lab-07.md), [запуск backend](#запуск-backend-лр7) |
| ЛР8. REST API обращений | [Отчёт и результаты проверки](docs/reports/lab-08.md), [коллекция Postman](docs/api-collection/tickets.postman_collection.json) |
| ЛР9. PostgreSQL и SQL | [Отчёт и результаты проверки](docs/reports/lab-09.md), [схема, данные и запросы](db/), [порядок запуска](#postgresql-лр9) |
| ЛР10. EF Core и хранение обращений | [Отчёт и проверка перезапуска](docs/reports/lab-10.md), [миграция](backend/Migrations/), [порядок запуска](#ef-core-и-postgresql-лр10) |
| ЛР11. Вход и права | [Отчёт и результаты проверки](docs/reports/lab-11.md), [матрица ролей](docs/role-matrix.md), [настройка входа](#вход-и-права-лр11) |
| ЛР12. Сквозная сборка | [Отчёт](docs/reports/lab-12.md), [приёмка](docs/acceptance-check.md), [известные ограничения](docs/known-defects.md), [запуск стенда](#запуск-стенда-лр12) |
| ЛР13. Предзащита | [Отчёт](docs/reports/lab-13.md), [демо на 7 минут](docs/predefense-check.md), [пояснительная записка](docs/kursovaya-zapiska.md) |

## Граница проекта

Диспетчер регистрирует обращения и назначает специалистов. Специалисты ведут назначенные им обращения и отмечают первый ответ. По проекту руководитель сравнивает варианты смен по SLA и плановому фонду рабочего времени. [Состояние функций стенда](docs/known-defects.md)

## Запуск стенда ЛР12

Понадобятся .NET 8 SDK, Node.js 22.12 или новее в поддерживаемой LTS-ветке и локальный PostgreSQL. Стенд проверен с .NET SDK 8.0.400, Node.js 22.20.0, PostgreSQL 13.16, EF Core 8.0.22, провайдером Npgsql 8.0.11, Vue 3.5.46 и Vite 8.4.0. Версии пакетов зафиксированы в проекте и `package-lock.json`.

На чистом рабочем месте склонируйте SupportDesk и откройте PowerShell в корне копии. [Репозиторий SupportDesk](https://github.com/TimSyntaxis/SupportDesk)

| Узел | Адрес в учебном режиме |
|---|---|
| Vue | `http://localhost:5173` |
| ASP.NET Core | `http://localhost:5000` |
| PostgreSQL | `localhost:5432` в примере. Используйте порт своего PostgreSQL. |

### PostgreSQL и backend

Запустите PostgreSQL и выполните команды из корня репозитория. Если PowerShell не находит `createdb` по имени, задайте путь к папке `bin` своей версии PostgreSQL. В примере указан стандартный путь PostgreSQL 13. Подставьте параметры сервера и пароль своей роли. Для повторной установки с чистого листа используйте новое имя базы в команде создания и строке подключения.

```powershell
$supportDeskCreatedb = (Get-Command createdb.exe -ErrorAction SilentlyContinue).Source
if (-not $supportDeskCreatedb) {
    $supportDeskCreatedb = 'C:\Program Files\PostgreSQL\13\bin\createdb.exe'
}
& $supportDeskCreatedb -h localhost -p 5432 -U postgres --encoding=UTF8 --template=template0 supportdesk_lab13
cd backend
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=supportdesk_lab13;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
```

Миграции создадут таблицы и учебные справочники. В той же папке задайте пароли для четырёх учебных учётных записей. Подставьте свои значения длиной от 12 до 128 символов.

```powershell
dotnet user-secrets set "LabPasswords:Dispatcher" "<пароль dispatcher.lab>"
dotnet user-secrets set "LabPasswords:Specialist" "<пароль specialist.lab>"
dotnet user-secrets set "LabPasswords:OnCall" "<пароль oncall.lab>"
dotnet user-secrets set "LabPasswords:Supervisor" "<пароль supervisor.lab>"
dotnet run -- --seed-lab-users
dotnet run
```

Для отдельного прогона можно задать `ConnectionStrings__Default` и `LabPasswords__Dispatcher`, `LabPasswords__Specialist`, `LabPasswords__OnCall`, `LabPasswords__Supervisor` в окружении терминала вместо команд `dotnet user-secrets set`. Задайте их до применения миграции и инициализации учётных записей.

Проверьте [GET /health](http://localhost:5000/health) или [Swagger](http://localhost:5000/swagger).

### Frontend

Откройте второй терминал в корне репозитория.

```powershell
cd frontend
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
npm ci
npm run dev
```

Для стенда в `frontend/.env` нужны `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`. После изменения файла перезапустите Vite. В браузере используйте [http://localhost:5173/login](http://localhost:5173/login). API разрешает CORS с этого origin и принимает cookie. Для двух адресов используйте имя `localhost`, чтобы браузер передавал cookie сессии. Если меняете порт Vue, согласуйте новый origin с настройкой `Cors__FrontendOrigin`. [CORS в ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-8.0)

Если на Windows из системной папки Temp открывается пустой экран, проверьте `/@vite/client` в Network. При ответе HTML или `404` разверните чистую копию в обычном каталоге проектов и выполните `npm ci` в её папке `frontend`. Этот способ проверен на ЛР13. [Карточка дефекта](docs/known-defects.md)

### Демонстрация

Войдите как `dispatcher.lab`, создайте обращение через форму, назначьте `specialist.lab` («Специалист первой линии») в карточке. Войдите под этим специалистом и нажмите «Взять в работу». Карточка покажет номер, числовой ID и статус. Сверьте ID и номер с ответами API в Network и выборкой PostgreSQL, затем перезапустите API и откройте ту же карточку. Для отрицательной проверки используйте `oncall.lab`. [Пошаговая приёмка](docs/acceptance-check.md) · [Известные ограничения](docs/known-defects.md)

Для сверки откройте Query Tool в pgAdmin или `psql`. Если PowerShell не находит `psql`, укажите полный путь, как в примере. Замените роль, порт и имя базы при необходимости.

```powershell
& 'C:\Program Files\PostgreSQL\13\bin\psql.exe' -h localhost -p 5432 -U postgres -d supportdesk_lab13
```

Для ЛР13 разверните стенд до начала показа. [Сценарий предзащиты на 7 минут](docs/predefense-check.md)

## Запуск клиента

Нужна LTS-версия Node.js 22.12 или новее. Из корня репозитория выполните:

```bash
cd frontend
npm install
npm run dev
```

Откройте адрес Vite, обычно [http://localhost:5173](http://localhost:5173/). Для проверки сборки выполните `npm run build` в папке `frontend`.

| Экран | Что проверить |
|---|---|
| Журнал, `/` | Видны номер, заголовок, категория с числовым ID и статус. Четыре учебные строки показывают все статусы курса. |
| Создание, `/new` | Фокус на заголовке. У формы поля `title`, `categoryId` и `description`. В режиме API после создания открывается карточка. В mock открывается журнал. При ошибке появляется подсказка рядом с полем. |
| Карточка, `/tickets/{id}` | В режиме API видны ID, номер, статус и исполнитель. Действия доступны по роли и статусу обращения. |
| Вход, `/login` | В mock форма показывает режим демонстрации. С подключённым API форма проверяет логин и пароль. |

В режиме mock новые записи хранятся в памяти до перезагрузки. В режиме API доступ к журналу и форме создания зависит от роли вошедшего пользователя. [Матрица ролей](docs/role-matrix.md)

## Компоненты и маршруты ЛР4

`AppHeader` расположен в `App.vue` над `RouterView` и остаётся видимым при навигации. Страница журнала передаёт записи из `ticketsStore.js` в `TicketTable` через параметр `items`. Адреса `/`, `/new` и `/login` можно открывать напрямую. Для неизвестного адреса отображается страница «Страница не найдена» со ссылкой на журнал.

## Режимы ЛР6

Без `frontend/.env` используется mock. Шаблон [frontend/.env.example](frontend/.env.example) включает реальный API для стенда ЛР12. После изменения настроек перезапустите Vite.

| Настройки | Результат |
|---|---|
| `VITE_USE_MOCK=true`, `VITE_MOCK_SCENARIO=normal` | Журнал с четырьмя учебными обращениями и создание с задержкой около 500 мс. |
| `VITE_MOCK_SCENARIO=empty` | Журнал начинает с пустого списка. Можно создать первое обращение. |
| `VITE_MOCK_SCENARIO=force400` | Учебный ответ `400` при создании. Введённые поля остаются в форме. |
| `VITE_MOCK_SCENARIO=force500` | Учебный ответ `500` при загрузке списка и создании. |
| `VITE_USE_MOCK=false` | Браузер отправляет запросы с cookie напрямую на `VITE_API_BASE_URL` (обычно `http://localhost:5000`). Для работы с журналом войдите через `/login`. |

## Запуск backend ЛР7

Установите .NET 8 SDK. Из корня репозитория выполните команды последовательно.

```bash
cd backend
dotnet restore
dotnet run
```

Сервер слушает `http://localhost:5000`. Профиль запуска выбирает среду `Development`.

| Адрес | Результат |
|---|---|
| [Swagger](http://localhost:5000/swagger) | Документация и запуск запросов в Development. |
| [GET /health](http://localhost:5000/health) | `200 OK`, текст `ok`. Проверка доступности процесса (liveness). |
| [GET /info](http://localhost:5000/info) | Имя `SupportDesk`, текущая среда и отметка `ЛР7`. |

Демонстрационные обращения Vue в режиме mock сбрасываются при перезагрузке страницы. Swagger и служебные адреса можно открыть отдельно от Vue. Для работы маршрутов обращений на текущей ветке подключите [PostgreSQL по инструкции ЛР10](#ef-core-и-postgresql-лр10).

## REST API обращений ЛР8

Базовый адрес — `http://localhost:5000`. [Коллекция ЛР8](docs/api-collection/tickets.postman_collection.json) описывает сценарий до добавления входа. На текущей ветке порядок запросов со входом и правами приведён в [отчёте ЛР11](docs/reports/lab-11.md).

| Запрос | Что делает |
|---|---|
| `POST /api/tickets` | Принимает `title`, `categoryId` и `description`. Возвращает `201`, созданное обращение и его адрес в `Location`. |
| `GET /api/tickets` | Возвращает список в порядке от новых к старым, включая `200 []` на пустом сервере. Поддерживает фильтр `?status=New`. |
| `GET /api/tickets/{id}` | Возвращает обращение по ID. |
| `PATCH /api/tickets/{id}/assignee` | Назначает специалиста новому обращению. |
| `PATCH /api/tickets/{id}/status` | Меняет статус по правилам обработки. |
| `PUT /api/tickets/{id}/first-response` | Фиксирует время первого ответа для обращения в работе. |

`categoryId` — категория обращения из нашего контракта, аналог `siteId` из методички. Учебные ID категорий — `1`, `2`, `3`, специалистов — `5` и `6`. Сервер берёт ID автора из сессии диспетчера.

В ЛР8 обращения хранились в памяти сервера. В текущей версии обращения сохраняются между перезапусками API в PostgreSQL, а доступ к журналу зависит от сессии и роли.

## PostgreSQL ЛР9

Запустите локальный PostgreSQL и выполните команды из корня репозитория. Вместо `postgres` можно указать свою роль с правом создавать базы. PostgreSQL запросит пароль, если это требуется настройками подключения.

```bash
createdb -U postgres --encoding=UTF8 --template=template0 supportdesk_lab09
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/schema.sql
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/seed.sql
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/queries.sql
```

Файл [schema.sql](db/schema.sql) создаёт пять таблиц `categories`, `roles`, `statuses`, `users` и `tickets`. Поля `users.role` и `tickets.status` ссылаются на соответствующие справочники, а `tickets.category_id` — на категории. Строковые поля имеют заданную длину `varchar(n)`. Файл [seed.sql](db/seed.sql) заполняет справочники и добавляет пять учебных обращений со всеми четырьмя статусами. Файл [queries.sql](db/queries.sql) показывает новые обращения, журнал с названиями категорий и подсчёт по статусам.

Для повторной проверки с чистого листа используйте новое имя базы, например `supportdesk_lab09_repeat`, во всех четырёх командах. Для повтора выборок по уже загруженным данным достаточно запустить `queries.sql`.

## EF Core и PostgreSQL ЛР10

Для первого развёртывания запустите PostgreSQL и создайте отдельную пустую базу. Замените роль, порт и пароль на параметры своего PostgreSQL.

```bash
createdb -h localhost -p 5432 -U postgres --encoding=UTF8 --template=template0 supportdesk_lab10
cd backend
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=supportdesk_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
dotnet run
```

Пример структуры конфигурации доступен в [appsettings.Development.json.example](backend/appsettings.Development.json.example). Настоящую строку подключения задавайте через user-secrets, как показано выше, или через переменную окружения `ConnectionStrings__Default`. Миграции `InitialCreate` и `NormalizeCatalogsAndStringLengths` создают пять таблиц и заполняют справочники категорий, пользователей, ролей и статусов. В свежей базе журнал обращений пуст. Чтобы повторить проверку, настройте вход по ЛР11, создайте обращение и выполните GET по сохранённому ID после перезапуска API. [Сценарий проверки ЛР10](docs/reports/lab-10.md)

Для обновления уже используемой базы SupportDesk с применённой `InitialCreate` остановите API, создайте резервную копию PostgreSQL и выполните `dotnet ef database update` в папке `backend` с прежней строкой подключения. Новая миграция добавляет справочники и ограничения длины с сохранением существующих записей. Если строка превышает новый предел, миграция прерывается до изменения схемы. Затем запустите API и проверьте прежние обращения.

API также читает данные из базы, развёрнутой SQL-скриптами ЛР9. Для развёртывания через EF Core используйте базу с историей миграций либо пустую базу.

## Вход и права ЛР11

Вход открывает cookie-сессию ASP.NET Core. Браузер передаёт `HttpOnly` cookie автоматически, а изменяющие запросы дополнительно передают заголовок `X-CSRF-TOKEN`.

**Локальная демонстрация через SQL (ЛР9).** После выполнения `db/schema.sql` и `db/seed.sql` в пустой базе укажите её в `ConnectionStrings:Default` и запустите API командой `dotnet run` из `backend`. Хэши уже записаны в `users.password_hash`. Миграции и `--seed-lab-users` для этой базы не нужны. Используйте эти публичные пароли только на локальном учебном стенде.

| Логин | Демонстрационный пароль |
|---|---|
| `dispatcher.lab` | `Demo-Dispatcher-11!` |
| `specialist.lab` | `Demo-Specialist-11!` |
| `oncall.lab` | `Demo-OnCall-11!` |
| `supervisor.lab` | `Demo-Supervisor-11!` |

**База через миграции EF Core (ЛР10).**

После подготовки PostgreSQL по ЛР10 задайте в папке `backend` четыре своих учебных пароля длиной от 12 до 128 символов. Подставьте их вместо значений в угловых скобках. Команда инициализации в среде `Development` сохранит хэши в уже созданных учебных учётных записях. Повторный запуск оставляет существующие хэши.

```bash
dotnet user-secrets set "LabPasswords:Dispatcher" "<пароль dispatcher.lab>"
dotnet user-secrets set "LabPasswords:Specialist" "<пароль specialist.lab>"
dotnet user-secrets set "LabPasswords:OnCall" "<пароль oncall.lab>"
dotnet user-secrets set "LabPasswords:Supervisor" "<пароль supervisor.lab>"
dotnet run -- --seed-lab-users
dotnet run
```

Для одноразовой настройки через окружение доступны `LabPasswords__Dispatcher`, `LabPasswords__Specialist`, `LabPasswords__OnCall` и `LabPasswords__Supervisor`. Обычному запуску API достаточно строки подключения к базе.

В `frontend/.env` задайте `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`. Запустите Vite и откройте [страницу входа](http://localhost:5173/login). Диспетчер сможет создать обращение через форму, специалист увидит назначенные ему записи, руководитель увидит весь журнал. При публикации Vue и API на одном HTTPS-адресе соберите клиент с пустым `VITE_API_BASE_URL` и направьте `/api` на ASP.NET Core.

[Матрица ролей](docs/role-matrix.md) · [Проверка запросов и Vue](docs/reports/lab-11.md) · [Методичка ЛР11](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/11/method.md)

Материалы курса — [ЛР1](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/01/method.md), [ЛР2](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/02/method.md), [ЛР3](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/03/method.md), [ЛР4](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/04/method.md), [ЛР5](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/05/method.md), [ЛР6](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/06/method.md), [ЛР7](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/07/method.md), [ЛР8](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/08/method.md), [ЛР9](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/09/method.md), [ЛР10](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/10/method.md).
