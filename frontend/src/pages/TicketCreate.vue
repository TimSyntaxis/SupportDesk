<script setup>
import { nextTick, onMounted, ref } from 'vue'
import { categories } from '../categories.js'
import { createDemoTicket } from '../ticketsStore.js'

const titleInput = ref(null)
const createdNumber = ref('')
const errors = ref({})

onMounted(() => titleInput.value?.focus())

async function submitTicket(event) {
  const form = event.currentTarget
  const fields = new FormData(form)
  const title = fields.get('title').trim()
  const categoryId = Number(fields.get('categoryId'))
  const description = fields.get('description').trim()

  createdNumber.value = ''
  const fieldErrors = {}

  if (title.length < 5 || title.length > 80) {
    fieldErrors.title = 'Заголовок должен содержать от 5 до 80 символов.'
  }
  if (!categories.some(category => category.id === categoryId)) {
    fieldErrors.categoryId = 'Выберите категорию обращения.'
  }
  if (description.length < 10 || description.length > 500) {
    fieldErrors.description = 'Описание должно содержать от 10 до 500 символов.'
  }

  errors.value = fieldErrors
  const firstInvalidField = Object.keys(fieldErrors)[0]
  if (firstInvalidField) {
    await nextTick()
    form.elements.namedItem(firstInvalidField)?.focus()
    return
  }

  const ticket = createDemoTicket({ title, categoryId, description })
  createdNumber.value = ticket.number
  form.reset()
}
</script>

<template>
  <section class="form-screen" aria-labelledby="create-heading">
    <div class="page-heading">
      <h1 id="create-heading">Новое обращение</h1>
    </div>

    <form class="panel form-panel" novalidate @submit.prevent="submitTicket">
      <div class="field">
        <label for="title">Заголовок</label>
        <input
          id="title"
          ref="titleInput"
          name="title"
          required
          :aria-invalid="Boolean(errors.title)"
          :aria-describedby="errors.title ? 'title-hint title-error' : 'title-hint'"
        />
        <small id="title-hint">От 5 до 80 символов. Пробелы по краям не учитываются.</small>
        <p v-if="errors.title" id="title-error" class="field-error">{{ errors.title }}</p>
      </div>

      <div class="field">
        <label for="categoryId">Категория</label>
        <select
          id="categoryId"
          name="categoryId"
          required
          :aria-invalid="Boolean(errors.categoryId)"
          :aria-describedby="errors.categoryId ? 'category-error' : undefined"
        >
          <option value="" disabled selected>Выберите категорию</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
        <p v-if="errors.categoryId" id="category-error" class="field-error">{{ errors.categoryId }}</p>
      </div>

      <div class="field">
        <label for="description">Описание</label>
        <textarea
          id="description"
          name="description"
          rows="4"
          required
          :aria-invalid="Boolean(errors.description)"
          :aria-describedby="errors.description ? 'description-hint description-error' : 'description-hint'"
        ></textarea>
        <small id="description-hint">Опишите проблему и когда она возникает. От 10 до 500 символов.</small>
        <p v-if="errors.description" id="description-error" class="field-error">{{ errors.description }}</p>
      </div>

      <div class="form-actions">
        <button class="button primary" type="submit">Создать</button>
        <RouterLink class="button secondary" to="/">К списку</RouterLink>
      </div>
      <p v-if="createdNumber" class="form-notice" role="status">
        Обращение {{ createdNumber }} добавлено в демонстрационный журнал до перезагрузки страницы.
      </p>
    </form>
  </section>
</template>
