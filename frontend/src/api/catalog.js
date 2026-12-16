import { categories as mockCategories } from '../categories.js'
import { readResponse, requestApi, useMock } from './http.js'

export async function getCategories() {
  return useMock ? mockCategories : readResponse(await requestApi('/api/categories'))
}

export async function getSpecialists() {
  return readResponse(await requestApi('/api/specialists'))
}
