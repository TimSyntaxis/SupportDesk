import { computed, readonly, shallowRef } from 'vue'
import { ApiError, requestApi, useMock } from './http.js'

const profile = shallowRef(null)
let restored = false

export const session = readonly(profile)
export const canCreate = computed(() => useMock || session.value?.role === 'Dispatcher')

export function forgetSession() {
  profile.value = null
  restored = true
}

export async function restoreSession() {
  if (useMock || restored) return

  const response = await requestApi('/api/session')
  if (response.status === 401) {
    forgetSession()
  } else if (response.ok && response.data) {
    profile.value = response.data
    restored = true
  }
}

export async function login(credentials) {
  const { ok, status, data } = await requestApi('/api/session', { method: 'POST', body: credentials })
  if (status === 401) throw new ApiError('Неверный логин или пароль.', status)
  if (status === 429) throw new ApiError('Слишком много попыток. Повторите вход через минуту.', status)
  if (!ok || !data) throw new ApiError('Не удалось войти. Проверьте данные и повторите попытку.', status)

  profile.value = data
  restored = true
}

export async function logout() {
  const { ok, status } = await requestApi('/api/session', { method: 'DELETE' })
  if (!ok && status !== 401) throw new ApiError('Не удалось выйти. Повторите попытку.', status)
  forgetSession()
}
