<script setup lang="ts">
// Les étudiants travaillent. `lien` : un chemin dans le dépôt
// `solution` : « branche:chemin » sur GitHub, ou une page publiée avec les slides, comme carnet/zone.html
import { depot } from '../depot'

const props = withDefaults(defineProps<{ mode?: string, enonce?: string, lien?: string, solution?: string }>(), { mode: 'À toi de jouer' })
// Les étapes du carnet mènent toutes à leur fiche
const etape = props.lien?.startsWith('remediation/')
const [version, fichier] = props.solution?.split(':') ?? []
const urlSolution = fichier ? `${depot}/blob/${version}/${fichier}` : import.meta.env.BASE_URL + version
const empreinte = import.meta.env.BASE_URL + 'illustrations/empreinte.svg'
</script>

<template>
  <div class="slidev-layout atelier">
    <header>
      <span class="pancarte">{{ mode }}</span>
      <nav>
        <a v-if="lien" :href="`${depot}/blob/main/${lien}`" :class="{ bouton: etape }" target="_blank">{{ etape ? 'Remédiation' : enonce ?? lien }} ↗</a>
        <a v-if="solution" :href="urlSolution" :title="fichier ?? version" target="_blank" class="bouton">Solution ↗</a>
      </nav>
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

header nav {
  display: flex;
  align-items: center;
  gap: 1.2rem;
}

header a {
  font: 500 0.85rem 'Fira Code', monospace;
}
header a.bouton {
  padding: 0.35em 0.8em;
  border: 2px solid var(--nuit) !important;
  border-radius: 0.4rem;
  color: var(--nuit);
}
</style>
