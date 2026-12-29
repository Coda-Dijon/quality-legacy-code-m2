<script setup lang="ts">
// L'architecture du parc avec le modèle C4 de Simon Brown (https://c4model.com)
import { computed } from 'vue'

type Boite = { x: number, y: number, w: number, h: number, titre: string, type: string, texte: string[], genre: 'personne' | 'systeme' | 'brique' | 'danger' | 'memoire' }
type Lien = { de: [number, number], a: [number, number], texte: string[], x: number, y: number, danger?: boolean }
type Vue = { cadre?: { x: number, y: number, w: number, h: number, titre: string }, boites: Boite[], liens: Lien[] }

const props = defineProps<{ niveau: 'contexte' | 'conteneurs' | 'composants' }>()

const vues: Record<string, Vue> = {
  contexte: {
    boites: [
      { x: 60, y: 110, w: 230, h: 130, titre: 'Équipe du parc', type: 'Personne', texte: ['Suit les zones et', 'les dinosaures'], genre: 'personne' },
      { x: 560, y: 95, w: 280, h: 160, titre: 'Jurassic Code', type: 'Système logiciel', texte: ['Gère les zones, déplace les', 'dinosaures, vérifie si deux', 'espèces peuvent cohabiter'], genre: 'systeme' },
    ],
    liens: [{ de: [290, 175], a: [560, 175], texte: ['Consulte et', 'déplace'], x: 425, y: 145 }],
  },
  conteneurs: {
    cadre: { x: 235, y: 5, w: 655, h: 370, titre: 'Jurassic Code [Système logiciel]' },
    boites: [
      { x: 5, y: 85, w: 165, h: 110, titre: 'Équipe du parc', type: 'Personne', texte: [], genre: 'personne' },
      { x: 265, y: 70, w: 230, h: 140, titre: 'Front', type: 'React, TypeScript, Vite', texte: ['Les écrans du parc', 'port 3000'], genre: 'brique' },
      { x: 635, y: 70, w: 230, h: 140, titre: 'API', type: 'ASP.NET Core, .NET 10', texte: ['Les règles et les données,', 'en mémoire', 'port 5080'], genre: 'brique' },
      { x: 265, y: 245, w: 230, h: 100, titre: 'Console', type: 'VB.NET', texte: ['Remplit et affiche un parc'], genre: 'memoire' },
    ],
    liens: [
      { de: [170, 140], a: [265, 140], texte: ['Navigateur'], x: 217, y: 128 },
      { de: [495, 140], a: [635, 140], texte: ['JSON / HTTP'], x: 565, y: 128 },
    ],
  },
  composants: {
    cadre: { x: 5, y: 5, w: 885, h: 370, titre: 'API [Conteneur : ASP.NET Core]' },
    boites: [
      { x: 30, y: 130, w: 190, h: 120, titre: 'ParkController', type: 'Contrôleur', texte: ['Reçoit les appels', 'du front'], genre: 'brique' },
      { x: 320, y: 120, w: 220, h: 140, titre: 'ParkService', type: 'Class1.cs, Init.cs', texte: ['Toutes les règles,', 'et les données de départ'], genre: 'brique' },
      { x: 645, y: 45, w: 220, h: 120, titre: 'DataAccessLayer', type: 'Classe statique', texte: ['Un seul parc pour', 'tout le monde'], genre: 'danger' },
      { x: 645, y: 240, w: 220, h: 115, titre: 'Database', type: 'Dictionnaires en mémoire', texte: ['Tout disparaît', 'au redémarrage'], genre: 'memoire' },
    ],
    liens: [
      { de: [220, 190], a: [320, 190], texte: ['IParkService'], x: 270, y: 178 },
      { de: [540, 165], a: [645, 110], texte: ['Lit et écrit'], x: 580, y: 118 },
      { de: [755, 165], a: [755, 240], texte: ['_db'], x: 778, y: 208 },
      { de: [540, 215], a: [645, 290], texte: ['La contourne'], x: 575, y: 285, danger: true },
    ],
  },
}
const vue = computed(() => vues[props.niveau])
</script>

<template>
  <svg viewBox="0 0 900 385" role="img" :aria-label="`Diagramme C4 : ${niveau}`">
    <defs>
      <marker id="c4-fleche" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0L10 5L0 10Z" fill="#15110d" /></marker>
      <marker id="c4-danger" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0L10 5L0 10Z" fill="#c4160f" /></marker>
    </defs>
    <g v-if="vue.cadre">
      <rect :x="vue.cadre.x" :y="vue.cadre.y" :width="vue.cadre.w" :height="vue.cadre.h" rx="10" fill="none" stroke="#8a8073" stroke-width="2" stroke-dasharray="8 6" />
      <text :x="vue.cadre.x + 16" :y="vue.cadre.y + 26" class="cadre">{{ vue.cadre.titre }}</text>
    </g>
    <g v-for="l in vue.liens" :key="l.texte[0]">
      <line :x1="l.de[0]" :y1="l.de[1]" :x2="l.a[0]" :y2="l.a[1]" :stroke="l.danger ? '#c4160f' : '#15110d'" stroke-width="2.5" :stroke-dasharray="l.danger ? '7 5' : undefined" :marker-end="l.danger ? 'url(#c4-danger)' : 'url(#c4-fleche)'" />
      <text v-for="(t, i) in l.texte" :key="t" :x="l.x" :y="l.y + i * 17" text-anchor="middle" class="lien">{{ t }}</text>
    </g>
    <g v-for="b in vue.boites" :key="b.titre" :class="b.genre">
      <circle v-if="b.genre === 'personne'" :cx="b.x + b.w / 2" :cy="b.y - 18" r="26" class="forme" />
      <rect :x="b.x" :y="b.y" :width="b.w" :height="b.h" :rx="b.genre === 'personne' ? 26 : 8" class="forme" />
      <text :x="b.x + b.w / 2" :y="b.y + 34" text-anchor="middle" class="titre">{{ b.titre }}</text>
      <text :x="b.x + b.w / 2" :y="b.y + 54" text-anchor="middle" class="type">[{{ b.type }}]</text>
      <text v-for="(t, i) in b.texte" :key="t" :x="b.x + b.w / 2" :y="b.y + 79 + i * 19" text-anchor="middle">{{ t }}</text>
    </g>
  </svg>
</template>

<style scoped>
text { font: 600 15px Quicksand, sans-serif; fill: #15110d; }
.titre { font-size: 20px; font-weight: 700; }
.type { font-size: 13px; }
.cadre { font-weight: 700; }
.lien { font-size: 14px; }
.forme { stroke: #15110d; stroke-width: 2.5; }
.personne .forme { fill: #15110d; }
.personne text { fill: #fff; }
.systeme .forme, .brique .forme { fill: #fdb802; }
.memoire .forme { fill: #fff; }
.danger .forme { fill: #c4160f; }
.danger text { fill: #fff; }
</style>
