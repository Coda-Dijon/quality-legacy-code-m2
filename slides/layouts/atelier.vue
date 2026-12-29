<script setup lang="ts">
// Les étudiants travaillent. `lien` : un chemin dans le dépôt
import { depot } from '../depot'

withDefaults(defineProps<{ mode?: string, enonce?: string, lien?: string }>(), { mode: 'À toi de jouer' })
const empreinte = import.meta.env.BASE_URL + 'illustrations/empreinte.svg'
</script>

<template>
  <div class="slidev-layout atelier">
    <header>
      <span class="pancarte">{{ mode }}</span>
      <a v-if="lien" :href="`${depot}/blob/main/${lien}`" target="_blank">{{ enonce ?? lien }} ↗</a>
    </header>
    <slot />
    <img class="pas" :src="empreinte" alt="" />
    <img class="pas suivant" :src="empreinte" alt="" />
  </div>
</template>

<style scoped>
.pas {
  position: absolute;
  right: 6.5rem;
  bottom: 0.8rem;
  height: 5.5rem;
  opacity: 0.12;
  transform: rotate(38deg);
  pointer-events: none;
}

.pas.suivant {
  right: 1.6rem;
  bottom: 4.6rem;
  transform: rotate(48deg);
}

.atelier {
  position: relative;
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
