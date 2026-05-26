<template>
  <div id="app">
    <!-- Sidebar Navigation -->
    <nav v-if="auth.isAuthenticated" class="sidebar glass">
      <div class="sidebar-logo">
        <span class="logo-icon">⚡</span>
        <span class="logo-text">Net<span class="logo-accent">Sense</span></span>
      </div>

      <ul class="nav-links">
        <li>
          <RouterLink to="/" class="nav-link" active-class="active">
            <span class="nav-icon">📊</span>
            <span>Dashboard</span>
          </RouterLink>
        </li>
        <li>
          <RouterLink to="/targets" class="nav-link" active-class="active">
            <span class="nav-icon">🎯</span>
            <span>Targets</span>
          </RouterLink>
        </li>
        <li>
          <RouterLink to="/alerts" class="nav-link" active-class="active">
            <span class="nav-icon">🔔</span>
            <span>Alerts</span>
            <span v-if="alerts.activeCount > 0" class="alert-badge">{{ alerts.activeCount }}</span>
          </RouterLink>
        </li>
      </ul>

      <div class="sidebar-footer">
        <div class="user-info">
          <div class="user-avatar">{{ auth.user?.username?.charAt(0)?.toUpperCase() }}</div>
          <div class="user-details">
            <div class="user-name">{{ auth.user?.username }}</div>
            <div class="user-email">{{ auth.user?.email }}</div>
          </div>
        </div>
        <button @click="logout" class="btn btn-ghost btn-sm logout-btn">Sign out</button>
      </div>

      <!-- SignalR status indicator -->
      <div class="connection-indicator" :class="signalRConnected ? 'connected' : 'disconnected'">
        <span class="connection-dot"></span>
        <span>{{ signalRConnected ? 'Live' : 'Reconnecting...' }}</span>
      </div>
    </nav>

    <!-- Main content area -->
    <main :class="auth.isAuthenticated ? 'main-with-sidebar' : 'main-full'">
      <RouterView />
    </main>
  </div>
</template>

<script setup>
import { ref, onMounted, provide } from 'vue'
import { RouterView, RouterLink, useRouter } from 'vue-router'
import { useAuthStore, useAlertsStore, useMetricsStore } from './stores/index.js'
import { createSignalRConnection, startConnection } from './api/signalr.js'

const auth = useAuthStore()
const alerts = useAlertsStore()
const metrics = useMetricsStore()
const router = useRouter()
const signalRConnected = ref(false)

async function logout() {
  auth.logout()
  router.push('/login')
}

async function initSignalR() {
  if (!auth.isAuthenticated) return

  const conn = createSignalRConnection()

  conn.on('ReceiveMetric', (metric) => {
    metrics.updateLiveMetric(metric)
  })

  conn.on('ReceiveAlert', (alert) => {
    alerts.addLiveAlert(alert)
  })

  conn.onreconnected(() => { signalRConnected.value = true })
  conn.onclose(() => { signalRConnected.value = false })

  await startConnection()
  signalRConnected.value = conn.state === 'Connected'
}

onMounted(async () => {
  if (auth.isAuthenticated) {
    await alerts.fetchActive()
    await initSignalR()
  }
})

provide('signalRConnected', signalRConnected)
</script>

<style>
#app { display: flex; min-height: 100vh; }

/* Sidebar */
.sidebar {
  width: 240px;
  min-height: 100vh;
  position: fixed;
  left: 0; top: 0; bottom: 0;
  display: flex;
  flex-direction: column;
  padding: 1.5rem 1rem;
  z-index: 100;
  border-right: 1px solid var(--border);
}

.sidebar-logo {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.5rem 0.5rem 2rem;
  font-size: 1.25rem;
  font-weight: 800;
}
.logo-icon { font-size: 1.5rem; }
.logo-accent { color: var(--accent-primary); }

.nav-links { list-style: none; display: flex; flex-direction: column; gap: 0.25rem; flex: 1; }

.nav-link {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding: 0.75rem 1rem;
  border-radius: var(--radius-md);
  color: var(--text-secondary);
  text-decoration: none;
  font-weight: 500;
  font-size: 0.9rem;
  transition: var(--transition);
  position: relative;
}

.nav-link:hover { background: var(--bg-card-hover); color: var(--text-primary); }
.nav-link.active {
  background: rgba(99, 102, 241, 0.15);
  color: var(--accent-primary);
  box-shadow: inset 3px 0 0 var(--accent-primary);
}
.nav-icon { font-size: 1rem; }

.alert-badge {
  margin-left: auto;
  background: var(--accent-red);
  color: white;
  border-radius: 100px;
  font-size: 0.7rem;
  font-weight: 700;
  padding: 0.1rem 0.5rem;
  min-width: 20px;
  text-align: center;
}

.sidebar-footer { margin-top: auto; padding-top: 1rem; border-top: 1px solid var(--border); }

.user-info { display: flex; align-items: center; gap: 0.75rem; padding: 0.75rem 0; }
.user-avatar {
  width: 36px; height: 36px;
  background: linear-gradient(135deg, var(--accent-primary), var(--accent-secondary));
  border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  font-weight: 700; font-size: 0.875rem;
  flex-shrink: 0;
}
.user-details { overflow: hidden; }
.user-name { font-size: 0.875rem; font-weight: 600; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
.user-email { font-size: 0.75rem; color: var(--text-muted); white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }

.logout-btn { width: 100%; justify-content: center; margin-top: 0.5rem; }

.connection-indicator {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 0.75rem;
  padding: 0.5rem;
  margin-top: 0.75rem;
  border-radius: var(--radius-sm);
}
.connection-indicator.connected { color: var(--accent-green); }
.connection-indicator.disconnected { color: var(--accent-yellow); }
.connection-dot {
  width: 8px; height: 8px;
  border-radius: 50%;
  background: currentColor;
  animation: pulse 1.5s infinite;
}

.main-with-sidebar { margin-left: 240px; flex: 1; min-width: 0; width: calc(100vw - 240px); }
.main-full { flex: 1; width: 100%; display: flex; align-items: center; justify-content: center; }
</style>
