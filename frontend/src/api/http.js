export const useMock = import.meta.env.VITE_USE_MOCK !== 'false'

export class ApiError extends Error {
  constructor(message, status = null, fieldErrors = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

async function send(path, options) {
  let response
  try {
    response = await fetch(path, { ...options, credentials: 'same-origin' })
  } catch {
    throw new ApiError('Нет связи с сервером.')
  }
  const data = await response.json().catch(() => null)
  return { ok: response.ok, status: response.status, data }
}

export async function requestApi(path, { method = 'GET', body } = {}) {
  const headers = {}
  if (method !== 'GET') {
    const csrf = await send('/api/session/csrf')
    if (!csrf.ok || !csrf.data?.token) {
      throw new ApiError('Не удалось подготовить запрос. Повторите попытку.', csrf.status)
    }
    headers['X-CSRF-TOKEN'] = csrf.data.token
  }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  return send(path, { method, headers, body: JSON.stringify(body) })
}
