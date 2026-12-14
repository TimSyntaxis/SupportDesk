import { createDemoTicket, tickets } from '../ticketsStore.js'
import { validateTicket } from '../ticketValidation.js'

const scenario = import.meta.env.VITE_MOCK_SCENARIO
const wait = () => new Promise(resolve => setTimeout(resolve, 500))

if (scenario === 'empty') {
  tickets.value = []
}

export async function getMockTickets() {
  await wait()
  if (scenario === 'force500') {
    return { ok: false, status: 500, data: null }
  }
  return { ok: true, status: 200, data: tickets.value.map(ticket => ({ ...ticket })) }
}

export async function createMockTicket(body) {
  await wait()
  if (scenario === 'force500') {
    return { ok: false, status: 500, data: null }
  }

  const errors = validateTicket(body)
  if (scenario === 'force400' && !errors.title) {
    errors.title = 'В учебном режиме сервер отклонил заголовок.'
  }
  if (Object.keys(errors).length) {
    const fieldErrors = Object.fromEntries(
      Object.entries(errors).map(([field, message]) => [field, [message]]),
    )
    return { ok: false, status: 400, data: { errors: fieldErrors } }
  }

  const ticket = createDemoTicket({
    title: body.title.trim(),
    categoryId: body.categoryId,
    description: body.description.trim(),
  })
  return { ok: true, status: 201, data: { ...ticket } }
}
