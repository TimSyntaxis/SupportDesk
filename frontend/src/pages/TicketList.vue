<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { getCategories } from '../api/catalog.js'
import { canCreate, forgetSession } from '../api/session.js'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'

const screen = ref('loading')
const router = useRouter()
const tickets = ref([])
const categories = ref([])
const errorMessage = ref('')

async function loadTickets() {
  screen.value = 'loading'
  try {
    const [journal, categoryOptions] = await Promise.all([getTickets(), getCategories()])
    tickets.value = journal
    categories.value = categoryOptions
    screen.value = tickets.value.length ? 'data' : 'empty'
  } catch (error) {
    if (error.status === 401) {
      forgetSession()
      await router.replace('/login')
      return
    }
    errorMessage.value = error.message
    screen.value = 'error'
  }
}

onMounted(loadTickets)
</script>

<template>
  <section aria-labelledby="list-heading">
    <div class="page-heading list-heading">
      <h1 id="list-heading">Обращения техподдержки</h1>
      <RouterLink v-if="canCreate" class="button primary" to="/new">
        <span class="plus" aria-hidden="true">+</span> Новое обращение
      </RouterLink>
    </div>

    <p v-if="screen === 'loading'" class="panel list-message" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'" class="panel list-message" role="status">Обращений пока нет.</p>
    <div v-else-if="screen === 'error'" class="panel list-message">
      <p class="field-error" role="alert">{{ errorMessage }}</p>
      <button class="button secondary" type="button" @click="loadTickets">Повторить</button>
    </div>
    <div v-else class="panel table-panel" role="region" aria-labelledby="list-heading" tabindex="0">
      <TicketTable :items="tickets" :categories="categories" aria-labelledby="list-heading" />
    </div>
  </section>
</template>
