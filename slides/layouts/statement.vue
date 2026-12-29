<template>
  <div class="slidev-layout statement">
    <div><slot /></div>
  </div>
</template>

<style scoped>
.statement {
  display: flex;
  align-items: center;
  justify-content: center;
  height: 100%;
  padding: 0 6rem;
  background: var(--ambre);
  text-align: center;
}

.statement :deep(h1) {
  font-size: 2.8rem;
}

.statement :deep(p) {
  font-size: 1.35rem;
}

.statement :deep(strong) {
  color: inherit;
}
</style>
