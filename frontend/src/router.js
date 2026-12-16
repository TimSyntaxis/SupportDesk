import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketCreate from './pages/TicketCreate.vue'
import TicketDetails from './pages/TicketDetails.vue'
import Login from './pages/Login.vue'
import NotFound from './pages/NotFound.vue'
import { useMock } from './api/http.js'
import { canCreate, restoreSession, session } from './api/session.js'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', component: TicketList, meta: { requiresSession: true } },
    { path: '/new', component: TicketCreate, meta: { requiresSession: true, requiresDispatcher: true } },
    { path: '/tickets/:id([0-9]+)', name: 'ticket', component: TicketDetails, props: true, meta: { requiresSession: true } },
    { path: '/login', component: Login },
    { path: '/:pathMatch(.*)*', component: NotFound },
  ],
})

router.beforeEach(async (to) => {
  if (useMock && to.name === 'ticket') return '/'
  if (useMock || (!to.meta.requiresSession && to.path !== '/login')) return

  await restoreSession().catch(() => {})
  if (to.meta.requiresSession && !session.value) return '/login'
  if ((to.meta.requiresDispatcher && !canCreate.value) || (to.path === '/login' && session.value)) return '/'
})

export default router
