<script setup lang="ts">
import { ref, onMounted, onUnmounted, watch } from 'vue';
import maplibregl from 'maplibre-gl';
import { usePositionsStore } from '@/stores/positions';
import type { Position } from '@/types';

const emit = defineEmits<{
  (e: 'vehicle-click', vehicleId: string): void;
}>();

const positionsStore = usePositionsStore();

const mapContainer = ref<HTMLDivElement | null>(null);
let map: maplibregl.Map | null = null;
const markers = new Map<string, maplibregl.Marker>();

function createMarkerElement(vehicleId: string): HTMLDivElement {
  const el = document.createElement('div');
  el.style.width = '20px';
  el.style.height = '20px';
  el.style.borderRadius = '50%';
  el.style.backgroundColor = '#3b82f6';
  el.style.border = '3px solid #ffffff';
  el.style.boxShadow = '0 2px 6px rgba(0,0,0,0.3)';
  el.style.cursor = 'pointer';
  el.title = vehicleId;
  el.addEventListener('click', () => {
    emit('vehicle-click', vehicleId);
  });
  return el;
}

function updateMarkers(positions: Map<string, Position>): void {
  if (!map) {
    return;
  }

  positions.forEach((position, vehicleId) => {
    const existing = markers.get(vehicleId);
    if (existing) {
      existing.setLngLat([position.lng, position.lat]);
    } else {
      const el = createMarkerElement(vehicleId);
      const marker = new maplibregl.Marker({ element: el })
        .setLngLat([position.lng, position.lat])
        .addTo(map!);
      markers.set(vehicleId, marker);
    }
  });
}

onMounted(() => {
  if (!mapContainer.value) {
    return;
  }

  try {
    map = new maplibregl.Map({
      container: mapContainer.value,
      style: 'https://demotiles.maplibre.org/style.json',
      center: [0, 0],
      zoom: 2,
    });

    map.addControl(new maplibregl.NavigationControl(), 'top-right');

    updateMarkers(positionsStore.positions);
  } catch (err) {
    console.error('Failed to initialize map:', err);
  }
});

watch(
  () => positionsStore.positions,
  (newPositions) => {
    updateMarkers(newPositions);
  },
  { deep: true },
);

onUnmounted(() => {
  markers.forEach((marker) => marker.remove());
  markers.clear();
  if (map) {
    map.remove();
    map = null;
  }
});
</script>

<template>
  <div class="live-map-container">
    <div ref="mapContainer" class="map" />
  </div>
</template>

<style scoped>
.live-map-container {
  width: 100%;
  height: 100%;
  min-height: 400px;
  position: relative;
}

.map {
  width: 100%;
  height: 100%;
  position: absolute;
  top: 0;
  left: 0;
}
</style>
