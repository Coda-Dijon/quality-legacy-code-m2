<template>
  <div class="slidev-layout cover">
    <img src="/logo.webp" alt="Jurassic Code" />
    <div><slot /></div>
  </div>
</template>

<style scoped>
.cover {
  display: grid;
  grid-template-columns: 46% 1fr;
  align-items: center;
  gap: 3rem;
  height: 100%;
  padding: 0 4rem;
  background: var(--nuit);
  color: #fff;
}

.cover :deep(h1) {
  font-size: 2.6rem;
}

.cover :deep(p) {
  font-size: 1.3rem;
  color: var(--ambre);
}
</style>
