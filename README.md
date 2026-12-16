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

## Граница проекта

Диспетчер регистрирует обращения и назначает специалистов. Специалисты ведут назначенные им обращения и отмечают первый ответ. Руководитель сравнивает заданные варианты смен на одном учебном потоке по SLA и плановому фонду рабочего времени. Архитектура и контракт описывают полную систему.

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
| Создание, `/new` | Фокус на заголовке. У формы поля `title`, `categoryId` и `description`. После успешной отправки открывается журнал с новым обращением `SUP-…`. Если поле заполнено неверно, рядом появляется ошибка. |
| Вход, `/login` | Видны поля логина и пароля. Отправка формы показывает сообщение о демонстрационном режиме. |

В режиме mock новые записи хранятся в памяти до перезагрузки. Вход, назначение, смена статуса и расчёт графиков описаны в ТЗ и API для следующих этапов.

## Компоненты и маршруты ЛР4

`AppHeader` расположен в `App.vue` над `RouterView` и остаётся видимым при навигации. Страница журнала передаёт записи из `ticketsStore.js` в `TicketTable` через параметр `items`. Адреса `/`, `/new` и `/login` можно открывать напрямую. Для неизвестного адреса отображается страница «Страница не найдена» со ссылкой на журнал.

## Режимы ЛР6

При обычном запуске используется mock. Чтобы изменить режим, скопируйте [frontend/.env.example](frontend/.env.example) в `frontend/.env`. После изменения настроек перезапустите Vite.

| Настройки | Результат |
|---|---|
| `VITE_USE_MOCK=true`, `VITE_MOCK_SCENARIO=normal` | Журнал с четырьмя учебными обращениями и создание с задержкой около 500 мс. |
| `VITE_MOCK_SCENARIO=empty` | Журнал начинает с пустого списка. Можно создать первое обращение. |
| `VITE_MOCK_SCENARIO=force400` | Учебный ответ `400` при создании. Введённые поля остаются в форме. |
| `VITE_MOCK_SCENARIO=force500` | Учебный ответ `500` при загрузке списка и создании. |
| `VITE_USE_MOCK=false` | Список и форма отправляют HTTP-запросы к `VITE_API_BASE_URL` (обычно `http://localhost:5000`). При выключенном API отображается сообщение об отсутствии связи. |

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

Базовый адрес — `http://localhost:5000`. Импортируйте [коллекцию ЛР8](docs/api-collection/tickets.postman_collection.json) в Postman и запустите её по порядку. Запрос создания сохраняет ID для следующих запросов.

| Запрос | Что делает |
|---|---|
| `POST /api/tickets` | Принимает `title`, `categoryId` и `description`. Возвращает `201`, созданное обращение и его адрес в `Location`. |
| `GET /api/tickets` | Возвращает список в порядке от новых к старым, включая `200 []` на пустом сервере. Поддерживает фильтр `?status=New`. |
| `GET /api/tickets/{id}` | Возвращает обращение по ID. |
| `PATCH /api/tickets/{id}/assignee` | Назначает специалиста новому обращению. |
| `PATCH /api/tickets/{id}/status` | Меняет статус по правилам обработки. |
| `PUT /api/tickets/{id}/first-response` | Фиксирует время первого ответа для обращения в работе. |

`categoryId` — категория обращения из нашего контракта, аналог `siteId` из методички. Учебные ID категорий — `1`, `2`, `3`, специалистов — `5` и `6`. Сервер назначает автором учебного диспетчера с ID `2`. Авторизация из целевого контракта относится к следующим этапам.

В ЛР8 обращения хранились в памяти сервера. В текущей версии обращения сохраняются между перезапусками API в PostgreSQL. Проверка REST выполняется через Postman или Swagger.

## PostgreSQL ЛР9

Запустите локальный PostgreSQL и выполните команды из корня репозитория. Вместо `postgres` можно указать свою роль с правом создавать базы. PostgreSQL запросит пароль, если это требуется настройками подключения.

```bash
createdb -U postgres --encoding=UTF8 --template=template0 supportdesk_lab09
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/schema.sql
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/seed.sql
psql -X -U postgres -d supportdesk_lab09 -v ON_ERROR_STOP=1 -f db/queries.sql
```

Файл [schema.sql](db/schema.sql) создаёт таблицы `categories`, `users` и `tickets`. В таблице обращений `category_id` ссылается на справочник категорий. Файл [seed.sql](db/seed.sql) добавляет пять учебных обращений со всеми четырьмя статусами. Файл [queries.sql](db/queries.sql) показывает новые обращения, журнал с названиями категорий и подсчёт по статусам.

Для повторной проверки с чистого листа используйте новое имя базы, например `supportdesk_lab09_repeat`, во всех четырёх командах. Для повтора выборок по уже загруженным данным достаточно запустить `queries.sql`.

## EF Core и PostgreSQL ЛР10

Запустите PostgreSQL и создайте отдельную пустую базу для миграции `InitialCreate`. Замените роль, порт и пароль на параметры своего PostgreSQL.

```bash
createdb -h localhost -p 5432 -U postgres --encoding=UTF8 --template=template0 supportdesk_lab10
cd backend
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=supportdesk_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
dotnet run
```

Для запуска из окружения можно задать переменную `ConnectionStrings__Default`. Миграция создаёт таблицы и заполняет справочники категорий и пользователей. В свежей базе журнал обращений пуст. Создайте обращение в [Swagger](http://localhost:5000/swagger), остановите и снова запустите API, затем выполните GET по сохранённому ID. [Сценарий и результаты проверки](docs/reports/lab-10.md)

API также читает данные из базы, развёрнутой SQL-скриптами ЛР9. Команда `dotnet ef database update` с миграцией `InitialCreate` предназначена для новой базы ЛР10, где таблицы ещё предстоит создать.

Материалы курса — [ЛР1](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/01/method.md), [ЛР2](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/02/method.md), [ЛР3](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/03/method.md), [ЛР4](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/04/method.md), [ЛР5](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/05/method.md), [ЛР6](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/06/method.md), [ЛР7](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/07/method.md), [ЛР8](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/08/method.md), [ЛР9](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/09/method.md), [ЛР10](https://github.com/martitrofan/ris-web-labs-2026/blob/main/docs/labs/10/method.md).
