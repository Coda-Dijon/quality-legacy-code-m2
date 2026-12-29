<script setup lang="ts">
// Où se place le code neuf (rouge) par rapport à l'ancien (noir)
defineProps<{ technique: 'sprout' | 'wrap' }>()
</script>

<template>
  <svg v-if="technique === 'sprout'" viewBox="0 0 360 120" role="img" aria-label="L'ancien code appelle le nouveau, placé à côté">
    <rect x="5" y="15" width="150" height="90" rx="8" fill="#15110d" />
    <text x="80" y="66" text-anchor="middle">ancien</text>
    <path d="M155 60H222M212 50L224 60L212 70" stroke="#15110d" stroke-width="4" fill="none" />
    <rect x="228" y="30" width="126" height="60" rx="8" fill="#c4160f" />
    <text x="291" y="66" text-anchor="middle">nouveau</text>
  </svg>
  <svg v-else viewBox="0 0 360 120" role="img" aria-label="Le nouveau code entoure l'ancien">
    <rect x="45" y="5" width="270" height="110" rx="8" fill="#c4160f" />
    <text x="180" y="28" text-anchor="middle">nouveau</text>
    <rect x="105" y="42" width="150" height="58" rx="8" fill="#15110d" />
    <text x="180" y="77" text-anchor="middle">ancien</text>
  </svg>
</template>

<style scoped>
text { font: 700 17px Quicksand, sans-serif; fill: #fff; }
</style>
