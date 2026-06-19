<script setup lang="ts">
import { ref, computed } from 'vue';
import type { GeofenceCreateRequest } from '@/types';

const emit = defineEmits<{
  (e: 'submit', data: GeofenceCreateRequest): void;
}>();

const name = ref<string>('');
const polygon = ref<string>('');
const errors = ref<Record<string, string>>({});

function validateGeoJson(value: string): boolean {
  if (!value.trim()) {
    return false;
  }
  try {
    const parsed = JSON.parse(value);
    if (
      parsed &&
      parsed.type === 'Polygon' &&
      Array.isArray(parsed.coordinates)
    ) {
      return true;
    }
    return false;
  } catch {
    return false;
  }
}

function validate(): boolean {
  const newErrors: Record<string, string> = {};

  if (!name.value.trim()) {
    newErrors.name = 'Name is required';
  }
  if (!polygon.value.trim()) {
    newErrors.polygon = 'Polygon GeoJSON is required';
  } else if (!validateGeoJson(polygon.value)) {
    newErrors.polygon = 'Invalid GeoJSON Polygon format';
  }

  errors.value = newErrors;
  return Object.keys(newErrors).length === 0;
}

const isValid = computed<boolean>(() => {
  return name.value.trim() !== '' && polygon.value.trim() !== '';
});

function handleSubmit(): void {
  if (!validate()) {
    return;
  }

  emit('submit', {
    name: name.value.trim(),
    polygon: polygon.value.trim(),
  });

  name.value = '';
  polygon.value = '';
  errors.value = {};
}
</script>

<template>
  <form class="geofence-form" novalidate @submit.prevent="handleSubmit">
    <h2 class="form-title">Create Geofence</h2>

    <div class="form-field">
      <label for="geofence-name" class="form-label">
        Name <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <input
        id="geofence-name"
        v-model="name"
        type="text"
        class="form-input"
        placeholder="Enter geofence name"
        aria-required="true"
        :aria-invalid="!!errors.name"
        :aria-describedby="errors.name ? 'geofence-name-error' : undefined"
      />
      <p
        v-if="errors.name"
        id="geofence-name-error"
        class="field-error"
        role="alert"
      >
        {{ errors.name }}
      </p>
    </div>

    <div class="form-field">
      <label for="geofence-polygon" class="form-label">
        Polygon (GeoJSON) <span class="required-marker" aria-hidden="true">*</span>
      </label>
      <textarea
        id="geofence-polygon"
        v-model="polygon"
        class="form-textarea"
        rows="8"
        aria-required="true"
        :aria-invalid="!!errors.polygon"
        :aria-describedby="errors.polygon ? 'geofence-polygon-error' : 'geofence-polygon-hint'"
        placeholder='{"type":"Polygon","coordinates":[[[lng,lat],[lng,lat],[lng,lat],[lng,lat]]]}'
      />
      <p
        v-if="errors.polygon"
        id="geofence-polygon-error"
        class="field-error"
        role="alert"
      >
        {{ errors.polygon }}
      </p>
      <p
        v-else
        id="geofence-polygon-hint"
        class="field-hint"
      >
        Enter a valid GeoJSON Polygon object. The coordinates array should contain
        an array of [longitude, latitude] pairs forming a closed ring.
      </p>
    </div>

    <div class="form-actions">
      <button
        type="submit"
        class="submit-btn"
        :disabled="!isValid"
      >
        Create Geofence
      </button>
    </div>
  </form>
</template>

<style scoped>
.geofence-form {
  max-width: 520px;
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
  font-family: 'Courier New', Courier, monospace;
  resize: vertical;
}

.form-input:focus,
.form-textarea:focus {
  outline: none;
  border-color: #3b82f6;
  box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
}

.form-input[aria-invalid='true'],
.form-textarea[aria-invalid='true'] {
  border-color: #dc2626;
}

.field-error {
  margin: 4px 0 0 0;
  font-size: 0.8125rem;
  color: #dc2626;
}

.field-hint {
  margin: 4px 0 0 0;
  font-size: 0.8125rem;
  color: #64748b;
  line-height: 1.4;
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
