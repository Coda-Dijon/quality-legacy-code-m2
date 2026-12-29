<script setup lang="ts">
// Mesuré avec git log et wc -l sur les 64 commits du parc.
// fort : le fichier qui cumule taille et changements
const fichiers = [
  { nom: 'Class1.cs', commits: 25, lignes: 198, fort: true, etiquette: true },
  { nom: 'Init.cs', commits: 7, lignes: 277, etiquette: true },
  { nom: 'ParkController.cs', commits: 7, lignes: 112, etiquette: true },
  { nom: 'DataAccessLayer.cs', commits: 6, lignes: 50, etiquette: true },
  { nom: 'Dinosaurs.tsx', commits: 5, lignes: 264 },
  { nom: 'styled/index.ts', commits: 3, lignes: 612, etiquette: true },
  { nom: 'Startup.cs', commits: 3, lignes: 76 },
  { nom: 'Program.cs', commits: 3, lignes: 74 },
  { nom: 'SpeciesCompatibilityChecker.tsx', commits: 3, lignes: 123 },
  { nom: 'Tests.cs', commits: 3, lignes: 110 },
]
const x = (c: number) => 60 + c * 26
const y = (l: number) => 330 - l * 0.46
</script>

<template>
  <svg viewBox="0 0 780 385" role="img" aria-label="Nombre de lignes et nombre de commits par fichier">
    <g v-for="l in [0, 200, 400, 600]" :key="l">
      <line x1="60" x2="750" :y1="y(l)" :y2="y(l)" stroke="#e4dccb" />
      <text x="50" :y="y(l) + 5" text-anchor="end">{{ l }}</text>
    </g>
    <text v-for="c in [0, 5, 10, 15, 20, 25]" :key="c" :x="x(c)" y="350" text-anchor="middle">{{ c }}</text>
    <text x="405" y="378" text-anchor="middle" class="axe">Nombre de commits</text>
    <text x="60" y="22" class="axe">Lignes de code</text>
    <g v-for="f in fichiers" :key="f.nom">
      <circle :cx="x(f.commits)" :cy="y(f.lignes)" :r="f.fort ? 13 : 7" :fill="f.fort ? '#c4160f' : '#8a8073'" stroke="#fffaf0" stroke-width="2">
        <title>{{ f.nom }} : {{ f.commits }} commits, {{ f.lignes }} lignes</title>
      </circle>
      <text v-if="f.etiquette" :x="x(f.commits) + (f.fort ? 0 : 13)" :y="y(f.lignes) + (f.fort ? -22 : 5)" :text-anchor="f.fort ? 'middle' : 'start'" :class="{ fort: f.fort }" class="nom">{{ f.nom }}</text>
    </g>
  </svg>
</template>

<style scoped>
text { font: 500 14px Quicksand, sans-serif; fill: #5d554a; }
.axe, .nom { font-weight: 700; fill: #15110d; }
.fort { font-size: 18px; }
</style>
