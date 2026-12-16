<script setup>
import { categories } from '../categories.js'

defineProps({
  items: { type: Array, required: true },
})

const statusLabels = {
  New: 'Новое',
  InProgress: 'В работе',
  Closed: 'Закрыто',
  Cancelled: 'Отменено',
}

const categoryNames = new Map(categories.map(({ id, name }) => [id, name]))
</script>

<template>
  <table>
    <thead>
      <tr>
        <th scope="col">Номер</th>
        <th scope="col">Заголовок</th>
        <th scope="col">Категория</th>
        <th scope="col">Статус</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <th scope="row" class="request-number">{{ item.number }}</th>
        <td>
          {{ item.title }}
          <details v-if="item.description" class="ticket-description">
            <summary>Описание</summary>
            <p>{{ item.description }}</p>
          </details>
        </td>
        <td>
          <span class="category-name">{{ categoryNames.get(item.categoryId) }}</span>
          <span class="category-id">ID {{ item.categoryId }}</span>
        </td>
        <td><span class="status" :class="`status-${item.status}`">{{ statusLabels[item.status] }}</span></td>
      </tr>
    </tbody>
  </table>
</template>
