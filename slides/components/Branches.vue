<script setup lang="ts">
// Trois branches imbriquées, et les deux sens de parcours. clic : 1 montre les tests, 2 montre le refactoring
withDefaults(defineProps<{ clic?: number }>(), { clic: 99 })
</script>

<template>
  <svg viewBox="0 0 900 250" role="img" aria-label="Trois branches : on teste de la plus courte à la plus profonde, on refactore dans l'autre sens">
    <defs>
      <marker id="sens-test" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="5" markerHeight="5" orient="auto"><path d="M0 0L10 5L0 10Z" fill="#2f7d3b" /></marker>
      <marker id="sens-refacto" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="5" markerHeight="5" orient="auto"><path d="M0 0L10 5L0 10Z" fill="var(--brique)" /></marker>
    </defs>
    <g v-for="(b, i) in ['la plus courte', 'intermédiaire', 'la plus profonde']" :key="b">
      <rect :x="190 + i * 60" :y="20 + i * 75" :width="440 - i * 60" height="60" rx="8" :class="`n${i}`" />
      <text :x="212 + i * 60" :y="57 + i * 75" class="code">{{ ['if (…) return;', 'if (…) { … }', 'for / if (…)'][i] }}</text>
      <text x="612" :y="57 + i * 75" class="nom" :class="{ clair: i === 2 }">{{ b }}</text>
    </g>
    <g :class="{ cache: clic < 1 }">
      <path class="fleche" d="M140 25V222" stroke="#2f7d3b" marker-end="url(#sens-test)" />
      <text x="120" y="118" class="sens" fill="#2f7d3b">Tester</text>
      <text x="120" y="142" class="aide">de haut en bas</text>
    </g>
    <g :class="{ cache: clic < 2 }">
      <path class="fleche" d="M680 228V31" stroke="var(--brique)" marker-end="url(#sens-refacto)" />
      <text x="700" y="118" class="sens droite" fill="var(--brique)">Refactorer</text>
      <text x="700" y="142" class="aide droite">de bas en haut</text>
    </g>
  </svg>
</template>

<style scoped>
svg { font-family: Quicksand, sans-serif; }
rect { stroke: var(--nuit); stroke-width: 3; fill: #fff; }
.n1 { fill: #fee6ad; }
.n2 { fill: var(--nuit); }
.fleche { stroke-width: 7; fill: none; }
.code { font: 500 17px 'Fira Code', monospace; fill: var(--nuit); }
rect.n2 ~ .code, .clair { fill: #fff !important; }
.nom { font-size: 16px; font-weight: 700; text-anchor: end; fill: var(--nuit); }
.sens { font-size: 25px; font-weight: 700; text-anchor: end; }
.aide { font-size: 16px; font-weight: 500; text-anchor: end; fill: var(--nuit); }
.droite { text-anchor: start; }
.cache { opacity: 0; }
</style>
