# ЛР2. Модель данных SupportDesk

КГЭУ · Шафиков Тимур Фидаилевич · ТРИС-3-23

| Термин курса | Термин проекта |
|---|---|
| Ticket | Обращение (`Ticket`) |
| Site | Категория обращения (`Category`) |
| User | Пользователь системы (`User`) |

## Обращения

```mermaid
erDiagram
    CATEGORY ||--o{ TICKET : "группирует"
    USER ||--o{ TICKET : "создаёт"
    USER o|--o{ TICKET : "назначен на"
    TICKET {
        int id PK
        string number UK
        string title
        string description
        int categoryId FK
        string priority
        string status
        int createdByUserId FK
        int assigneeUserId FK
        timestamp createdAt
        timestamp firstResponseAt
    }
    CATEGORY {
        int id PK
        string name UK
    }
    USER {
        int id PK
        string login UK
        string displayName
        string role
        string passwordHash
    }
```

Связи 1:N: у категории может быть много обращений, один диспетчер может создать много обращений, одного специалиста можно назначить на много обращений. Каждое обращение имеет ровно одну категорию и одного автора. У нового обращения исполнитель может отсутствовать.

| Таблица | Поля и ограничения |
|---|---|
| `categories` | `id` — положительный PK, `name` — уникальное название |
| `users` | `id` — положительный PK, `login` — уникальный логин, `display_name` — отображаемое имя, `role` — `Dispatcher`, `SupportSpecialist` или `Supervisor`, `password_hash` — хеш |
| `tickets` | `id` — положительный PK, `number` — уникальный номер, `title` — 5–80 символов, `description` — 10–500 символов, `category_id` — FK на `categories`, `created_by_user_id` — FK на `users`, `assignee_user_id` — необязательный FK на `users`, `priority` — `Normal` (по умолчанию) или `Urgent`, `status` — `New`, `InProgress`, `Closed`, `Cancelled`, `created_at` и необязательное `first_response_at` — `timestamptz` |

`id` используется в ссылках и запросах. Сервер формирует `number` из года регистрации (UTC) и идентификатора с минимальной шириной четыре цифры, например `SUP-2026-0018`. Сервер проверяет роли автора и исполнителя, допустимость переходов и наличие первого ответа при закрытии. Время первого ответа не может предшествовать времени регистрации.

Схема ЛР9 реализует эти три таблицы. В начальных учебных записях `users.password_hash` остаётся `NULL` до настройки авторизации. [SQL-схема ЛР9](../db/schema.sql)

**Проверка 3НФ.** Атрибуты обращения описывают конкретную запись и зависят от её ключа. Название категории хранится в `categories.name`, в обращении есть только `category_id`. Имена и роли пользователей хранятся в `users`, а время ожидания первого ответа рассчитывается из двух временных отметок. Изменение имени категории или специалиста требует изменения одной строки справочника.

## Планирование смен

Единица модельного времени — целая минута от начала эксперимента. Учебная запись входного потока хранится отдельно от фактического обращения. Для сравнения один и тот же снимок входных данных применяется ко всем графикам.

```mermaid
erDiagram
    USER ||--o{ EXPERIMENT : "запускает"
    EXPERIMENT ||--|{ SLA_RULE : "задаёт"
    EXPERIMENT ||--o{ INPUT_TICKET : "получает"
    EXPERIMENT ||--|{ SHIFT_PLAN : "сравнивает"
    SHIFT_PLAN ||--|{ SHIFT_SLOT : "содержит"
    SHIFT_SLOT ||--o{ SERVICE_TRACE : "обслуживает"
    INPUT_TICKET ||--o{ SERVICE_TRACE : "воспроизводится"
```

| Таблица | Ключи и данные |
|---|---|
| `experiments` | PK `id`, FK `created_by_user_id` → `users`, `name`, `period_minutes`, `created_at` |
| `sla_rules` | PK (`experiment_id`, `priority`), FK `experiment_id` → `experiments`, `deadline_minutes`, `target_percent` (0–100) |
| `input_tickets` | PK (`experiment_id`, `number`), FK (`experiment_id`, `priority`) → `sla_rules`, `arrival_minute`, `review_minutes` (от старта обработки до первого ответа), `duration_minutes` (общая занятость). Прибытие внутри горизонта, `0 < review_minutes <= duration_minutes`. |
| `shift_plans` | PK (`experiment_id`, `plan_no`), FK `experiment_id` → `experiments`, `name` (уникально в эксперименте), `peak_queue` (измерено во время прогона) |
| `shift_slots` | PK (`experiment_id`, `plan_no`, `slot_no`), FK (`experiment_id`, `plan_no`) → `shift_plans`, `start_minute`, `end_minute`. Интервал лежит в границах периода и имеет ненулевую длину. |
| `service_traces` | PK (`experiment_id`, `plan_no`, `ticket_number`), FK (`experiment_id`, `ticket_number`) → `input_tickets`, FK (`experiment_id`, `plan_no`, `slot_no`) → `shift_slots`, `cycle_no`, `started_at_minute`, `replied_at_minute`, `finished_at_minute` |

Начатую работу можно завершить за пределами периода. `cycle_no` определяет, в каком повторе расписания назначен дежурный. Сервер проверяет непрерывное покрытие каждого графика на всём горизонте. Фонд времени выводится из интервалов смен, остальные показатели и рекомендация — из нормативов, входного потока и протокола. Максимальную очередь сохраняет сам расчёт. Название графика и параметры SLA хранятся по своим ключам один раз. Составные внешние ключи привязывают строки протокола, смены и обращения к одному эксперименту.
