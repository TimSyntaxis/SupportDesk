<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useMock } from '../api/http.js'
import { login } from '../api/session.js'

const router = useRouter()
const username = ref('')
const password = ref('')
const submitted = ref(false)
const pending = ref(false)
const errorMessage = ref('')

async function submitLogin() {
  if (pending.value) return
  if (useMock) {
    submitted.value = true
    return
  }

  errorMessage.value = ''
  pending.value = true
  try {
    await login({ login: username.value, password: password.value })
    password.value = ''
    await router.replace('/')
  } catch (error) {
    errorMessage.value = error.message
  } finally {
    pending.value = false
  }
}
</script>

<template>
  <section class="form-screen login-screen" aria-labelledby="login-heading">
    <div class="page-heading">
      <h1 id="login-heading">Вход</h1>
    </div>

    <form class="panel form-panel" @submit.prevent="submitLogin">
      <div class="field">
        <label for="login">Логин</label>
        <input id="login" v-model.trim="username" name="login" autocomplete="username" maxlength="100" required />
      </div>

      <div class="field">
        <label for="password">Пароль</label>
        <input id="password" v-model="password" name="password" type="password" autocomplete="current-password" maxlength="128" required />
      </div>

      <div class="form-actions">
        <button class="button primary" type="submit" :disabled="pending">{{ pending ? 'Входим…' : 'Войти' }}</button>
      </div>
      <p v-if="submitted" class="form-notice" role="status">Включён режим демонстрации.</p>
      <p v-if="errorMessage" class="field-error" role="alert">{{ errorMessage }}</p>
    </form>
  </section>
</template>
