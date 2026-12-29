<script setup lang="ts">
// Un graphe Mikado. "enclos" explique la méthode, et avance avec "clic". "parc" montre le résultat de l'atelier.
type Noeud = { x: number, y: number, w: number, titre: string, detail: string, vu: number, echec?: number, fait: number, pas?: number }
const props = withDefaults(defineProps<{ exemple?: 'enclos' | 'parc', clic?: number }>(), { exemple: 'enclos', clic: 99 })

const graphes: Record<string, { h: number, noeuds: Noeud[], liens: { d: string, vu: number }[] }> = {
  enclos: {
    h: 350,
    noeuds: [
      { x: 170, y: 10, w: 300, titre: 'Changer la serrure', detail: 'le but', vu: 0, echec: 1, fait: 6 },
      { x: 170, y: 135, w: 300, titre: 'Déplacer le raptor', detail: 'il est dans l\'enclos', vu: 2, echec: 3, fait: 5 },
      { x: 10, y: 260, w: 290, titre: 'Ouvrir l\'enclos voisin', detail: 'rien ne bloque', vu: 3, fait: 4 },
      { x: 340, y: 260, w: 290, titre: 'Réparer le grillage', detail: 'rien ne bloque', vu: 3, fait: 4 },
    ],
    liens: [{ d: 'M320 85V130', vu: 2 }, { d: 'M260 210L175 255', vu: 3 }, { d: 'M380 210L465 255', vu: 3 }],
  },
  parc: {
    h: 385,
    noeuds: [
      { x: 230, y: 8, w: 420, titre: 'Deux classes de tests en parallèle', detail: 'le but', vu: 0, fait: 99 },
      { x: 230, y: 108, w: 420, titre: 'Chaque test crée sa base', detail: 'Tests.cs', vu: 0, fait: 0, pas: 4 },
      { x: 230, y: 208, w: 420, titre: 'Un second constructeur reçoit la base', detail: 'l\'ancien reste, pour l\'API et la console', vu: 0, fait: 0, pas: 3 },
      { x: 20, y: 308, w: 360, titre: 'Un seul accès à la base', detail: 'une propriété Db dans ParkService', vu: 0, fait: 0, pas: 1 },
      { x: 500, y: 308, w: 360, titre: 'DataAccessLayer reçoit la base', detail: 'en paramètre', vu: 0, fait: 0, pas: 2 },
    ],
    liens: [{ d: 'M440 81V104', vu: 0 }, { d: 'M440 181V204', vu: 0 }, { d: 'M360 281L270 304', vu: 0 }, { d: 'M520 281L620 304', vu: 0 }, { d: 'M500 344H386', vu: 0 }],
  },
}
const g = graphes[props.exemple]
const etat = (n: Noeud) => props.clic >= n.fait ? 'fait' : n.echec && props.clic >= n.echec ? 'echec' : n.y < 20 ? 'but' : ''
</script>

<template>
  <svg :viewBox="`0 0 ${exemple === 'parc' ? 885 : 650} ${g.h}`" role="img" aria-label="Graphe Mikado : le but en haut, les prérequis en dessous">
    <defs>
      <marker id="mikado" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0L10 5L0 10Z" /></marker>
    </defs>
    <path v-for="l in g.liens" :key="l.d" :d="l.d" class="lien" :class="{ cache: clic < l.vu }" marker-end="url(#mikado)" />
    <g v-for="n in g.noeuds" :key="n.titre" :class="[etat(n), { cache: clic < n.vu }]">
      <rect :x="n.x" :y="n.y" :width="n.w" height="72" rx="10" />
      <text :x="n.x + n.w / 2" :y="n.y + 32" class="titre">{{ n.titre }}</text>
      <text :x="n.x + n.w / 2" :y="n.y + 55" class="detail">{{ n.detail }}</text>
      <template v-if="n.pas || etat(n) === 'fait' || etat(n) === 'echec'">
        <circle :cx="n.x + n.w" :cy="n.y + 6" r="16" />
        <text :x="n.x + n.w" :y="n.y + 12" class="marque">{{ n.pas ?? (etat(n) === 'fait' ? '✓' : '✗') }}</text>
      </template>
    </g>
  </svg>
</template>

<style scoped>
svg { overflow: visible; font-family: Quicksand, sans-serif; }
rect { fill: #fff; stroke: var(--nuit); stroke-width: 3; transition: all 0.3s; }
text { text-anchor: middle; fill: var(--nuit); }
.titre { font-size: 18px; font-weight: 700; }
.detail { font-size: 15px; font-weight: 500; }
.marque { font-size: 17px; font-weight: 700; fill: #fff; }
.lien { fill: none; stroke: var(--nuit); stroke-width: 2.5; }
.but rect { fill: var(--ambre); }
.echec rect { stroke: var(--brique); stroke-dasharray: 9 6; }
.echec circle { fill: var(--brique); }
.fait rect { stroke: #2f7d3b; }
.fait circle { fill: #2f7d3b; }
.cache { opacity: 0; }
</style>
