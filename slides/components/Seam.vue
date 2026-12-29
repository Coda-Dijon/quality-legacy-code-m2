<script setup lang="ts">
// Le même code, deux comportements : le seam est l'endroit où l'on choisit
</script>

<template>
  <svg viewBox="0 0 860 260" role="img" aria-label="En production le seam mène à UserSession, dans un test il mène à une valeur choisie">
    <defs><marker id="seam-fleche" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto"><path d="M0 0L10 5L0 10Z" fill="#15110d" /></marker></defs>
    <rect x="5" y="75" width="250" height="110" rx="10" fill="#15110d" />
    <text x="130" y="122" text-anchor="middle" class="blanc gros">GetTripsByUser</text>
    <text x="130" y="150" text-anchor="middle" class="blanc">ne change pas</text>
    <line x1="255" y1="130" x2="345" y2="130" class="trait" />
    <circle cx="400" cy="130" r="54" fill="#fdb802" stroke="#15110d" stroke-width="4" stroke-dasharray="10 7" />
    <text x="400" y="137" text-anchor="middle" class="gros">seam</text>
    <path d="M446 100L575 55M446 160L575 205" class="trait" />
    <text x="500" y="58" text-anchor="middle">production</text>
    <text x="500" y="215" text-anchor="middle">test</text>
    <rect x="580" y="15" width="275" height="80" rx="10" fill="#c4160f" />
    <text x="717" y="50" text-anchor="middle" class="blanc gros">UserSession</text>
    <text x="717" y="74" text-anchor="middle" class="blanc">explose hors de l'application</text>
    <rect x="580" y="165" width="275" height="80" rx="10" fill="#fff" stroke="#15110d" stroke-width="3" />
    <text x="717" y="200" text-anchor="middle" class="gros">la personne de ton choix</text>
    <text x="717" y="224" text-anchor="middle">rapide, prévisible</text>
  </svg>
</template>

<style scoped>
text { font: 600 15px Quicksand, sans-serif; fill: #15110d; }
.gros { font-size: 19px; font-weight: 700; }
.blanc { fill: #fff; }
.trait { stroke: #15110d; stroke-width: 3; fill: none; marker-end: url(#seam-fleche); }
</style>
