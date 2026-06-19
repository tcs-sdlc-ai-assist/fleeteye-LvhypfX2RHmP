import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router';
import { useAuthStore } from '@/stores/auth';

const LoginView = () => import('@/views/LoginView.vue');
const DashboardView = () => import('@/views/DashboardView.vue');
const TripManagementView = () => import('@/views/TripManagementView.vue');
const DriverView = () => import('@/views/DriverView.vue');
const GeofenceView = () => import('@/views/GeofenceView.vue');
const MaintenanceView = () => import('@/views/MaintenanceView.vue');
const ReportsView = () => import('@/views/ReportsView.vue');

const routes: RouteRecordRaw[] = [
  {
    path: '/login',
    name: 'Login',
    component: LoginView,
    meta: { requiresAuth: false },
  },
  {
    path: '/',
    name: 'Dashboard',
    component: DashboardView,
    meta: { requiresAuth: true },
  },
  {
    path: '/trips',
    name: 'Trips',
    component: TripManagementView,
    meta: { requiresAuth: true, roles: ['Dispatcher', 'FleetManager', 'Admin'] },
  },
  {
    path: '/driver',
    name: 'Driver',
    component: DriverView,
    meta: { requiresAuth: true, roles: ['Driver', 'Admin'] },
  },
  {
    path: '/geofences',
    name: 'Geofences',
    component: GeofenceView,
    meta: { requiresAuth: true, roles: ['FleetManager', 'Admin'] },
  },
  {
    path: '/maintenance',
    name: 'Maintenance',
    component: MaintenanceView,
    meta: { requiresAuth: true, roles: ['FleetManager', 'Admin'] },
  },
  {
    path: '/reports',
    name: 'Reports',
    component: ReportsView,
    meta: { requiresAuth: true, roles: ['FleetManager', 'Admin'] },
  },
  {
    path: '/:pathMatch(.*)*',
    redirect: '/',
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

router.beforeEach((to) => {
  const authStore = useAuthStore();

  const requiresAuth = to.meta.requiresAuth as boolean | undefined;
  const roles = to.meta.roles as string[] | undefined;

  if (requiresAuth && !authStore.isAuthenticated) {
    return { name: 'Login' };
  }

  if (to.name === 'Login' && authStore.isAuthenticated) {
    return { path: '/' };
  }

  if (roles && roles.length > 0 && authStore.user) {
    const userRole = authStore.user.role;
    if (!roles.includes(userRole)) {
      return { path: '/' };
    }
  }

  return true;
});

export default router;
