<script setup>
import { nextTick, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { getCategories } from '../api/catalog.js'
import { useMock } from '../api/http.js'
import { forgetSession, session } from '../api/session.js'
import { createTicket } from '../api/tickets.js'
import { validateTicket } from '../ticketValidation.js'

const router = useRouter()
const emptyForm = { title: '', categoryId: 0, description: '' }
const form = ref({ ...emptyForm })
const errors = ref({})
const submitError = ref('')
const needsLogin = ref(false)
const isSubmitting = ref(false)
const titleInput = ref(null)
const categories = ref([])
const loadingCategories = ref(true)
const categoriesError = ref('')

async function loadCategories() {
  loadingCategories.value = true
  categoriesError.value = ''
  try {
    categories.value = await getCategories()
    if (!categories.value.length) categoriesError.value = 'В справочнике пока нет категорий.'
  } catch (error) {
    if (error.status === 401) {
      forgetSession()
      needsLogin.value = true
    }
    categoriesError.value = error.message
  } finally {
    loadingCategories.value = false
  }
}

onMounted(() => {
  titleInput.value?.focus()
  loadCategories()
})

async function focusFirstError(formElement) {
  const field = Object.keys(errors.value)[0]
  if (field) {
    await nextTick()
    formElement.elements.namedItem(field)?.focus()
  }
}

async function submitTicket(event) {
  if (isSubmitting.value || !categories.value.length) return

  const formElement = event.currentTarget
  const body = {
    title: form.value.title.trim(),
    categoryId: form.value.categoryId,
    description: form.value.description.trim(),
  }
  submitError.value = ''
  errors.value = validateTicket(body, categories.value)
  if (Object.keys(errors.value).length) {
    await focusFirstError(formElement)
    return
  }

  isSubmitting.value = true
  try {
    const created = await createTicket(body)
    form.value = { ...emptyForm }
    await router.push(useMock ? '/' : `/tickets/${created.id}`)
  } catch (error) {
    if (error.status === 401) {
      forgetSession()
      needsLogin.value = true
    }
    submitError.value = error.message
    for (const field of Object.keys(emptyForm)) {
      const message = error.fieldErrors?.[field]?.[0]
      if (message) errors.value[field] = message
    }
  } finally {
    isSubmitting.value = false
  }
  await focusFirstError(formElement)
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
          v-model="form.title"
          name="title"
          required
          :readonly="isSubmitting"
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
          v-model.number="form.categoryId"
          name="categoryId"
          required
          :disabled="isSubmitting || !categories.length"
          :aria-invalid="Boolean(errors.categoryId)"
          :aria-describedby="errors.categoryId ? 'category-error' : undefined"
        >
          <option :value="0" disabled>{{ loadingCategories ? 'Загрузка категорий…' : 'Выберите категорию' }}</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
        <p v-if="errors.categoryId" id="category-error" class="field-error">{{ errors.categoryId }}</p>
        <div v-if="categoriesError" class="field-error">
          <p role="alert">{{ categoriesError }}</p>
          <button v-if="!needsLogin" type="button" class="button secondary" @click="loadCategories">Обновить категории</button>
        </div>
      </div>

      <div class="field">
        <label for="description">Описание</label>
        <textarea
          id="description"
          v-model="form.description"
          name="description"
          rows="4"
          required
          :readonly="isSubmitting"
          :aria-invalid="Boolean(errors.description)"
          :aria-describedby="errors.description ? 'description-hint description-error' : 'description-hint'"
        ></textarea>
        <small id="description-hint">Опишите проблему и когда она возникает. От 10 до 500 символов.</small>
        <p v-if="errors.description" id="description-error" class="field-error">{{ errors.description }}</p>
      </div>

      <div class="form-actions">
        <button class="button primary" type="submit" :disabled="isSubmitting || !categories.length">
          {{ isSubmitting ? 'Создаём…' : 'Создать' }}
        </button>
        <RouterLink class="button secondary" to="/">К списку</RouterLink>
      </div>
      <p v-if="submitError" class="field-error" role="alert">{{ submitError }}</p>
      <RouterLink v-if="needsLogin && !session" to="/login">Войти снова</RouterLink>
    </form>
  </section>
</template>
