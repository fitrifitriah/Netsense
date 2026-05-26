import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '../api/http'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('netsense_token'))
  const user = ref(JSON.parse(localStorage.getItem('netsense_user') || 'null'))

  const isAuthenticated = computed(() => !!token.value)

  async function login(email, password) {
    const { data } = await api.post('/auth/login', { email, password })
    token.value = data.token
    user.value = { username: data.username, email: data.email }
    localStorage.setItem('netsense_token', data.token)
    localStorage.setItem('netsense_user', JSON.stringify(user.value))
  }

  async function register(username, email, password) {
    const { data } = await api.post('/auth/register', { username, email, password })
    token.value = data.token
    user.value = { username: data.username, email: data.email }
    localStorage.setItem('netsense_token', data.token)
    localStorage.setItem('netsense_user', JSON.stringify(user.value))
  }

  function logout() {
    token.value = null
    user.value = null
    localStorage.removeItem('netsense_token')
    localStorage.removeItem('netsense_user')
  }

  return { token, user, isAuthenticated, login, register, logout }
})

export const useTargetsStore = defineStore('targets', () => {
  const targets = ref([])
  const loading = ref(false)

  async function fetchAll() {
    loading.value = true
    try {
      const { data } = await api.get('/targets')
      targets.value = data
    } finally {
      loading.value = false
    }
  }

  async function create(payload) {
    const { data } = await api.post('/targets', payload)
    targets.value.push(data)
    return data
  }

  async function remove(id) {
    await api.delete(`/targets/${id}`)
    targets.value = targets.value.filter(t => t.id !== id)
  }

  function updateStatus(targetId, status) {
    const t = targets.value.find(t => t.id === targetId)
    if (t) t.status = status
  }

  return { targets, loading, fetchAll, create, remove, updateStatus }
})

export const useAlertsStore = defineStore('alerts', () => {
  const alerts = ref([])

  async function fetchActive() {
    const { data } = await api.get('/alerts')
    alerts.value = data
  }

  async function acknowledge(id) {
    await api.post(`/alerts/${id}/acknowledge`)
    alerts.value = alerts.value.filter(a => a.id !== id)
  }

  function addLiveAlert(alert) {
    alerts.value.unshift(alert)
    if (alerts.value.length > 50) alerts.value.pop()
  }

  const activeCount = computed(() => alerts.value.filter(a => a.status === 0).length)

  return { alerts, activeCount, fetchActive, acknowledge, addLiveAlert }
})

export const useMetricsStore = defineStore('metrics', () => {
  // Live metrics map: targetId → latest snapshot
  const liveMetrics = ref({})

  function updateLiveMetric(metric) {
    liveMetrics.value[metric.targetId] = metric
  }

  function getLatestForTarget(targetId) {
    return liveMetrics.value[targetId] || null
  }

  return { liveMetrics, updateLiveMetric, getLatestForTarget }
})
