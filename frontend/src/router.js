import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketCreate from './pages/TicketCreate.vue'
import Login from './pages/Login.vue'
import NotFound from './pages/NotFound.vue'

export default createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', component: TicketList },
    { path: '/new', component: TicketCreate },
    { path: '/login', component: Login },
    { path: '/:pathMatch(.*)*', component: NotFound },
  ],
})
