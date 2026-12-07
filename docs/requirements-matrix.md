# ЛР2. Матрица требований SupportDesk

КГЭУ · Шафиков Тимур Фидаилевич · ТРИС-3-23

## Три обязательных критерия

| Требование ЛР1 | Поле или сущность | Запрос | Критерий |
|---|---|---|---|
| ФТ-2, ФТ-3. Диспетчер регистрирует обращение | `Ticket.title`, `categoryId`, `description`, сервер формирует `id`, `number`, `createdByUserId`, `status = New` | `POST /api/tickets` → `201`, ошибки полей → `400` | 1. Создать |
| ФТ-4. Диспетчер назначает специалиста | `Ticket.assigneeUserId` → `User` с ролью `SupportSpecialist`, `status` остаётся `New` | `PATCH /api/tickets/{id}/assignee` → `200` | 2. Назначить |
| ФТ-6. Назначенный специалист берёт обращение в работу | `Ticket.status`: `New` → `InProgress`, `assigneeUserId` совпадает с текущим пользователем | `PATCH /api/tickets/{id}/status` → `200`; другой специалист → `403` | 3. Взять в работу |

## Остальные функции

| Требование | Поле или сущность | Запрос и проверяемый результат |
|---|---|---|
| ФТ-1. Вход и права | `User.login`, `passwordHash`, `role` | `POST /api/session` → профиль и cookie при успешном входе |
| ФТ-5. Журнал и фильтр | `Ticket.assigneeUserId`, `status` | `GET /api/tickets?status=InProgress` → доступные пользователю обращения в работе |
| ФТ-7. Первый ответ | `Ticket.firstResponseAt`, `createdAt` | `PUT /api/tickets/{id}/first-response` → серверная отметка первого ответа |
| ФТ-8, ФТ-9. Закрытие и отмена | `Ticket.status`, `firstResponseAt` | `PATCH /api/tickets/{id}/status` → конечный статус; повторный переход → `409` |
| ФТ-10. Приоритет | `Ticket.priority` | `PATCH /api/tickets/{id}/priority` → `Normal` или `Urgent` |
| ФТ-11. Сводка | `Ticket.status`, `User.role` | `GET /api/tickets` → данные для сводки руководителя по статусам |
| ФТ-12, ФТ-13. Сравнение графиков | `Experiment`, `SlaRule`, `InputTicket`, `ShiftPlan`, `ShiftSlot`, `ServiceTrace` | `POST /api/experiments` → результаты, выделен допустимый график с минимальным фондом |
| ФТ-14. История | `Experiment`, `ServiceTrace` | `GET /api/experiments`, `GET /api/experiments/{id}` → сохранённые прогоны и протокол |

[Требования ЛР1](lab-01-requirements.md) · [Модель данных](data-model.md) · [Контракт API](api-contract.md)
