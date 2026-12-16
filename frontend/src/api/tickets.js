import { createMockTicket, getMockTickets } from './mockTickets.js'
import { ApiError, requestApi, useMock } from './http.js'

function readResponse({ ok, status, data }) {
  if (ok && data !== null) {
    return data
  }
  if (ok) {
    throw new ApiError('Сервер вернул непонятный ответ.', status)
  }
  if (status === 400) {
    throw new ApiError('Проверьте поля обращения.', status, data?.errors)
  }
  if (status === 401) {
    throw new ApiError('Войдите в систему, чтобы продолжить.', status)
  }
  if (status === 403) {
    throw new ApiError('Для этого действия нужны другие права.', status)
  }
  if (status >= 500) {
    throw new ApiError('Сервер не смог обработать запрос.', status)
  }
  throw new ApiError(`Не удалось выполнить запрос (HTTP ${status}).`, status)
}

export async function getTickets() {
  const response = useMock ? await getMockTickets() : await requestApi('/api/tickets')
  return readResponse(response)
}

export async function createTicket(body) {
  const response = useMock ? await createMockTicket(body) : await requestApi('/api/tickets', { method: 'POST', body })
  return readResponse(response)
}
