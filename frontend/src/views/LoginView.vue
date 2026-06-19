<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';

const router = useRouter();
const authStore = useAuthStore();

const email = ref<string>('');
const password = ref<string>('');
const loading = ref<boolean>(false);
const errorMessage = ref<string | null>(null);

async function handleSubmit(): Promise<void> {
  errorMessage.value = null;
  loading.value = true;
  try {
    await authStore.login(email.value, password.value);
    await router.push('/');
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Login failed. Please try again.';
    errorMessage.value = message;
  } finally {
    loading.value = false;
  }
}

interface DemoCredential {
  label: string;
  email: string;
  password: string;
}

const demoCredentials: DemoCredential[] = [
  { label: 'Dispatcher', email: 'dispatcher@fleeteye.com', password: 'Password123!' },
  { label: 'Manager', email: 'manager@fleeteye.com', password: 'Password123!' },
  { label: 'Driver', email: 'driver@fleeteye.com', password: 'Password123!' },
];

function fillCredentials(cred: DemoCredential): void {
  email.value = cred.email;
  password.value = cred.password;
}
</script>

<template>
  <div class="login-page">
    <div class="login-card">
      <div class="login-header">
        <svg
          class="login-logo"
          width="48"
          height="48"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="1.5"
          stroke-linecap="round"
          stroke-linejoin="round"
          aria-hidden="true"
        >
          <circle cx="12" cy="12" r="10" />
          <path d="M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20" />
          <path d="M2 12h20" />
        </svg>
        <h1 class="login-title">FleetEye</h1>
        <p class="login-subtitle">Fleet Management Platform</p>
      </div>

      <form class="login-form" @submit.prevent="handleSubmit" novalidate>
        <div
          v-if="errorMessage"
          class="login-error"
          role="alert"
          aria-live="assertive"
        >
          <svg
            width="20"
            height="20"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            stroke-linecap="round"
            stroke-linejoin="round"
            aria-hidden="true"
          >
            <circle cx="12" cy="12" r="10" />
            <line x1="15" y1="9" x2="9" y2="15" />
            <line x1="9" y1="9" x2="15" y2="15" />
          </svg>
          <span>{{ errorMessage }}</span>
        </div>

        <div class="form-field">
          <label for="login-email" class="form-label">
            Email
            <span class="required-marker" aria-hidden="true">*</span>
          </label>
          <input
            id="login-email"
            v-model="email"
            type="email"
            class="form-input"
            placeholder="you@example.com"
            autocomplete="email"
            aria-required="true"
            :disabled="loading"
          />
        </div>

        <div class="form-field">
          <label for="login-password" class="form-label">
            Password
            <span class="required-marker" aria-hidden="true">*</span>
          </label>
          <input
            id="login-password"
            v-model="password"
            type="password"
            class="form-input"
            placeholder="Enter your password"
            autocomplete="current-password"
            aria-required="true"
            :disabled="loading"
          />
        </div>

        <button
          type="submit"
          class="login-button"
          :disabled="loading || !email || !password"
        >
          <svg
            v-if="loading"
            class="spinner"
            width="20"
            height="20"
            viewBox="0 0 24 24"
            fill="none"
            stroke="currentColor"
            stroke-width="2"
            aria-hidden="true"
          >
            <path d="M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83" />
          </svg>
          <span>{{ loading ? 'Signing in...' : 'Sign In' }}</span>
        </button>
      </form>

      <div class="demo-section">
        <p class="demo-title">Demo Credentials</p>
        <div class="demo-list">
          <button
            v-for="cred in demoCredentials"
            :key="cred.email"
            type="button"
            class="demo-item"
            :disabled="loading"
            @click="fillCredentials(cred)"
          >
            <span class="demo-role">{{ cred.label }}</span>
            <span class="demo-email">{{ cred.email }}</span>
            <span class="demo-password">{{ cred.password }}</span>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  padding: 1rem;
  background: var(--color-neutral-50, #f8fafc);
}

.login-card {
  width: 100%;
  max-width: 400px;
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  padding: 2rem;
}

.login-header {
  text-align: center;
  margin-bottom: 1.5rem;
}

.login-logo {
  color: var(--color-primary-600, #2563eb);
  margin-bottom: 0.75rem;
}

.login-title {
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--color-neutral-900, #0f172a);
  margin: 0 0 0.25rem;
}

.login-subtitle {
  font-size: 0.875rem;
  color: var(--color-neutral-500, #64748b);
  margin: 0;
}

.login-form {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.login-error {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1rem;
  background: var(--color-error-light, #fef2f2);
  color: var(--color-error, #dc2626);
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  line-height: 1.4;
}

.form-field {
  display: flex;
  flex-direction: column;
  gap: 0.375rem;
}

.form-label {
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-700, #334155);
}

.required-marker {
  color: var(--color-error, #dc2626);
  margin-left: 0.125rem;
}

.form-input {
  padding: 0.625rem 0.75rem;
  border: 1px solid var(--color-neutral-300, #cbd5e1);
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  color: var(--color-neutral-900, #0f172a);
  background: #ffffff;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
  outline: none;
}

.form-input:focus {
  border-color: var(--color-primary-500, #3b82f6);
  box-shadow: 0 0 0 3px var(--color-primary-100, rgba(59, 130, 246, 0.15));
}

.form-input:disabled {
  background: var(--color-neutral-100, #f1f5f9);
  cursor: not-allowed;
}

.form-input::placeholder {
  color: var(--color-neutral-400, #94a3b8);
}

.login-button {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 0.625rem 1rem;
  background: var(--color-primary-600, #2563eb);
  color: #ffffff;
  border: none;
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.15s ease, box-shadow 0.15s ease;
  outline: none;
  margin-top: 0.25rem;
}

.login-button:hover:not(:disabled) {
  background: var(--color-primary-700, #1d4ed8);
  box-shadow: var(--shadow-card-hover, 0 4px 6px rgba(0, 0, 0, 0.1));
}

.login-button:focus-visible {
  box-shadow: 0 0 0 3px var(--color-primary-100, rgba(59, 130, 246, 0.15));
}

.login-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.spinner {
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}

.demo-section {
  margin-top: 1.5rem;
  padding-top: 1.5rem;
  border-top: 1px solid var(--color-neutral-200, #e2e8f0);
}

.demo-title {
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  color: var(--color-neutral-500, #64748b);
  margin: 0 0 0.75rem;
  text-align: center;
}

.demo-list {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.demo-item {
  display: grid;
  grid-template-columns: auto 1fr auto;
  gap: 0.5rem;
  align-items: center;
  padding: 0.5rem 0.75rem;
  background: var(--color-neutral-50, #f8fafc);
  border: 1px solid var(--color-neutral-200, #e2e8f0);
  border-radius: var(--radius-md, 0.5rem);
  cursor: pointer;
  font-size: 0.8125rem;
  text-align: left;
  transition: background-color 0.15s ease, border-color 0.15s ease;
}

.demo-item:hover:not(:disabled) {
  background: var(--color-primary-50, #eff6ff);
  border-color: var(--color-primary-200, #bfdbfe);
}

.demo-item:focus-visible {
  outline: 2px solid var(--color-primary-500, #3b82f6);
  outline-offset: 2px;
}

.demo-item:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.demo-role {
  font-weight: 600;
  color: var(--color-primary-700, #1d4ed8);
  min-width: 5rem;
}

.demo-email {
  color: var(--color-neutral-600, #475569);
}

.demo-password {
  font-family: monospace;
  color: var(--color-neutral-500, #64748b);
  font-size: 0.75rem;
}
</style>
