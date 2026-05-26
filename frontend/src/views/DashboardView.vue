<template>
  <div class="page container">
    <!-- Header -->
    <div class="page-header">
      <div>
        <h1>Dashboard</h1>
        <p class="page-subtitle">Real-time network health overview</p>
      </div>
      <RouterLink to="/targets" class="btn btn-primary">+ Add Target</RouterLink>
    </div>

    <!-- Global Stats -->
    <div class="grid-4 stats-row animate-in">
      <div class="card stat-card">
        <div class="stat-label">Total Targets</div>
        <div class="stat-value">{{ targets.targets.length }}</div>
        <div class="stat-icon">🎯</div>
      </div>
      <div class="card stat-card stat-green">
        <div class="stat-label">Online</div>
        <div class="stat-value">{{ onlineCount }}</div>
        <div class="stat-icon">✅</div>
      </div>
      <div class="card stat-card stat-yellow">
        <div class="stat-label">Degraded</div>
        <div class="stat-value">{{ degradedCount }}</div>
        <div class="stat-icon">⚠️</div>
      </div>
      <div class="card stat-card stat-red">
        <div class="stat-label">Offline / Alerts</div>
        <div class="stat-value">{{ offlineCount }}</div>
        <div class="stat-icon">🔴</div>
      </div>
    </div>

    <!-- Target Cards Grid -->
    <div v-if="targets.loading" class="loading-state">
      <div class="spinner"></div>
      <p>Loading targets...</p>
    </div>

    <div v-else-if="targets.targets.length === 0" class="empty-state card">
      <div class="empty-icon">📡</div>
      <h3>No targets yet</h3>
      <p>Add your first network target to start monitoring</p>
      <RouterLink to="/targets" class="btn btn-primary" style="margin-top:1rem">Add First Target</RouterLink>
    </div>

    <div v-else class="targets-grid animate-in">
      <div
        v-for="target in targets.targets"
        :key="target.id"
        class="card target-monitor-card"
        :class="getCardClass(target)"
      >
        <div class="target-header">
          <div class="target-info">
            <h3 class="target-name">{{ target.name }}</h3>
            <div class="target-host">{{ target.host }}</div>
          </div>
          <span class="badge" :class="getBadgeClass(target.status)">
            {{ getStatusLabel(target.status) }}
          </span>
        </div>

        <!-- Live metric from SignalR -->
        <div class="metric-display">
          <div v-if="liveMetric(target.id)" class="metric-live">
            <div class="metric-latency" :class="getLatencyClass(liveMetric(target.id)?.latencyMs)">
              {{ Math.round(liveMetric(target.id)?.latencyMs || 0) }}
              <span class="metric-unit">ms</span>
            </div>
            <div class="metric-meta">
              <span>{{ liveMetric(target.id)?.isReachable ? '✓ Reachable' : '✗ Unreachable' }}</span>
              <span v-if="liveMetric(target.id)?.isAnomaly" class="anomaly-tag">
                <span class="anomaly-marker"></span> Anomaly
              </span>
            </div>
          </div>
          <div v-else class="metric-waiting">
            <div class="pulse-dot" style="width:8px;height:8px;background:var(--accent-primary);border-radius:50%;display:inline-block;"></div>
            Waiting for first check...
          </div>
        </div>

        <div class="target-footer">
          <span class="target-type-badge">{{ getTypeLabel(target.type) }}</span>
          <span class="target-port" v-if="target.port">:{{ target.port }}</span>
        </div>
      </div>
    </div>

    <!-- Recent Alerts Panel -->
    <div v-if="alerts.alerts.length > 0" class="alerts-panel card animate-in">
      <div class="panel-header">
        <h2>🔔 Active Alerts</h2>
        <RouterLink to="/alerts" class="btn btn-ghost btn-sm">View All</RouterLink>
      </div>
      <div class="alert-list">
        <div
          v-for="alert in alerts.alerts.slice(0, 5)"
          :key="alert.id"
          class="alert-item"
          :class="'alert-' + getSeverityLabel(alert.severity).toLowerCase()"
        >
          <div class="alert-content">
            <span class="badge" :class="'badge-' + getSeverityLabel(alert.severity).toLowerCase()">
              {{ getSeverityLabel(alert.severity) }}
            </span>
            <span class="alert-msg">{{ alert.message }}</span>
          </div>
          <div class="alert-time">{{ formatTime(alert.createdAt) }}</div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed, onMounted } from 'vue'
import { RouterLink } from 'vue-router'
import { useTargetsStore, useAlertsStore, useMetricsStore } from '../stores/index.js'

const targets = useTargetsStore()
const alerts = useAlertsStore()
const metrics = useMetricsStore()

onMounted(() => targets.fetchAll())

const onlineCount = computed(() => targets.targets.filter(t => t.status === 1).length)
const degradedCount = computed(() => targets.targets.filter(t => t.status === 2).length)
const offlineCount = computed(() => targets.targets.filter(t => t.status === 3).length)

const liveMetric = (id) => metrics.getLatestForTarget(id)

function getStatusLabel(status) {
  return ['Unknown', 'Online', 'Degraded', 'Offline'][status] ?? 'Unknown'
}
function getBadgeClass(status) {
  return ['badge-unknown', 'badge-online', 'badge-degraded', 'badge-offline'][status] ?? 'badge-unknown'
}
function getCardClass(target) {
  if (target.status === 3) return 'card-offline'
  if (target.status === 2) return 'card-degraded'
  return ''
}
function getTypeLabel(type) {
  return ['URL', 'IP', 'HTTP Endpoint', 'DNS'][type] ?? 'URL'
}
function getSeverityLabel(sev) {
  return ['Info', 'Warning', 'Critical'][sev] ?? 'Info'
}
function getLatencyClass(ms) {
  if (!ms) return ''
  if (ms < 100) return 'latency-good'
  if (ms < 500) return 'latency-warn'
  return 'latency-bad'
}
function formatTime(ts) {
  return new Date(ts).toLocaleTimeString()
}
</script>

<style scoped>
.page-header {
  display: flex; align-items: flex-start; justify-content: space-between;
  margin-bottom: 2rem; padding: 2rem 0 0;
}
.page-subtitle { color: var(--text-secondary); margin-top: 0.25rem; }

.stats-row { margin-bottom: 2rem; }
.stat-card {
  position: relative; overflow: hidden;
  display: flex; flex-direction: column; gap: 0.5rem;
}
.stat-label { font-size: 0.8rem; text-transform: uppercase; letter-spacing: 0.05em; color: var(--text-secondary); font-weight: 600; }
.stat-value { font-size: 2.5rem; font-weight: 800; line-height: 1; }
.stat-icon { position: absolute; right: 1rem; top: 50%; transform: translateY(-50%); font-size: 2rem; opacity: 0.2; }
.stat-green .stat-value { color: var(--accent-green); }
.stat-yellow .stat-value { color: var(--accent-yellow); }
.stat-red .stat-value { color: var(--accent-red); }

.targets-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 1.25rem; margin-bottom: 2rem; }
.target-monitor-card { transition: var(--transition); }
.card-offline { border-color: rgba(239,68,68,0.3); background: rgba(239,68,68,0.05); }
.card-degraded { border-color: rgba(245,158,11,0.3); background: rgba(245,158,11,0.05); }

.target-header { display: flex; align-items: flex-start; justify-content: space-between; gap: 1rem; margin-bottom: 1rem; }
.target-name { font-size: 1rem; font-weight: 700; }
.target-host { font-size: 0.8rem; color: var(--text-muted); margin-top: 0.25rem; font-family: monospace; }

.metric-display { padding: 1rem; background: var(--bg-input); border-radius: var(--radius-sm); margin-bottom: 1rem; }
.metric-live { display: flex; flex-direction: column; gap: 0.5rem; }
.metric-latency { font-size: 2rem; font-weight: 800; line-height: 1; }
.metric-unit { font-size: 0.875rem; font-weight: 400; color: var(--text-secondary); }
.latency-good { color: var(--accent-green); }
.latency-warn { color: var(--accent-yellow); }
.latency-bad { color: var(--accent-red); }
.metric-meta { display: flex; align-items: center; gap: 1rem; font-size: 0.8rem; color: var(--text-secondary); }
.anomaly-tag { display: flex; align-items: center; gap: 0.375rem; color: var(--accent-red); font-weight: 600; }
.metric-waiting { font-size: 0.85rem; color: var(--text-muted); display: flex; align-items: center; gap: 0.5rem; }

.target-footer { display: flex; align-items: center; gap: 0.5rem; }
.target-type-badge {
  font-size: 0.75rem; font-weight: 600;
  background: rgba(99,102,241,0.1); color: var(--accent-primary);
  padding: 0.2rem 0.6rem; border-radius: 100px;
}
.target-port { font-size: 0.75rem; color: var(--text-muted); font-family: monospace; }

.alerts-panel { margin-top: 2rem; }
.panel-header { display: flex; align-items: center; justify-content: space-between; margin-bottom: 1.25rem; }
.alert-list { display: flex; flex-direction: column; gap: 0.75rem; }
.alert-item {
  display: flex; align-items: center; justify-content: space-between; gap: 1rem;
  padding: 0.875rem 1rem;
  background: var(--bg-input); border-radius: var(--radius-sm);
  border-left: 3px solid transparent;
}
.alert-critical { border-left-color: var(--accent-red); }
.alert-warning { border-left-color: var(--accent-yellow); }
.alert-info { border-left-color: var(--accent-secondary); }
.alert-content { display: flex; align-items: center; gap: 0.75rem; flex: 1; }
.alert-msg { font-size: 0.875rem; }
.alert-time { font-size: 0.75rem; color: var(--text-muted); white-space: nowrap; }

.loading-state { text-align: center; padding: 4rem; color: var(--text-muted); }
.spinner {
  width: 40px; height: 40px;
  border: 3px solid var(--border);
  border-top-color: var(--accent-primary);
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin: 0 auto 1rem;
}
@keyframes spin { to { transform: rotate(360deg); } }
</style>
