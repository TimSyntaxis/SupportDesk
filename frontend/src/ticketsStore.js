import { ref } from 'vue'

export const tickets = ref([
  {
    id: 18,
    number: 'SUP-2026-0018',
    title: 'Пользователь не может войти в личный кабинет',
    categoryId: 2,
    status: 'New',
  },
  {
    id: 17,
    number: 'SUP-2026-0017',
    title: 'Отчёт не открывается после выгрузки',
    categoryId: 1,
    status: 'InProgress',
  },
  {
    id: 16,
    number: 'SUP-2026-0016',
    title: 'Как настроить уведомления о событиях',
    categoryId: 3,
    status: 'Closed',
  },
  {
    id: 15,
    number: 'SUP-2026-0015',
    title: 'Дублирующее обращение по доступу',
    categoryId: 2,
    status: 'Cancelled',
  },
])

let nextTicketId = 19

export function createDemoTicket({ title, categoryId, description }) {
  const id = nextTicketId++
  const createdAt = new Date()
  const ticket = {
    id,
    number: `SUP-${createdAt.getUTCFullYear()}-${String(id).padStart(4, '0')}`,
    title,
    categoryId,
    description,
    priority: 'Normal',
    status: 'New',
    createdByUserId: 2,
    assigneeUserId: null,
    createdAt: createdAt.toISOString(),
    firstResponseAt: null,
  }

  tickets.value.unshift(ticket)
  return ticket
}
