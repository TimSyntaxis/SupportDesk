<script setup>
import { nextTick, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { categories } from '../categories.js'
import { createDemoTicket } from '../ticketsStore.js'

const router = useRouter()
const emptyForm = { title: '', categoryId: 0, description: '' }
const form = ref({ ...emptyForm })
const errors = ref({})
const titleInput = ref(null)

onMounted(() => titleInput.value?.focus())

async function submitTicket(event) {
  const formElement = event.currentTarget
  const title = form.value.title.trim()
  const { categoryId } = form.value
  const description = form.value.description.trim()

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
    formElement.elements.namedItem(firstInvalidField)?.focus()
    return
  }

  createDemoTicket({ title, categoryId, description })
  form.value = { ...emptyForm }
  await router.push('/')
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
          :aria-invalid="Boolean(errors.categoryId)"
          :aria-describedby="errors.categoryId ? 'category-error' : undefined"
        >
          <option :value="0" disabled>Выберите категорию</option>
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
          v-model="form.description"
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
    </form>
  </section>
</template>
