<script setup lang="ts">
// Une illustration dans son cadre, comme les cartes de l'atelier Jurassic Code
const props = defineProps<{ image: string }>()
const src = import.meta.env.BASE_URL + props.image.replace(/^\//, '')
</script>

<template>
  <div class="carte"><img :src="src" alt="" /></div>
</template>

<style scoped>
.carte {
  overflow: hidden;
  background: #fff;
  border: 8px solid var(--ambre);
  border-radius: 1.2rem;
  aspect-ratio: 1;
}

.carte img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
</style>
