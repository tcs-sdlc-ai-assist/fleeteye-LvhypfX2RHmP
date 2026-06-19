<script setup lang="ts">
import { ref, computed } from 'vue';
import type { Vehicle, ServiceRecordCreateRequest } from '@/types';

const props = defineProps<{
  vehicles: Vehicle[];
}>();

const emit = defineEmits<{
  (e: 'submit', data: ServiceRecordCreateRequest): void;
}>();

const vehicleId = ref<string>('');
const serviceDate = ref<string>('');
const description = ref<string>('');
const odometer = ref<string>('');
const errors = ref<Record<string, string>>({});

function validate(): boolean {
  const newErrors: Record<string, string> = {};

  if (!vehicleId.value) {
    newErrors.vehicleId = 'Vehicle is required';
  }
  if (!serviceDate.value) {
    newErrors.serviceDate = 'Service date is required';
  }
  if (!description.value.trim()) {
    newErrors.description = 'Description is required';
  }
  if (!odometer.value || Number(odometer.value) < 0) {
    newErrors.odometer = 'Odometer must be a non-negative number';
  }

  errors.value = newErrors;
  return Object.keys(newErrors).length === 0;
}

const isValid = computed<boolean>(() => {
  return (
    vehicleId.value !== '' &&
    serviceDate.value !== '' &&
    description.value.trim() !== '' &&
    odometer.value !== '' &&
    Number(odometer.value) >= 0
  );
});

function handleSubmit(): void {
  if (!validate()) {
    return;
  }

  emit('submit', {
    vehicleId: vehicleId.value,
    serviceDate: serviceDate.value,
    description: description.value.trim(),
    odometerAtService: Number(odometer.value),
  });

  vehicleId.value = '';
  serviceDate.value = '';
  description.value = '';
  odometer.value = '';
  errors.value = {};
}
</script>

<template>
  <form class="service-record-form" novalidate @submit.prevent="handleSubmit">
    <h2 class="form-title">Log Service Record</h2>

    <div class="form-field">
      <label for="sr-vehicle" class="form-label">
        Vehicle <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <select
        id="sr-vehicle"
        v-model="vehicleId"
        class="form-select"
        aria-required="true"
        :aria-invalid="!!errors.vehicleId"
        :aria-describedby="errors.vehicleId ? 'sr-vehicle-error' : undefined"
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
        id="sr-vehicle-error"
        class="field-error"
        role="alert"
      >
        {{ errors.vehicleId }}
      </p>
    </div>

    <div class="form-field">
      <label for="sr-date" class="form-label">
        Service Date <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="sr-date"
        v-model="serviceDate"
        type="date"
        class="form-input"
        aria-required="true"
        :aria-invalid="!!errors.serviceDate"
        :aria-describedby="errors.serviceDate ? 'sr-date-error' : undefined"
      />
      <p
        v-if="errors.serviceDate"
        id="sr-date-error"
        class="field-error"
        role="alert"
      >
        {{ errors.serviceDate }}
      </p>
    </div>

    <div class="form-field">
      <label for="sr-description" class="form-label">
        Description <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <textarea
        id="sr-description"
        v-model="description"
        class="form-textarea"
        rows="4"
        placeholder="Describe the service performed"
        aria-required="true"
        :aria-invalid="!!errors.description"
        :aria-describedby="errors.description ? 'sr-desc-error' : undefined"
      />
      <p
        v-if="errors.description"
        id="sr-desc-error"
        class="field-error"
        role="alert"
      >
        {{ errors.description }}
      </p>
    </div>

    <div class="form-field">
      <label for="sr-odometer" class="form-label">
        Odometer (km) <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="sr-odometer"
        v-model="odometer"
        type="number"
        min="0"
        class="form-input"
        placeholder="e.g. 45000"
        aria-required="true"
        :aria-invalid="!!errors.odometer"
        :aria-describedby="errors.odometer ? 'sr-odo-error' : undefined"
      />
      <p
        v-if="errors.odometer"
        id="sr-odo-error"
        class="field-error"
        role="alert"
      >
        {{ errors.odometer }}
      </p>
    </div>

    <div class="form-actions">
      <button
        type="submit"
        class="submit-btn"
        :disabled="!isValid"
      >
        Log Service Record
      </button>
    </div>
  </form>
</template>

<style scoped>
.service-record-form {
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
.form-select,
.form-textarea {
  width: 100%;
  padding: 8px 12px;
  font-size: 0.875rem;
  font-family: inherit;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  background-color: #ffffff;
  color: #1e293b;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
  box-sizing: border-box;
}

.form-textarea {
  resize: vertical;
}

.form-input:focus,
.form-select:focus,
.form-textarea:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

.form-input[aria-invalid='true'],
.form-select[aria-invalid='true'],
.form-textarea[aria-invalid='true'] {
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
