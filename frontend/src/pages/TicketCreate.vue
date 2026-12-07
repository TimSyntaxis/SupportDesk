<script setup>
import { onMounted, ref } from 'vue'
import { categories } from '../categories.js'
import { createDemoTicket } from '../ticketsStore.js'

const titleInput = ref(null)
const createdNumber = ref('')
const error = ref('')

onMounted(() => titleInput.value?.focus())

function submitTicket(event) {
  const form = event.currentTarget
  const fields = new FormData(form)
  const title = fields.get('title').trim()
  const categoryId = Number(fields.get('categoryId'))
  const description = fields.get('description').trim()

  error.value = ''
  createdNumber.value = ''

  if (title.length < 5 || description.length < 10) {
    error.value = 'Введите от 5 символов в заголовке и от 10 в описании. Пробелы по краям не учитываются.'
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

    <form class="panel form-panel" @submit.prevent="submitTicket">
      <div class="field">
        <label for="title">Заголовок</label>
        <input id="title" ref="titleInput" name="title" minlength="5" maxlength="80"
          required aria-describedby="title-hint" />
        <small id="title-hint">От 5 до 80 символов</small>
      </div>

      <div class="field">
        <label for="categoryId">Категория</label>
        <select id="categoryId" name="categoryId" required>
          <option value="" disabled selected>Выберите категорию</option>
          <option v-for="category in categories" :key="category.id" :value="category.id">
            {{ category.name }}
          </option>
        </select>
      </div>

      <div class="field">
        <label for="description">Описание</label>
        <textarea id="description" name="description" rows="4" minlength="10" maxlength="500"
          required aria-describedby="description-hint"></textarea>
        <small id="description-hint">Опишите проблему и когда она возникает. От 10 до 500 символов.</small>
      </div>

      <div class="form-actions">
        <button class="button primary" type="submit">Создать</button>
        <RouterLink class="button secondary" to="/">К списку</RouterLink>
      </div>
      <p v-if="error" class="form-notice" role="alert">{{ error }}</p>
      <p v-if="createdNumber" class="form-notice" role="status">
        Обращение {{ createdNumber }} добавлено в демонстрационный журнал до перезагрузки страницы.
      </p>
    </form>
  </section>
</template>
