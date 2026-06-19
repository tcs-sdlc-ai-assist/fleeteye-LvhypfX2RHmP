import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { Alert } from '@/types';

const MAX_ALERTS = 100;

export const useAlertsStore = defineStore('alerts', () => {
  const alerts = ref<Alert[]>([]);
  const maxAlerts = MAX_ALERTS;

  function addAlert(alert: Alert): void {
    alerts.value = [alert, ...alerts.value].slice(0, maxAlerts);
  }

  function clearAlerts(): void {
    alerts.value = [];
  }

  return {
    alerts,
    maxAlerts,
    addAlert,
    clearAlerts,
  };
});
