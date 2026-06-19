<script setup lang="ts">
import { computed } from 'vue';
import { useAuthStore } from '@/stores/auth';

const props = defineProps<{
  allowedRoles: string[];
}>();

const authStore = useAuthStore();

const isAllowed = computed<boolean>(() => {
  if (!authStore.user) {
    return false;
  }
  return props.allowedRoles.includes(authStore.user.role);
});
</script>

<template>
  <template v-if="isAllowed">
    <slot />
  </template>
  <template v-else>
    <slot name="fallback" />
  </template>
</template>
