<script setup lang="ts">
const empreinte = import.meta.env.BASE_URL + 'illustrations/empreinte.svg'
</script>

<template>
  <div class="slidev-layout statement">
    <img v-for="n in 4" :key="n" :class="`pas pas-${n}`" :src="empreinte" alt="" />
    <div class="texte"><slot /></div>
  </div>
</template>

<style scoped>
.statement {
  position: relative;
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
  height: 100%;
  padding: 0 6rem;
  background: var(--ambre);
  text-align: center;
}

.texte {
  position: relative;
}

.pas {
  position: absolute;
  height: 11rem;
  opacity: 0.1;
}

.pas-1 { left: 1rem; bottom: -2rem; transform: rotate(35deg); }
.pas-2 { left: 7rem; top: 1rem; transform: rotate(48deg); }
.pas-3 { right: 6rem; bottom: 0; transform: rotate(52deg); }
.pas-4 { right: 0; top: -1rem; transform: rotate(40deg); }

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
