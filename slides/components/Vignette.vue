<script setup lang="ts">
// Une petite illustration dans le coin en bas à droite, pour les diapos de texte
const props = defineProps<{ image: string }>()
const src = import.meta.env.BASE_URL + props.image
</script>

<template>
  <img class="vignette" :src="src" alt="" />
</template>

<style scoped>
.vignette {
  position: absolute;
  right: 2.5rem;
  bottom: 2rem;
  width: 12.5rem;
  border: 6px solid var(--ambre);
  border-radius: 1rem;
  transform: rotate(3deg);
}
</style>
