-- 1. Новые обращения от последних к первым.
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC, id DESC;

-- 2. Журнал с названиями категорий.
SELECT t.number, t.title, c.name AS category_name, t.status
FROM tickets AS t
JOIN categories AS c ON c.id = t.category_id
ORDER BY t.created_at DESC, t.id DESC;

-- 3. Количество обращений в каждом статусе.
SELECT status, COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;
