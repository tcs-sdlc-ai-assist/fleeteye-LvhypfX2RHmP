<script setup lang="ts">
import { computed } from 'vue';
import { useRoute, RouterView } from 'vue-router';
import AppShell from '@/components/AppShell.vue';

const route = useRoute();

const isLoginPage = computed<boolean>(() => route.name === 'Login');
</script>

<template>
  <div id="app-root">
    <RouterView v-if="isLoginPage" />
    <AppShell v-else>
      <RouterView />
    </AppShell>
  </div>
</template>

<style scoped>
#app-root {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}
</style>
