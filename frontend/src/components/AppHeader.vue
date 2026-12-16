<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useMock } from '../api/http.js'
import { canCreate, logout, session } from '../api/session.js'

const router = useRouter()
const pending = ref(false)
const errorMessage = ref('')

async function signOut() {
  if (pending.value) return
  pending.value = true
  errorMessage.value = ''
  try {
    await logout()
    await router.replace('/login')
  } catch (error) {
    errorMessage.value = error.message
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <header class="site-header">
    <div class="shell header-inner">
      <div class="brand">
        <span class="brand-mark" aria-hidden="true">S</span>
        SupportDesk
      </div>

      <nav class="navigation" aria-label="Основная навигация">
        <RouterLink v-if="useMock || session" to="/">Обращения</RouterLink>
        <RouterLink v-if="canCreate" to="/new">Создать</RouterLink>
        <RouterLink v-if="!session" to="/login">Вход</RouterLink>
        <template v-else>
          <span class="session-name">{{ session.displayName }}</span>
          <button type="button" class="session-exit" :disabled="pending" @click="signOut">Выйти</button>
        </template>
      </nav>
    </div>
    <p v-if="errorMessage" class="shell session-error" role="alert">{{ errorMessage }}</p>
  </header>
</template>
