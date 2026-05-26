<template>
  <div class="page container">
    <div class="page-header">
      <div>
        <h1>🔔 Alerts</h1>
        <p class="page-subtitle">{{ alerts.alerts.length }} active alert{{ alerts.alerts.length !== 1 ? 's' : '' }}</p>
      </div>
      <button @click="alerts.fetchActive()" class="btn btn-ghost">↻ Refresh</button>
    </div>

    <div v-if="alerts.alerts.length === 0" class="empty-state card animate-in">
      <div class="empty-icon">✅</div>
      <h3>All clear!</h3>
      <p>No active alerts. Your network is healthy.</p>
    </div>

    <div v-else class="alerts-list animate-in">
      <div
        v-for="alert in alerts.alerts"
        :key="alert.id"
        class="card alert-card"
        :class="'sev-' + getSeverityLabel(alert.severity).toLowerCase()"
      >
        <div class="alert-left">
          <span class="sev-icon">{{ getSeverityIcon(alert.severity) }}</span>
          <div class="alert-body">
            <div class="alert-target">{{ alert.targetName }}</div>
            <div class="alert-message">{{ alert.message }}</div>
            <div class="alert-time">🕐 {{ formatDateTime(alert.createdAt) }}</div>
          </div>
        </div>
        <div class="alert-right">
          <span class="badge" :class="'badge-' + getSeverityLabel(alert.severity).toLowerCase()">
            {{ getSeverityLabel(alert.severity) }}
          </span>
          <div v-if="alert.latencyAtAlert" class="latency-at-alert">
            {{ Math.round(alert.latencyAtAlert) }}ms
          </div>
          <button @click="alerts.acknowledge(alert.id)" class="btn btn-ghost btn-sm">
            Acknowledge
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useAlertsStore } from '../stores/index.js'

const alerts = useAlertsStore()
onMounted(() => alerts.fetchActive())

function getSeverityLabel(s) { return ['Info', 'Warning', 'Critical'][s] ?? 'Info' }
function getSeverityIcon(s) { return ['ℹ️', '⚠️', '🚨'][s] ?? 'ℹ️' }
function formatDateTime(ts) { return new Date(ts).toLocaleString() }
</script>

<style scoped>
.page-header { display: flex; align-items: flex-start; justify-content: space-between; margin-bottom: 2rem; padding: 2rem 0 0; }
.page-subtitle { color: var(--text-secondary); margin-top: 0.25rem; }
.alerts-list { display: flex; flex-direction: column; gap: 1rem; }
.alert-card { display: flex; align-items: center; justify-content: space-between; gap: 1.5rem; padding: 1.25rem 1.5rem; }
.sev-critical { border-left: 4px solid var(--accent-red); }
.sev-warning { border-left: 4px solid var(--accent-yellow); }
.sev-info { border-left: 4px solid var(--accent-secondary); }
.alert-left { display: flex; align-items: center; gap: 1rem; flex: 1; }
.sev-icon { font-size: 1.5rem; flex-shrink: 0; }
.alert-body { display: flex; flex-direction: column; gap: 0.25rem; }
.alert-target { font-weight: 700; font-size: 1rem; }
.alert-message { color: var(--text-secondary); font-size: 0.875rem; }
.alert-time { color: var(--text-muted); font-size: 0.8rem; }
.alert-right { display: flex; flex-direction: column; align-items: flex-end; gap: 0.75rem; }
.latency-at-alert { font-size: 0.85rem; color: var(--accent-yellow); font-weight: 600; font-family: monospace; }
</style>
