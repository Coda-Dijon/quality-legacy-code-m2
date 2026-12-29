<script setup lang="ts">
// Les étudiants travaillent. `lien` : un chemin dans le dépôt
import { depot } from '../depot'

withDefaults(defineProps<{ mode?: string, enonce?: string, lien?: string }>(), { mode: 'À toi de jouer' })
</script>

<template>
  <div class="slidev-layout atelier">
    <header>
      <span class="pancarte">{{ mode }}</span>
      <a v-if="lien" :href="`${depot}/blob/main/${lien}`" target="_blank">{{ enonce ?? lien }} ↗</a>
    </header>
    <slot />
  </div>
</template>

<style scoped>
.atelier {
  height: 100%;
  padding: 2.2rem 4rem;
  border-left: 1.4rem solid var(--ambre);
  font-size: 1.15rem;
}

header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 1.6rem;
}

header a {
  font: 500 0.85rem 'Fira Code', monospace;
}
</style>
