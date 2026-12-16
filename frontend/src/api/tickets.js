import { createMockTicket, getMockTickets } from './mockTickets.js'
import { readResponse, requestApi, useMock } from './http.js'

export async function getTickets() {
  const response = useMock ? await getMockTickets() : await requestApi('/api/tickets')
  return readResponse(response)
}

export async function createTicket(body) {
  const response = useMock ? await createMockTicket(body) : await requestApi('/api/tickets', { method: 'POST', body })
  return readResponse(response)
}

export async function getTicket(id) {
  return readResponse(await requestApi(`/api/tickets/${encodeURIComponent(id)}`))
}

export async function assignTicket(id, assigneeUserId) {
  return readResponse(await requestApi(`/api/tickets/${id}/assignee`, {
    method: 'PATCH',
    body: { assigneeUserId },
  }))
}

export async function changeTicketStatus(id, status) {
  return readResponse(await requestApi(`/api/tickets/${id}/status`, {
    method: 'PATCH',
    body: { status },
  }))
}

export async function recordFirstResponse(id) {
  return readResponse(await requestApi(`/api/tickets/${id}/first-response`, { method: 'PUT' }))
}
