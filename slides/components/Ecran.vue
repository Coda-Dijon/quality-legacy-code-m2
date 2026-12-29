<script setup lang="ts">
// Une capture dans une fenêtre de navigateur. lien : une adresse, ou un fichier de public/
const props = defineProps<{ image: string, url?: string, lien?: string }>()
const cible = props.lien && (props.lien.startsWith('http') ? props.lien : import.meta.env.BASE_URL + props.lien)
const src = import.meta.env.BASE_URL + props.image
</script>

<template>
  <figure>
    <div class="barre"><i /><i /><i /><span>{{ url ?? 'localhost:3000' }}</span></div>
    <component :is="cible ? 'a' : 'div'" :href="cible" :target="cible && '_blank'" class="page"><img :src="src" alt="" /></component>
  </figure>
</template>

<style scoped>
figure { margin: 0; overflow: hidden; border: 3px solid var(--nuit); border-radius: 0.7rem; background: #0a0a0a; box-shadow: 6px 6px 0 var(--ambre); }
.barre { display: flex; align-items: center; gap: 0.35rem; padding: 0.3rem 0.7rem; background: var(--nuit); }
.barre i { width: 0.6rem; height: 0.6rem; border-radius: 50%; background: var(--rouge); }
.barre i:nth-child(2) { background: var(--ambre); }
.barre i:nth-child(3) { background: #7cc05b; }
.barre span { margin-left: 0.6rem; font: 500 0.7rem 'Fira Code', monospace; color: #cfc6b8; }
a.page { border: 0; }
img { display: block; width: 100%; }
</style>
