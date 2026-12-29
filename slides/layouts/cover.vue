<script setup lang="ts">
const base = import.meta.env.BASE_URL
</script>

<template>
  <div class="slidev-layout cover">
    <img class="logo" :src="base + 'logo.webp'" alt="Jurassic Code" />
    <div class="texte"><slot /></div>
    <img class="jungle" :src="base + 'illustrations/jungle.svg'" alt="" />
  </div>
</template>

<style scoped>
.cover {
  position: relative;
  display: grid;
  grid-template-columns: 46% 1fr;
  align-items: center;
  gap: 3rem;
  height: 100%;
  padding: 0 4rem;
  background: var(--nuit);
  color: #fff;
}

.jungle {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 100%;
  height: 9rem;
}

.logo,
.texte {
  position: relative;
  z-index: 1;
}

.cover :deep(h1) {
  font-size: 2.6rem;
}

.cover :deep(p) {
  font-size: 1.3rem;
  color: var(--ambre);
}
</style>
