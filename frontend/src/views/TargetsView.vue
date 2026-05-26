<template>
  <div class="page container">
    <div class="page-header">
      <div>
        <h1>Targets</h1>
        <p class="page-subtitle">Manage your monitored hosts and endpoints</p>
      </div>
      <button @click="showForm = !showForm" class="btn btn-primary">
        {{ showForm ? '✕ Cancel' : '+ Add Target' }}
      </button>
    </div>

    <!-- Add Target Form -->
    <div v-if="showForm" class="card add-form animate-in">
      <h3 style="margin-bottom:1.5rem">New Monitoring Target</h3>
      <form @submit.prevent="handleCreate" class="form-grid">
        <div class="form-group">
          <label class="form-label">Name</label>
          <input v-model="form.name" type="text" class="form-input" placeholder="Google DNS" required />
        </div>
        <div class="form-group">
          <label class="form-label">Host / URL</label>
          <input v-model="form.host" type="text" class="form-input" placeholder="8.8.8.8 or google.com" required />
        </div>
        <div class="form-group">
          <label class="form-label">Type</label>
          <select v-model="form.type" class="form-select">
            <option value="0">URL</option>
            <option value="1">IP Address (Ping)</option>
            <option value="2">HTTP Endpoint</option>
            <option value="3">DNS Check</option>
          </select>
        </div>
        <div class="form-group">
          <label class="form-label">Port (optional)</label>
          <input v-model.number="form.port" type="number" class="form-input" placeholder="443" />
        </div>
        <div class="form-group">
          <label class="form-label">Expected HTTP Status (optional)</label>
          <input v-model="form.expectedStatusCode" type="text" class="form-input" placeholder="200" />
        </div>
        <div class="form-actions">
          <button type="submit" class="btn btn-primary" :disabled="creating">
            {{ creating ? 'Adding...' : 'Add Target' }}
          </button>
        </div>
      </form>
      <div v-if="formError" class="error-msg">{{ formError }}</div>
    </div>

    <!-- Targets Table -->
    <div class="card targets-table animate-in">
      <div v-if="targets.loading" class="loading-state">
        <div class="spinner"></div>
      </div>
      <div v-else-if="targets.targets.length === 0" class="empty-state">
        <div class="empty-icon">📡</div>
        <h3>No targets yet</h3>
        <p>Click "Add Target" to start monitoring</p>
      </div>
      <table v-else class="table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Host</th>
            <th>Type</th>
            <th>Status</th>
            <th>Active</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="target in targets.targets" :key="target.id" class="table-row">
            <td class="target-name-cell">{{ target.name }}</td>
            <td class="host-cell"><code>{{ target.host }}</code><span v-if="target.port" class="port">:{{ target.port }}</span></td>
            <td><span class="type-chip">{{ getTypeLabel(target.type) }}</span></td>
            <td><span class="badge" :class="getBadgeClass(target.status)">{{ getStatusLabel(target.status) }}</span></td>
            <td>
              <span class="active-dot" :class="target.isActive ? 'active' : 'inactive'">
                {{ target.isActive ? '● Active' : '○ Paused' }}
              </span>
            </td>
            <td>
              <button @click="deleteTarget(target.id)" class="btn btn-danger btn-sm">Delete</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, reactive } from 'vue'
import { useTargetsStore } from '../stores/index.js'

const targets = useTargetsStore()
const showForm = ref(false)
const creating = ref(false)
const formError = ref('')
const form = reactive({ name: '', host: '', type: '0', port: null, expectedStatusCode: '' })

onMounted(() => targets.fetchAll())

async function handleCreate() {
  creating.value = true; formError.value = ''
  try {
    await targets.create({
      name: form.name, host: form.host,
      type: parseInt(form.type),
      port: form.port || null,
      expectedStatusCode: form.expectedStatusCode || null
    })
    Object.assign(form, { name: '', host: '', type: '0', port: null, expectedStatusCode: '' })
    showForm.value = false
  } catch (e) {
    formError.value = e.response?.data?.message || 'Failed to add target.'
  } finally { creating.value = false }
}

async function deleteTarget(id) {
  if (!confirm('Delete this target? All its metrics and alerts will be removed.')) return
  await targets.remove(id)
}

function getStatusLabel(s) { return ['Unknown', 'Online', 'Degraded', 'Offline'][s] ?? 'Unknown' }
function getBadgeClass(s) { return ['badge-unknown', 'badge-online', 'badge-degraded', 'badge-offline'][s] ?? 'badge-unknown' }
function getTypeLabel(t) { return ['URL', 'IP Ping', 'HTTP Endpoint', 'DNS'][t] ?? 'URL' }
</script>

<style scoped>
.page-header { display: flex; align-items: flex-start; justify-content: space-between; margin-bottom: 2rem; padding: 2rem 0 0; }
.page-subtitle { color: var(--text-secondary); margin-top: 0.25rem; }
.add-form { margin-bottom: 2rem; }
.form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 1.25rem; }
.form-actions { grid-column: 1 / -1; }
.error-msg { margin-top: 1rem; background: rgba(239,68,68,0.1); border: 1px solid rgba(239,68,68,0.3); color: var(--accent-red); padding: 0.75rem; border-radius: var(--radius-sm); font-size: 0.875rem; }

.table { width: 100%; border-collapse: collapse; }
.table th { text-align: left; padding: 0.875rem 1rem; font-size: 0.75rem; font-weight: 600; text-transform: uppercase; letter-spacing: 0.05em; color: var(--text-secondary); border-bottom: 1px solid var(--border); }
.table-row { border-bottom: 1px solid var(--border); transition: var(--transition); }
.table-row:hover { background: var(--bg-card-hover); }
.table-row:last-child { border-bottom: none; }
.table td { padding: 1rem; font-size: 0.9rem; vertical-align: middle; }
.target-name-cell { font-weight: 600; }
.host-cell code { font-family: monospace; font-size: 0.85rem; color: var(--accent-secondary); }
.port { color: var(--text-muted); font-size: 0.8rem; }
.type-chip { background: rgba(99,102,241,0.1); color: var(--accent-primary); padding: 0.2rem 0.6rem; border-radius: 100px; font-size: 0.75rem; font-weight: 600; }
.active-dot.active { color: var(--accent-green); font-size: 0.85rem; }
.active-dot.inactive { color: var(--text-muted); font-size: 0.85rem; }
.loading-state { text-align: center; padding: 3rem; color: var(--text-muted); }
.spinner { width: 36px; height: 36px; border: 3px solid var(--border); border-top-color: var(--accent-primary); border-radius: 50%; animation: spin 1s linear infinite; margin: 0 auto; }
@keyframes spin { to { transform: rotate(360deg); } }
@media (max-width: 768px) { .form-grid { grid-template-columns: 1fr; } }
</style>
