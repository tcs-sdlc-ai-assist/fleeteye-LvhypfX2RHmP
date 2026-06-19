<script setup lang="ts">
import { ref, computed } from 'vue';
import { useAuthStore } from '@/stores/auth';

const authStore = useAuthStore();

const sidebarOpen = ref<boolean>(false);

const user = computed(() => authStore.user);
const isAuthenticated = computed(() => authStore.isAuthenticated);

const userRole = computed<string>(() => user.value?.role ?? '');

const canViewDashboard = computed<boolean>(() =>
  ['Admin', 'FleetManager', 'Dispatcher', 'Driver'].includes(userRole.value),
);
const canViewTrips = computed<boolean>(() =>
  ['Admin', 'FleetManager', 'Dispatcher', 'Driver'].includes(userRole.value),
);
const canViewGeofences = computed<boolean>(() =>
  ['Admin', 'FleetManager'].includes(userRole.value),
);
const canViewMaintenance = computed<boolean>(() =>
  ['Admin', 'FleetManager'].includes(userRole.value),
);
const canViewReports = computed<boolean>(() =>
  ['Admin', 'FleetManager'].includes(userRole.value),
);

function toggleSidebar(): void {
  sidebarOpen.value = !sidebarOpen.value;
}

function closeSidebar(): void {
  sidebarOpen.value = false;
}

async function handleLogout(): Promise<void> {
  try {
    await authStore.logout();
  } catch {
    // logout is best-effort
  }
}
</script>

<template>
  <div class="app-shell">
    <header class="app-header">
      <button
        class="hamburger-btn"
        type="button"
        aria-label="Toggle navigation menu"
        @click="toggleSidebar"
      >
        <svg
          width="24"
          height="24"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="2"
          stroke-linecap="round"
          stroke-linejoin="round"
          aria-hidden="true"
        >
          <line x1="3" y1="6" x2="21" y2="6" />
          <line x1="3" y1="12" x2="21" y2="12" />
          <line x1="3" y1="18" x2="21" y2="18" />
        </svg>
      </button>
      <h1 class="app-title">FleetEye</h1>
      <div v-if="isAuthenticated && user" class="user-info">
        <span class="user-email">{{ user.email }}</span>
        <span class="user-role" role="status">{{ user.role }}</span>
        <button class="logout-btn" type="button" @click="handleLogout">
          Logout
        </button>
      </div>
    </header>

    <div class="app-body">
      <div
        v-if="sidebarOpen"
        class="sidebar-overlay"
        @click="closeSidebar"
      />
      <nav
        class="sidebar"
        :class="{ 'sidebar--open': sidebarOpen }"
        aria-label="Main navigation"
      >
        <ul class="nav-list">
          <li v-if="canViewDashboard">
            <router-link to="/" class="nav-link" @click="closeSidebar">
              <svg
                width="24"
                height="24"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
                aria-hidden="true"
              >
                <rect x="3" y="3" width="7" height="7" />
                <rect x="14" y="3" width="7" height="7" />
                <rect x="3" y="14" width="7" height="7" />
                <rect x="14" y="14" width="7" height="7" />
              </svg>
              <span>Dashboard</span>
            </router-link>
          </li>
          <li v-if="canViewTrips">
            <router-link to="/trips" class="nav-link" @click="closeSidebar">
              <svg
                width="24"
                height="24"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
                aria-hidden="true"
              >
                <path d="M12 2L2 7l10 5 10-5-10-5z" />
                <path d="M2 17l10 5 10-5" />
                <path d="M2 12l10 5 10-5" />
              </svg>
              <span>Trips</span>
            </router-link>
          </li>
          <li v-if="canViewGeofences">
            <router-link to="/geofences" class="nav-link" @click="closeSidebar">
              <svg
                width="24"
                height="24"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
                aria-hidden="true"
              >
                <polygon points="1 6 1 22 8 18 16 22 23 18 23 2 16 6 8 2 1 6" />
                <line x1="8" y1="2" x2="8" y2="18" />
                <line x1="16" y1="6" x2="16" y2="22" />
              </svg>
              <span>Geofences</span>
            </router-link>
          </li>
          <li v-if="canViewMaintenance">
            <router-link to="/maintenance" class="nav-link" @click="closeSidebar">
              <svg
                width="24"
                height="24"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
                aria-hidden="true"
              >
                <path d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z" />
              </svg>
              <span>Maintenance</span>
            </router-link>
          </li>
          <li v-if="canViewReports">
            <router-link to="/reports" class="nav-link" @click="closeSidebar">
              <svg
                width="24"
                height="24"
                viewBox="0 0 24 24"
                fill="none"
                stroke="currentColor"
                stroke-width="2"
                stroke-linecap="round"
                stroke-linejoin="round"
                aria-hidden="true"
              >
                <line x1="18" y1="20" x2="18" y2="10" />
                <line x1="12" y1="20" x2="12" y2="4" />
                <line x1="6" y1="20" x2="6" y2="14" />
              </svg>
              <span>Reports</span>
            </router-link>
          </li>
        </ul>
      </nav>

      <main class="main-content">
        <slot />
      </main>
    </div>
  </div>
</template>

<style scoped>
.app-shell {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
}

.app-header {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 16px;
  height: 56px;
  background-color: #1e293b;
  color: #f8fafc;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12);
  position: sticky;
  top: 0;
  z-index: 30;
}

.hamburger-btn {
  display: none;
  background: none;
  border: none;
  color: inherit;
  cursor: pointer;
  padding: 4px;
  border-radius: 4px;
  transition: background-color 0.15s ease;
}

.hamburger-btn:hover {
  background-color: rgba(255, 255, 255, 0.1);
}

.hamburger-btn:focus-visible {
  outline: 2px solid #60a5fa;
  outline-offset: 2px;
}

.app-title {
  font-size: 1.25rem;
  font-weight: 700;
  margin: 0;
  letter-spacing: -0.025em;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-left: auto;
  font-size: 0.875rem;
}

.user-email {
  color: #cbd5e1;
}

.user-role {
  background-color: #334155;
  color: #93c5fd;
  padding: 2px 8px;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 500;
}

.logout-btn {
  background: none;
  border: 1px solid #475569;
  color: #f8fafc;
  padding: 4px 12px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.8125rem;
  transition: background-color 0.15s ease, border-color 0.15s ease;
}

.logout-btn:hover {
  background-color: #334155;
  border-color: #64748b;
}

.logout-btn:focus-visible {
  outline: 2px solid #60a5fa;
  outline-offset: 2px;
}

.app-body {
  display: flex;
  flex: 1;
  position: relative;
}

.sidebar-overlay {
  display: none;
}

.sidebar {
  width: 250px;
  min-width: 250px;
  background-color: #f1f5f9;
  border-right: 1px solid #e2e8f0;
  padding: 16px 0;
  overflow-y: auto;
}

.nav-list {
  list-style: none;
  margin: 0;
  padding: 0;
}

.nav-list li {
  margin: 0;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 20px;
  color: #334155;
  text-decoration: none;
  font-size: 0.9375rem;
  font-weight: 500;
  border-radius: 0;
  transition: background-color 0.15s ease, color 0.15s ease;
}

.nav-link:hover {
  background-color: #e2e8f0;
  color: #1e293b;
}

.nav-link:focus-visible {
  outline: 2px solid #3b82f6;
  outline-offset: -2px;
}

.main-content {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
  background-color: #ffffff;
}

@media (max-width: 768px) {
  .hamburger-btn {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .sidebar {
    position: fixed;
    top: 56px;
    left: 0;
    bottom: 0;
    z-index: 20;
    transform: translateX(-100%);
    transition: transform 0.25s ease;
    box-shadow: none;
  }

  .sidebar--open {
    transform: translateX(0);
    box-shadow: 4px 0 12px rgba(0, 0, 0, 0.15);
  }

  .sidebar-overlay {
    display: block;
    position: fixed;
    top: 56px;
    left: 0;
    right: 0;
    bottom: 0;
    background-color: rgba(0, 0, 0, 0.4);
    z-index: 15;
  }

  .main-content {
    padding: 16px;
  }
}
</style>
