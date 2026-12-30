<script setup lang="ts">
// etapes : "Build, Tests". actif : nombre d'étapes déjà construites
const props = defineProps<{ etapes: string, actif?: number }>()
const liste = props.etapes.split(',').map(e => e.trim())
</script>

<template>
  <ol>
    <li v-for="(e, i) in liste" :key="e" :class="{ actif: i < (actif ?? liste.length) }">{{ e }}</li>
  </ol>
</template>

<style scoped>
ol { display: flex; gap: 1.6rem; margin: 1.5rem 0; padding: 0; list-style: none; }
li { position: relative; flex: 1; margin: 0; padding: 0.9rem 0.4rem; border: 3px dashed #8a8073; border-radius: 0.6rem; font-weight: 700; line-height: 1.3 !important; text-align: center; color: #5d554a; transition: background 0.3s, border-color 0.3s; }
li.actif { border: 3px solid var(--nuit); background: var(--ambre); color: var(--nuit); }
li:not(:last-child)::after { content: '→'; position: absolute; right: -1.45rem; top: 50%; transform: translateY(-50%); color: var(--nuit); }
</style>
