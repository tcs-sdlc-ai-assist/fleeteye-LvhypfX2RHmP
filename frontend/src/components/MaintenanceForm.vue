<script setup lang="ts">
import { ref, computed } from 'vue';
import type { Vehicle, MaintenancePlanCreateRequest } from '@/types';

const props = defineProps<{
  vehicles: Vehicle[];
}>();

const emit = defineEmits<{
  (e: 'submit', data: MaintenancePlanCreateRequest): void;
}>();

const vehicleId = ref<string>('');
const intervalKm = ref<string>('');
const intervalDays = ref<string>('');
const lastServiceDate = ref<string>('');
const errors = ref<Record<string, string>>({});

function validate(): boolean {
  const newErrors: Record<string, string> = {};

  if (!vehicleId.value) {
    newErrors.vehicleId = 'Vehicle is required';
  }
  if (!intervalKm.value || Number(intervalKm.value) <= 0) {
    newErrors.intervalKm = 'Interval KM must be a positive number';
  }
  if (!intervalDays.value || Number(intervalDays.value) <= 0) {
    newErrors.intervalDays = 'Interval days must be a positive number';
  }
  if (!lastServiceDate.value) {
    newErrors.lastServiceDate = 'Last service date is required';
  }

  errors.value = newErrors;
  return Object.keys(newErrors).length === 0;
}

const isValid = computed<boolean>(() => {
  return (
    vehicleId.value !== '' &&
    intervalKm.value !== '' &&
    Number(intervalKm.value) > 0 &&
    intervalDays.value !== '' &&
    Number(intervalDays.value) > 0 &&
    lastServiceDate.value !== ''
  );
});

function handleSubmit(): void {
  if (!validate()) {
    return;
  }

  emit('submit', {
    vehicleId: vehicleId.value,
    intervalKm: Number(intervalKm.value),
    intervalDays: Number(intervalDays.value),
    lastServiceDate: lastServiceDate.value,
  });

  vehicleId.value = '';
  intervalKm.value = '';
  intervalDays.value = '';
  lastServiceDate.value = '';
  errors.value = {};
}
</script>

<template>
  <form class="maintenance-form" novalidate @submit.prevent="handleSubmit">
    <h2 class="form-title">Create Maintenance Plan</h2>

    <div class="form-field">
      <label for="maint-vehicle" class="form-label">
        Vehicle <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <select
        id="maint-vehicle"
        v-model="vehicleId"
        class="form-select"
        aria-required="true"
        :aria-invalid="!!errors.vehicleId"
        :aria-describedby="errors.vehicleId ? 'maint-vehicle-error' : undefined"
      >
        <option value="" disabled>Select a vehicle</option>
        <option
          v-for="vehicle in props.vehicles"
          :key="vehicle.id"
          :value="vehicle.id"
        >
          {{ vehicle.plate }} ({{ vehicle.type }})
        </option>
      </select>
      <p
        v-if="errors.vehicleId"
        id="maint-vehicle-error"
        class="field-error"
        role="alert"
      >
        {{ errors.vehicleId }}
      </p>
    </div>

    <div class="form-field">
      <label for="maint-interval-km" class="form-label">
        Interval (KM) <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="maint-interval-km"
        v-model="intervalKm"
        type="number"
        min="1"
        class="form-input"
        placeholder="e.g. 10000"
        aria-required="true"
        :aria-invalid="!!errors.intervalKm"
        :aria-describedby="errors.intervalKm ? 'maint-km-error' : undefined"
      />
      <p
        v-if="errors.intervalKm"
        id="maint-km-error"
        class="field-error"
        role="alert"
      >
        {{ errors.intervalKm }}
      </p>
    </div>

    <div class="form-field">
      <label for="maint-interval-days" class="form-label">
        Interval (Days) <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="maint-interval-days"
        v-model="intervalDays"
        type="number"
        min="1"
        class="form-input"
        placeholder="e.g. 90"
        aria-required="true"
        :aria-invalid="!!errors.intervalDays"
        :aria-describedby="errors.intervalDays ? 'maint-days-error' : undefined"
      />
      <p
        v-if="errors.intervalDays"
        id="maint-days-error"
        class="field-error"
        role="alert"
      >
        {{ errors.intervalDays }}
      </p>
    </div>

    <div class="form-field">
      <label for="maint-last-service" class="form-label">
        Last Service Date <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="maint-last-service"
        v-model="lastServiceDate"
        type="date"
        class="form-input"
        aria-required="true"
        :aria-invalid="!!errors.lastServiceDate"
        :aria-describedby="errors.lastServiceDate ? 'maint-date-error' : undefined"
      />
      <p
        v-if="errors.lastServiceDate"
        id="maint-date-error"
        class="field-error"
        role="alert"
      >
        {{ errors.lastServiceDate }}
      </p>
    </div>

    <div class="form-actions">
      <button
        type="submit"
        class="submit-btn"
        :disabled="!isValid"
      >
        Create Plan
      </button>
    </div>
  </form>
</template>

<style scoped>
.maintenance-form {
  max-width: 480px;
  padding: 24px;
  background-color: #ffffff;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
}

.form-title {
  margin: 0 0 20px 0;
  font-size: 1.25rem;
  font-weight: 700;
  color: #1e293b;
}

.form-field {
  margin-bottom: 16px;
}

.form-label {
  display: block;
  margin-bottom: 4px;
  font-size: 0.875rem;
  font-weight: 600;
  color: #334155;
}

.required-marker {
  color: #dc2626;
}

.form-input,
.form-select {
  width: 100%;
  padding: 8px 12px;
  font-size: 0.875rem;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  background-color: #ffffff;
  color: #1e293b;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
  box-sizing: border-box;
}

.form-input:focus,
.form-select:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

.form-input[aria-invalid='true'],
.form-select[aria-invalid='true'] {
  border-color: #dc2626;
}

.field-error {
  margin: 4px 0 0 0;
  font-size: 0.8125rem;
  color: #dc2626;
}

.form-actions {
  margin-top: 20px;
}

.submit-btn {
  width: 100%;
  padding: 10px 16px;
  font-size: 0.9375rem;
  font-weight: 600;
  color: #ffffff;
  background-color: #3b82f6;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  transition: background-color 0.15s ease, box-shadow 0.15s ease;
}

.submit-btn:hover:not(:disabled) {
  background-color: #2563eb;
  box-shadow: 0 2px 8px rgba(37, 99, 235, 0.3);
}

.submit-btn:focus-visible {
  outline: 2px solid #3b82f6;
  outline-offset: 2px;
}

.submit-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}
</style>
