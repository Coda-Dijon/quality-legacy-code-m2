<script setup lang="ts">
// Deux codes à comparer. `colonnes: false` les empile, pour les lignes longues
withDefaults(defineProps<{ colonnes?: boolean }>(), { colonnes: true })
</script>

<template>
  <div class="slidev-layout avant-apres">
    <slot />
    <div class="codes" :class="{ colonnes }">
      <section class="avant"><span>Avant</span><slot name="avant" /></section>
      <section v-click class="apres"><span>Après</span><slot name="apres" /></section>
    </div>
    <div v-click class="note"><slot name="note" /></div>
  </div>
</template>

<style scoped>
.avant-apres {
  height: 100%;
  padding: 1.8rem 2.6rem 1rem;
  border-left: 1.4rem solid var(--nuit);
  --slidev-code-font-size: 13px;
  --slidev-code-line-height: 18.5px;
}

.avant-apres :deep(h1) {
  font-size: 1.9rem;
  margin-bottom: 0.9rem;
}

.codes {
  display: grid;
  gap: 0.9rem;
}

.codes.colonnes {
  grid-template-columns: 1fr 1fr;
  align-items: start;
}

section {
  min-width: 0;
  border-top: 5px solid var(--brique);
}

section > span {
  display: inline-block;
  padding: 0.1rem 0.8rem 0.2rem;
  background: var(--brique);
  color: #fff;
  font-weight: 700;
}

.apres {
  border-color: #2f7d3b;
}

.apres > span {
  background: #2f7d3b;
}

section :deep(.slidev-code-wrapper) {
  margin: 0 !important;
}

.note {
  margin-top: 0.9rem;
}

.note :deep(p) {
  margin: 0;
}
</style>
