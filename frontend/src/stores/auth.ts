import { ref, computed } from 'vue';
import { defineStore } from 'pinia';
import type { User } from '@/types';
import { login as apiLogin } from '@/api/client';
import { stopConnection } from '@/api/signalr';
import type { HubConnection } from '@microsoft/signalr';

const TOKEN_KEY = 'fleeteye_token';

function decodeJwtPayload(token: string): Record<string, unknown> {
  const parts = token.split('.');
  if (parts.length !== 3) {
    throw new Error('Invalid JWT format');
  }
  const payload = parts[1];
  const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
  const padded = base64.padEnd(base64.length + (4 - (base64.length % 4)) % 4, '=');
  const decoded = atob(padded);
  return JSON.parse(decoded);
}

function extractUser(token: string): User {
  const payload = decodeJwtPayload(token);
  return {
    id: String(payload.sub ?? ''),
    email: String(payload.email ?? ''),
    role: String(payload.role ?? ''),
    fleetId: String(payload.fleet_id ?? ''),
  };
}

export const useAuthStore = defineStore('auth', () => {
  const storedToken = localStorage.getItem(TOKEN_KEY);
  const token = ref<string | null>(storedToken);
  const user = ref<User | null>(storedToken ? extractUser(storedToken) : null);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  const isAuthenticated = computed<boolean>(() => token.value !== null);

  let hubConnection: HubConnection | null = null;

  function setHubConnection(conn: HubConnection): void {
    hubConnection = conn;
  }

  async function login(email: string, password: string): Promise<void> {
    loading.value = true;
    error.value = null;
    try {
      const response = await apiLogin({ email, password });
      token.value = response.token;
      localStorage.setItem(TOKEN_KEY, response.token);
      user.value = extractUser(response.token);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Login failed';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  async function logout(): Promise<void> {
    token.value = null;
    user.value = null;
    localStorage.removeItem(TOKEN_KEY);
    if (hubConnection) {
      try {
        await stopConnection(hubConnection);
      } catch {
        // connection may already be stopped
      }
      hubConnection = null;
    }
  }

  function getFleetId(): string | undefined {
    return user.value?.fleetId;
  }

  return {
    token,
    user,
    loading,
    error,
    isAuthenticated,
    login,
    logout,
    getFleetId,
    setHubConnection,
  };
});
