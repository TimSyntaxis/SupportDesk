BEGIN;

INSERT INTO roles (code)
VALUES ('Dispatcher'), ('SupportSpecialist'), ('Supervisor');

INSERT INTO statuses (code)
VALUES ('New'), ('InProgress'), ('Closed'), ('Cancelled');

INSERT INTO categories (id, name)
VALUES
    (1, 'Ошибка в приложении'),
    (2, 'Проблема с доступом'),
    (3, 'Консультация');

-- Хеши для входа задаются при настройке авторизации.
INSERT INTO users (id, login, display_name, role)
VALUES
    (2, 'dispatcher.lab', 'Учебный диспетчер', 'Dispatcher'),
    (5, 'specialist.lab', 'Специалист первой линии', 'SupportSpecialist'),
    (6, 'oncall.lab', 'Дежурный специалист', 'SupportSpecialist'),
    (7, 'supervisor.lab', 'Руководитель поддержки', 'Supervisor');

INSERT INTO tickets (
    id, number, title, description, category_id, priority, status,
    created_by_user_id, assignee_user_id, created_at, first_response_at
)
VALUES
    (
        15, 'SUP-2026-0015', 'Дублирующее обращение по доступу',
        'Пользователь повторно отправил обращение о той же ошибке входа.',
        2, 'Normal', 'Cancelled', 2, NULL, '2026-12-07 07:20:00+00', NULL
    ),
    (
        16, 'SUP-2026-0016', 'Как настроить уведомления о событиях',
        'Пользователь запросил инструкцию по настройке уведомлений в личном кабинете.',
        3, 'Normal', 'Closed', 2, 6, '2026-12-07 07:40:00+00', '2026-12-07 07:55:00+00'
    ),
    (
        17, 'SUP-2026-0017', 'Отчёт не открывается после выгрузки',
        'После выгрузки за ноябрь браузер сообщает об ошибке чтения файла.',
        1, 'Normal', 'InProgress', 2, 5, '2026-12-07 08:00:00+00', NULL
    ),
    (
        18, 'SUP-2026-0018', 'Пользователь не может войти в личный кабинет',
        'После ввода логина клиент возвращается на страницу входа.',
        2, 'Normal', 'New', 2, NULL, '2026-12-07 08:30:00+00', NULL
    ),
    (
        19, 'SUP-2026-0019', 'Уведомления не отображаются в личном кабинете',
        'После обновления у нескольких пользователей пропал список уведомлений.',
        1, 'Urgent', 'New', 2, NULL, '2026-12-07 09:00:00+00', NULL
    );

-- У вставок без явного ID следующий номер будет больше любого учебного ID.
SELECT setval(pg_get_serial_sequence('categories', 'id'), (SELECT MAX(id) FROM categories));
SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT MAX(id) FROM users));
SELECT setval(pg_get_serial_sequence('tickets', 'id'), (SELECT MAX(id) FROM tickets));

COMMIT;
