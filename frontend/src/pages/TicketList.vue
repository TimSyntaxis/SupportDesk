<script setup>
import { onMounted, ref } from 'vue'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'

const screen = ref('loading')
const tickets = ref([])
const errorMessage = ref('')

async function loadTickets() {
  screen.value = 'loading'
  try {
    tickets.value = await getTickets()
    screen.value = tickets.value.length ? 'data' : 'empty'
  } catch (error) {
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
      <RouterLink class="button primary" to="/new">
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
      <TicketTable :items="tickets" aria-labelledby="list-heading" />
    </div>
  </section>
</template>
