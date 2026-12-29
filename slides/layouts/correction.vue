<template>
  <div class="slidev-layout correction">
    <span class="repere">On en parle</span>
    <slot />
  </div>
</template>

<style scoped>
.correction {
  height: 100%;
  padding: 2.2rem 4rem;
  border-left: 1.4rem solid var(--nuit);
}

.repere {
  display: inline-block;
  margin-bottom: 1.2rem;
  padding: 0.45em 1em;
  border-radius: 0.5rem;
  background: var(--nuit);
  color: var(--ambre);
  font-weight: 700;
}
</style>
