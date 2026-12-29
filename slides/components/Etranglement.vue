<script setup lang="ts">
// Les quatre temps d'un Strangler. L'ancien code rétrécit, puis disparaît.
const temps = [
  { titre: 'Façade', ancien: 100, nouveau: 0 },
  { titre: 'Double run', ancien: 100, nouveau: 35 },
  { titre: 'Bascule', ancien: 60, nouveau: 60 },
  { titre: 'Suppression', ancien: 0, nouveau: 100 },
]
</script>

<template>
  <svg viewBox="0 0 860 250" role="img" aria-label="Façade, double run, bascule, suppression de l'ancien code">
    <g v-for="(t, i) in temps" :key="t.titre" :transform="`translate(${i * 217}, 0)`">
      <text x="95" y="20" text-anchor="middle" class="titre">{{ i + 1 }}. {{ t.titre }}</text>
      <rect x="0" y="40" width="190" height="34" rx="6" fill="#fdb802" stroke="#15110d" stroke-width="2" />
      <text x="95" y="63" text-anchor="middle" class="fort">façade</text>
      <g v-if="t.ancien">
        <line x1="45" y1="74" x2="45" y2="98" stroke="#15110d" stroke-width="3" />
        <rect x="0" y="98" width="90" :height="t.ancien" rx="6" fill="#15110d" />
        <text x="45" y="125" text-anchor="middle" fill="#fff" class="clair">ancien</text>
      </g>
      <g v-if="t.nouveau">
        <line x1="145" y1="74" x2="145" y2="98" stroke="#15110d" stroke-width="3" :stroke-dasharray="i === 1 ? '5 4' : undefined" />
        <rect x="100" y="98" width="90" :height="t.nouveau" rx="6" fill="#c4160f" />
        <text x="145" y="121" text-anchor="middle" class="clair">nouveau</text>
      </g>
    </g>
    <text x="0" y="238">En pointillés : le nouveau code est appelé et comparé, mais sa réponse n'est pas utilisée.</text>
  </svg>
</template>

<style scoped>
text { font: 600 15px Quicksand, sans-serif; fill: #15110d; }
.titre { font: 700 19px 'Josefin Sans', sans-serif; }
.fort { font-weight: 700; }
.clair { fill: #fff; font-weight: 700; }
</style>
