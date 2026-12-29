<script setup lang="ts">
// Le cycle de l'Approval Testing. clic : 1 montre la validation, 2 les runs suivants, 3 les deux issues possibles
withDefaults(defineProps<{ clic?: number }>(), { clic: 99 })
const lignes = [0, 1, 2, 3, 4]
const largeurs = [58, 72, 46, 66, 52]
</script>

<template>
  <svg viewBox="0 0 960 372" role="img" aria-label="Premier run : le test échoue et écrit la réponse. Un humain la relit et la valide. Ensuite, chaque run compare la réponse à la version validée.">
    <defs>
      <marker id="appr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto"><path d="M0 0L10 5L0 10Z" /></marker>
    </defs>

    <!-- 1. Premier run -->
    <g>
      <rect class="cadre" x="4" y="4" width="290" height="364" rx="12" />
      <text class="titre" x="24" y="40">1. Premier run</text>
      <rect class="legacy" x="24" y="62" width="250" height="52" rx="8" />
      <text class="blanc" x="149" y="94">code legacy</text>
      <path class="lien" d="M149 116V148" marker-end="url(#appr)" />
      <g transform="translate(101 154)">
        <path class="page" d="M0 0H72L96 24V122H0Z" /><path class="pli" d="M72 0V24H96" />
        <path v-for="i in lignes" :key="i" class="ligne" :d="`M14 ${38 + i * 16}h${largeurs[i]}`" />
      </g>
      <text class="fichier" x="149" y="302">*.received.txt</text>
      <rect class="etat rouge" x="24" y="318" width="250" height="36" rx="8" />
      <text class="blanc" x="149" y="342">Rouge : rien de validé</text>
    </g>

    <!-- 2. Validation -->
    <g :class="{ cache: clic < 1 }">
      <rect class="cadre ambre" x="335" y="4" width="290" height="364" rx="12" />
      <path class="lien gros" d="M296 215H331" marker-end="url(#appr)" />
      <text class="titre" x="355" y="40">2. Tu relis, tu valides</text>
      <circle class="humain" cx="480" cy="82" r="16" /><path class="humain" d="M446 134C446 94 514 94 514 134Z" />
      <g transform="translate(432 154)">
        <path class="page" d="M0 0H72L96 24V122H0Z" /><path class="pli" d="M72 0V24H96" />
        <path v-for="i in lignes" :key="i" class="ligne" :d="`M14 ${38 + i * 16}h${largeurs[i]}`" />
        <g transform="rotate(-14 48 78)"><rect class="tampon" x="-16" y="60" width="128" height="36" rx="5" /><text class="valide" x="48" y="85">VALIDÉ</text></g>
      </g>
      <text class="fichier" x="480" y="302">*.verified.txt</text>
      <rect class="etat nuit" x="355" y="318" width="250" height="36" rx="8" />
      <text class="blanc" x="480" y="342">Commité avec le test</text>
    </g>

    <!-- 3. Runs suivants -->
    <g :class="{ cache: clic < 2 }">
      <rect class="cadre" x="666" y="4" width="290" height="364" rx="12" />
      <path class="lien gros" d="M627 215H662" marker-end="url(#appr)" />
      <text class="titre" x="686" y="40">3. À chaque run</text>
      <g v-for="(p, k) in ['received', 'verified']" :key="p" :transform="`translate(${698 + k * 146} 62) scale(0.84)`">
        <path class="page" d="M0 0H72L96 24V122H0Z" /><path class="pli" d="M72 0V24H96" />
        <path v-for="i in lignes" :key="i" class="ligne" :d="`M14 ${38 + i * 16}h${largeurs[i]}`" />
      </g>
      <text class="compare" x="811" y="126">=?</text>
      <text class="fichier" x="738" y="190">received</text><text class="fichier" x="884" y="190">verified</text>
    </g>
    <g :class="{ cache: clic < 3 }">
      <rect class="etat vert" x="686" y="206" width="250" height="36" rx="8" />
      <text class="blanc" x="811" y="230">Pareil : vert</text>
      <rect class="etat rouge" x="686" y="254" width="250" height="36" rx="8" />
      <text class="blanc" x="811" y="278">Différent : rouge</text>
      <text class="issue" x="686" y="318">Voulu ? <tspan>Valide à nouveau</tspan></text>
      <text class="issue" x="686" y="346">Pas voulu ? <tspan>Corrige le code</tspan></text>
    </g>
  </svg>
</template>

<style scoped>
svg { font-family: Quicksand, sans-serif; }
g { transition: opacity 0.3s; }
text { fill: var(--nuit); }
.cadre { fill: #fff; stroke: var(--nuit); stroke-width: 3; }
.cadre.ambre { fill: #fee6ad; }
.titre { font-size: 21px; font-weight: 700; }
.legacy, .etat.nuit { fill: var(--nuit); }
.blanc { fill: #fff; font-size: 17px; font-weight: 700; text-anchor: middle; }
.page { fill: var(--sable); stroke: var(--nuit); stroke-width: 2.5; stroke-linejoin: round; }
.pli { fill: none; stroke: var(--nuit); stroke-width: 2.5; stroke-linejoin: round; }
.ligne { stroke: #8d8579; stroke-width: 4; stroke-linecap: round; }
.fichier { font: 500 16px 'Fira Code', monospace; text-anchor: middle; }
.lien { fill: none; stroke: var(--nuit); stroke-width: 3; }
.gros { stroke-width: 4; }
.humain { fill: var(--nuit); }
.tampon { fill: #fff; stroke: #2f7d3b; stroke-width: 4; }
.valide { fill: #2f7d3b; font-size: 23px; font-weight: 700; text-anchor: middle; letter-spacing: 1px; }
.compare { font-size: 30px; font-weight: 700; text-anchor: middle; }
.rouge { fill: var(--brique); }
.vert { fill: #2f7d3b; }
.issue { font-size: 17px; font-weight: 700; }
.issue tspan { font-weight: 500; }
.cache { opacity: 0; }
</style>
