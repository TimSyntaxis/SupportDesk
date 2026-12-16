import { categories } from './categories.js'

export function validateTicket({ title, categoryId, description }, categoryOptions = categories) {
  const titleLength = typeof title === 'string' ? [...title.trim()].length : 0
  const descriptionLength = typeof description === 'string' ? [...description.trim()].length : 0
  const errors = {}
  if (titleLength < 5 || titleLength > 80) {
    errors.title = 'Заголовок должен содержать от 5 до 80 символов.'
  }
  if (!categoryOptions.some(category => category.id === categoryId)) {
    errors.categoryId = 'Выберите категорию обращения.'
  }
  if (descriptionLength < 10 || descriptionLength > 500) {
    errors.description = 'Описание должно содержать от 10 до 500 символов.'
  }
  return errors
}
