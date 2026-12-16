export const useMock = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = (import.meta.env.VITE_API_BASE_URL ?? (import.meta.env.DEV ? 'http://localhost:5000' : '')).replace(/\/+$/, '')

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
    response = await fetch(`${baseUrl}${path}`, { ...options, credentials: 'include' })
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

export function readResponse({ ok, status, data }) {
  if (ok && data !== null) {
    return data
  }
  if (ok) {
    throw new ApiError('Сервер вернул непонятный ответ.', status)
  }
  if (status === 400) {
    throw new ApiError('Проверьте поля и повторите запрос.', status, data?.errors)
  }
  if (status === 401) {
    throw new ApiError('Войдите в систему, чтобы продолжить.', status)
  }
  if (status === 403) {
    throw new ApiError(data?.error ?? 'Для этого действия нужны другие права.', status)
  }
  if (status === 404) {
    throw new ApiError('Запись не найдена.', status)
  }
  if (status === 409) {
    throw new ApiError(data?.error ?? 'Запись изменилась. Обновите страницу и повторите попытку.', status)
  }
  if (status >= 500) {
    throw new ApiError('Сервер не смог обработать запрос.', status)
  }
  throw new ApiError(`Не удалось выполнить запрос (HTTP ${status}).`, status)
}
