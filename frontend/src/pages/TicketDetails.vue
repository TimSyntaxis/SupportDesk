<script setup>
import { computed, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { getCategories, getSpecialists } from '../api/catalog.js'
import { forgetSession, session } from '../api/session.js'
import { assignTicket, changeTicketStatus, getTicket, recordFirstResponse } from '../api/tickets.js'
import { statusLabels } from '../ticketStatus.js'

const props = defineProps({ id: { type: String, required: true } })
const router = useRouter()
const ticket = ref(null)
const categories = ref([])
const specialists = ref([])
const assigneeId = ref(0)
const loadError = ref('')
const actionError = ref('')
const pending = ref(false)

const isDispatcher = computed(() => session.value?.role === 'Dispatcher')
const isAssignee = computed(() => session.value?.role === 'SupportSpecialist'
  && session.value.id === ticket.value?.assigneeUserId)
const canAssign = computed(() => isDispatcher.value && ticket.value?.status === 'New')
const canStart = computed(() => isAssignee.value && ticket.value?.status === 'New')
const canRespond = computed(() => isAssignee.value && ticket.value?.status === 'InProgress')
const assigneeName = computed(() => {
  const id = ticket.value?.assigneeUserId
  if (id == null) return 'Не назначен'
  if (isAssignee.value) return session.value.displayName
  return specialists.value.find(specialist => specialist.id === id)?.displayName ?? `ID ${id}`
})
const categoryName = computed(() => categories.value.find(category => category.id === ticket.value?.categoryId)?.name)

async function reauthenticate(error) {
  if (error.status !== 401) return false
  forgetSession()
  await router.replace('/login')
  return true
}

async function loadTicket() {
  const id = props.id
  ticket.value = null
  loadError.value = ''
  actionError.value = ''
  try {
    const [record, categoryOptions, specialistOptions] = await Promise.all([
      getTicket(id),
      getCategories(),
      isDispatcher.value ? getSpecialists() : [],
    ])
    if (props.id !== id) return
    categories.value = categoryOptions
    specialists.value = specialistOptions
    ticket.value = record
    assigneeId.value = record.assigneeUserId ?? 0
  } catch (error) {
    if (props.id === id && !await reauthenticate(error)) loadError.value = error.message
  }
}

async function updateTicket(operation) {
  if (pending.value) return
  const routeId = props.id
  pending.value = true
  actionError.value = ''
  try {
    const updated = await operation(ticket.value.id)
    if (props.id === routeId) {
      ticket.value = updated
      assigneeId.value = updated.assigneeUserId ?? 0
    }
  } catch (error) {
    if (props.id === routeId && !await reauthenticate(error)) actionError.value = error.message
  } finally {
    pending.value = false
  }
}

watch(() => props.id, loadTicket, { immediate: true })
</script>

<template>
  <section class="ticket-screen">
    <div class="page-heading ticket-heading">
      <h1>{{ ticket?.number ?? 'Обращение' }}</h1>
      <RouterLink class="button secondary" to="/">К журналу</RouterLink>
    </div>

    <div v-if="loadError" class="panel list-message">
      <p class="field-error" role="alert">{{ loadError }}</p>
      <button class="button secondary" type="button" @click="loadTicket">Повторить</button>
    </div>
    <p v-else-if="!ticket" class="panel list-message" role="status">Загрузка обращения…</p>
    <article v-else class="panel ticket-card">
      <p class="ticket-id">ID {{ ticket.id }}</p>
      <h2>{{ ticket.title }}</h2>
      <p class="ticket-text">{{ ticket.description }}</p>

      <dl class="ticket-facts">
        <div>
          <dt>Статус</dt>
          <dd><span class="status" :class="`status-${ticket.status}`">{{ statusLabels[ticket.status] }}</span></dd>
        </div>
        <div>
          <dt>Категория</dt>
          <dd>{{ categoryName ?? `ID ${ticket.categoryId}` }}</dd>
        </div>
        <div>
          <dt>Приоритет</dt>
          <dd>{{ ticket.priority === 'Urgent' ? 'Срочный' : 'Обычный' }}</dd>
        </div>
        <div>
          <dt>Исполнитель</dt>
          <dd>{{ assigneeName }}</dd>
        </div>
        <div v-if="ticket.firstResponseAt">
          <dt>Первый ответ</dt>
          <dd>{{ new Date(ticket.firstResponseAt).toLocaleString('ru-RU') }}</dd>
        </div>
      </dl>

      <form v-if="canAssign" class="assignment-form" @submit.prevent="updateTicket(id => assignTicket(id, assigneeId))">
        <div class="field">
          <label for="assignee">Назначить исполнителя</label>
          <select id="assignee" v-model="assigneeId" :disabled="pending">
            <option :value="0" disabled>Выберите специалиста</option>
            <option v-for="specialist in specialists" :key="specialist.id" :value="specialist.id">
              {{ specialist.displayName }}
            </option>
          </select>
        </div>
        <button class="button primary" type="submit" :disabled="pending || !assigneeId || assigneeId === ticket.assigneeUserId">
          Назначить
        </button>
      </form>

      <div v-if="canStart || canRespond || canAssign" class="form-actions ticket-actions">
        <button v-if="canStart" type="button" class="button primary" :disabled="pending"
          @click="updateTicket(id => changeTicketStatus(id, 'InProgress'))">Взять в работу</button>
        <button v-if="canRespond && !ticket.firstResponseAt" type="button" class="button primary" :disabled="pending"
          @click="updateTicket(recordFirstResponse)">Зафиксировать первый ответ</button>
        <button v-if="canRespond && ticket.firstResponseAt" type="button" class="button primary" :disabled="pending"
          @click="updateTicket(id => changeTicketStatus(id, 'Closed'))">Закрыть обращение</button>
        <button v-if="canAssign || canRespond" type="button" class="button secondary" :disabled="pending"
          @click="updateTicket(id => changeTicketStatus(id, 'Cancelled'))">Отменить обращение</button>
      </div>
      <p v-if="actionError" class="field-error" role="alert">{{ actionError }}</p>
    </article>
  </section>
</template>
