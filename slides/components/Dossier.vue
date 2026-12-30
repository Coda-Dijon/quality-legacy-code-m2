<script setup lang="ts">
// Un bouton vers un dossier du dépôt, en haut à droite de la slide, comme ceux des ateliers
import { depot } from '../depot'
defineProps<{ chemin: string }>()
</script>

<template>
  <a :href="`${depot}/tree/main/${chemin}`" target="_blank"><slot>{{ chemin }}</slot> ↗</a>
</template>

<style scoped>
a { position: absolute; top: 2.75rem; right: 3.5rem; padding: 0.35em 0.8em; border: 2px solid var(--nuit) !important; border-radius: 0.4rem; font: 500 0.85rem 'Fira Code', monospace; color: var(--nuit) !important; }
</style>
