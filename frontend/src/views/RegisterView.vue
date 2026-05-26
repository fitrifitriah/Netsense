<template>
  <div class="auth-page">
    <div class="auth-bg"></div>
    <div class="auth-card card animate-in">
      <div class="auth-logo">
        <span class="logo-icon">⚡</span>
        <h1>Net<span class="logo-accent">Sense</span></h1>
      </div>
      <p class="auth-subtitle">Create your account</p>

      <form @submit.prevent="handleRegister" class="auth-form">
        <div class="form-group">
          <label class="form-label">Username</label>
          <input v-model="username" type="text" class="form-input" placeholder="fitri" required />
        </div>
        <div class="form-group">
          <label class="form-label">Email</label>
          <input v-model="email" type="email" class="form-input" placeholder="you@example.com" required />
        </div>
        <div class="form-group">
          <label class="form-label">Password</label>
          <input v-model="password" type="password" class="form-input" placeholder="Min 8 characters" required minlength="8" />
        </div>

        <div v-if="error" class="error-msg">{{ error }}</div>

        <button type="submit" class="btn btn-primary auth-btn" :disabled="loading">
          {{ loading ? 'Creating account...' : 'Create Account' }}
        </button>
      </form>

      <p class="auth-switch">Already have an account? <RouterLink to="/login">Sign in</RouterLink></p>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '../stores/index.js'

const auth = useAuthStore()
const router = useRouter()
const username = ref(''), email = ref(''), password = ref(''), error = ref(''), loading = ref(false)

async function handleRegister() {
  loading.value = true; error.value = ''
  try {
    await auth.register(username.value, email.value, password.value)
    router.push('/')
  } catch (e) {
    error.value = e.response?.data?.message || 'Registration failed.'
  } finally { loading.value = false }
}
</script>

<style scoped>
.auth-page {
  position: fixed;
  inset: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  overflow: hidden;
}
.auth-bg {
  position: fixed; inset: 0;
  background: radial-gradient(ellipse at 20% 50%, rgba(99,102,241,0.15), transparent 60%),
              radial-gradient(ellipse at 80% 20%, rgba(6,182,212,0.1), transparent 50%);
}
.auth-card { width: 100%; max-width: 420px; padding: 2.5rem; position: relative; z-index: 1; }
.auth-logo { display: flex; align-items: center; gap: 0.75rem; justify-content: center; }
.auth-logo h1 { font-size: 2rem; }
.logo-icon { font-size: 2rem; }
.logo-accent { color: var(--accent-primary); }
.auth-subtitle { text-align: center; color: var(--text-secondary); font-size: 0.9rem; margin: 0.5rem 0 2rem; }
.auth-form { display: flex; flex-direction: column; gap: 1.25rem; }
.auth-btn { width: 100%; justify-content: center; padding: 0.875rem; font-size: 1rem; }
.auth-switch { text-align: center; margin-top: 1.5rem; font-size: 0.875rem; color: var(--text-secondary); }
.auth-switch a { color: var(--accent-primary); text-decoration: none; font-weight: 600; }
.error-msg { background: rgba(239,68,68,0.1); border: 1px solid rgba(239,68,68,0.3); color: var(--accent-red); padding: 0.75rem; border-radius: var(--radius-sm); font-size: 0.875rem; }
</style>
