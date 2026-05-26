import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/index.js'

const routes = [
  { path: '/login', component: () => import('../views/LoginView.vue'), meta: { public: true } },
  { path: '/register', component: () => import('../views/RegisterView.vue'), meta: { public: true } },
  { path: '/', component: () => import('../views/DashboardView.vue') },
  { path: '/targets', component: () => import('../views/TargetsView.vue') },
  { path: '/alerts', component: () => import('../views/AlertsView.vue') },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.isAuthenticated) {
    return '/login'
  }
})

export default router
