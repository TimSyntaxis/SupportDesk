import { createMockTicket, getMockTickets } from './mockTickets.js'

const useMock = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/+$/, '')

class TicketsApiError extends Error {
  constructor(message, status = null, fieldErrors = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

async function fetchTickets(method, body) {
  let response
  try {
    response = await fetch(`${baseUrl}/api/tickets`, {
      method,
      credentials: 'include',
      ...(body && {
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      }),
    })
  } catch {
    throw new TicketsApiError('Нет связи с сервером.')
  }
  const data = await response.json().catch(() => null)
  return { ok: response.ok, status: response.status, data }
}

function readResponse({ ok, status, data }) {
  if (ok && data !== null) {
    return data
  }
  if (ok) {
    throw new TicketsApiError('Сервер вернул непонятный ответ.', status)
  }
  if (status === 400) {
    throw new TicketsApiError('Проверьте поля обращения.', status, data?.errors)
  }
  if (status >= 500) {
    throw new TicketsApiError('Сервер не смог обработать запрос.', status)
  }
  throw new TicketsApiError(`Не удалось выполнить запрос (HTTP ${status}).`, status)
}

export async function getTickets() {
  const response = useMock ? await getMockTickets() : await fetchTickets('GET')
  return readResponse(response)
}

export async function createTicket(body) {
  const response = useMock ? await createMockTicket(body) : await fetchTickets('POST', body)
  return readResponse(response)
}
