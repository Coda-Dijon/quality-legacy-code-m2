<script setup lang="ts">
// Les couvertures appartiennent à leurs éditeurs. Chacune mène à la page officielle du livre
const livres = [
  ['feathers', 'Working Effectively with Legacy Code, Michael Feathers', 'https://www.informit.com/store/working-effectively-with-legacy-code-9780131177055'],
  ['carlo', 'Legacy Code: First Aid Kit, Nicolas Carlo', 'https://understandlegacycode.com/first-aid-kit/'],
  ['seemann', 'Code That Fits in Your Head, Mark Seemann', 'https://www.informit.com/store/code-that-fits-in-your-head-heuristics-for-software-9780137464401'],
  ['fowler', 'Refactoring, Martin Fowler', 'https://martinfowler.com/books/refactoring.html'],
  ['mikado', 'The Mikado Method, Ola Ellnestam et Daniel Brolund', 'https://www.manning.com/books/the-mikado-method'],
  ['tornhill', 'Your Code as a Crime Scene, Adam Tornhill', 'https://pragprog.com/titles/atcrime2/your-code-as-a-crime-scene-second-edition/'],
  ['brandolini', 'Introducing EventStorming, Alberto Brandolini', 'https://leanpub.com/introducing_eventstorming'],
  ['accelerate', 'Accelerate, Nicole Forsgren, Jez Humble et Gene Kim', 'https://itrevolution.com/product/accelerate/'],
]
const base = import.meta.env.BASE_URL + 'livres/'
</script>

<template>
  <div class="livres">
    <a v-for="[image, titre, lien] in livres" :key="image" :href="lien" :title="titre" target="_blank" rel="noopener">
      <img :src="`${base}${image}.webp`" :alt="titre" />
    </a>
  </div>
</template>

<style scoped>
.livres { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1.1rem 1.5rem; justify-items: center; }
.livres a { display: block; border: 0 !important; transition: transform 0.2s; }
.livres a:hover, .livres a:focus-visible { transform: translateY(-4px) scale(1.04); }
.livres img { height: 12rem; width: auto; border-radius: 3px; box-shadow: 0 4px 12px rgb(21 17 13 / 35%); }
</style>
