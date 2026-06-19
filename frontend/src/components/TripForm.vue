<script setup lang="ts">
import { ref, computed } from 'vue';
import type { Vehicle, Driver, TripCreateRequest } from '@/types';

const props = defineProps<{
  vehicles: Vehicle[];
  drivers: Driver[];
}>();

const emit = defineEmits<{
  (e: 'submit', data: TripCreateRequest): void;
}>();

const origin = ref<string>('');
const destination = ref<string>('');
const vehicleId = ref<string>('');
const driverId = ref<string>('');

const errors = ref<Record<string, string>>({});

function validate(): boolean {
  const newErrors: Record<string, string> = {};

  if (!origin.value.trim()) {
    newErrors.origin = 'Origin is required';
  }
  if (!destination.value.trim()) {
    newErrors.destination = 'Destination is required';
  }
  if (!vehicleId.value) {
    newErrors.vehicleId = 'Vehicle is required';
  }
  if (!driverId.value) {
    newErrors.driverId = 'Driver is required';
  }

  errors.value = newErrors;
  return Object.keys(newErrors).length === 0;
}

const isValid = computed<boolean>(() => {
  return (
    origin.value.trim() !== '' &&
    destination.value.trim() !== '' &&
    vehicleId.value !== '' &&
    driverId.value !== ''
  );
});

function handleSubmit(): void {
  if (!validate()) {
    return;
  }

  emit('submit', {
    origin: origin.value.trim(),
    destination: destination.value.trim(),
    vehicleId: vehicleId.value,
    driverId: driverId.value,
  });

  origin.value = '';
  destination.value = '';
  vehicleId.value = '';
  driverId.value = '';
  errors.value = {};
}
</script>

<template>
  <form class="trip-form" novalidate @submit.prevent="handleSubmit">
    <h2 class="form-title">Create Trip</h2>

    <div class="form-field">
      <label for="trip-origin" class="form-label">
        Origin <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="trip-origin"
        v-model="origin"
        type="text"
        class="form-input"
        placeholder="Enter origin location"
        aria-required="true"
        :aria-invalid="!!errors.origin"
        :aria-describedby="errors.origin ? 'trip-origin-error' : undefined"
      />
      <p
        v-if="errors.origin"
        id="trip-origin-error"
        class="field-error"
        role="alert"
      >
        {{ errors.origin }}
      </p>
    </div>

    <div class="form-field">
      <label for="trip-destination" class="form-label">
        Destination <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="trip-destination"
        v-model="destination"
        type="text"
        class="form-input"
        placeholder="Enter destination location"
        aria-required="true"
        :aria-invalid="!!errors.destination"
        :aria-describedby="errors.destination ? 'trip-destination-error' : undefined"
      />
      <p
        v-if="errors.destination"
        id="trip-destination-error"
        class="field-error"
        role="alert"
      >
        {{ errors.destination }}
      </p>
    </div>

    <div class="form-field">
      <label for="trip-vehicle" class="form-label">
        Vehicle <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <select
        id="trip-vehicle"
        v-model="vehicleId"
        class="form-select"
        aria-required="true"
        :aria-invalid="!!errors.vehicleId"
        :aria-describedby="errors.vehicleId ? 'trip-vehicle-error' : undefined"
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
        id="trip-vehicle-error"
        class="field-error"
        role="alert"
      >
        {{ errors.vehicleId }}
      </p>
    </div>

    <div class="form-field">
      <label for="trip-driver" class="form-label">
        Driver <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <select
        id="trip-driver"
        v-model="driverId"
        class="form-select"
        aria-required="true"
        :aria-invalid="!!errors.driverId"
        :aria-describedby="errors.driverId ? 'trip-driver-error' : undefined"
      >
        <option value="" disabled>Select a driver</option>
        <option
          v-for="driver in props.drivers"
          :key="driver.id"
          :value="driver.id"
        >
          {{ driver.name }} ({{ driver.license }})
        </option>
      </select>
      <p
        v-if="errors.driverId"
        id="trip-driver-error"
        class="field-error"
        role="alert"
      >
        {{ errors.driverId }}
      </p>
    </div>

    <div class="form-actions">
      <button
        type="submit"
        class="submit-btn"
        :disabled="!isValid"
      >
        Create Trip
      </button>
    </div>
  </form>
</template>

<style scoped>
.trip-form {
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
