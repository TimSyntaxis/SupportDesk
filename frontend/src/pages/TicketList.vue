<script setup>
import TicketTable from '../components/TicketTable.vue'
import { tickets } from '../ticketsStore.js'
</script>

<template>
  <section aria-labelledby="list-heading">
    <div class="page-heading list-heading">
      <h1 id="list-heading">Обращения техподдержки</h1>
      <RouterLink class="button primary" to="/new">
        <span class="plus" aria-hidden="true">+</span> Новое обращение
      </RouterLink>
    </div>

    <div class="panel table-panel" role="region" aria-labelledby="list-heading" tabindex="0">
      <TicketTable :items="tickets" aria-labelledby="list-heading" />
    </div>
  </section>
</template>
