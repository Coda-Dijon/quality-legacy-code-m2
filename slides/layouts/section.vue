<script setup lang="ts">
// Ouvre un module (module: 3) ou un kata (kata: 1)
defineProps<{ module?: number, kata?: number, image?: string }>()
const jungle = import.meta.env.BASE_URL + 'illustrations/jungle.svg'
</script>

<template>
  <div class="slidev-layout section" :class="{ kata }">
    <div class="texte">
      <p v-if="module" class="repere"><span>Module</span> {{ module }}</p>
      <p v-if="kata" class="repere"><span>Kata</span> {{ kata }}</p>
      <slot />
    </div>
    <Carte v-if="image" :image="image" />
    <img class="jungle" :src="jungle" alt="" />
  </div>
</template>

<style scoped>
.section {
  position: relative;
  display: flex;
  align-items: center;
  gap: 3.5rem;
  height: 100%;
  padding: 0 4.5rem;
  background: var(--nuit);
  color: #fff;
}

.kata {
  border: 14px solid var(--rouge);
}

.jungle {
  position: absolute;
  left: 0;
  bottom: 0;
  width: 100%;
  height: 9rem;
}

.texte {
  flex: 1;
}

.texte,
.section > .carte {
  position: relative;
  z-index: 1;
}

.section > .carte {
  width: 24rem;
  flex-shrink: 0;
}

.repere {
  margin: 0 0 0.8rem;
  font: 700 2rem/1 'Josefin Sans', sans-serif;
  color: var(--ambre);
}

.repere span {
  font-family: 'Jurassic Park';
  font-weight: 400;
  font-size: 2.4rem;
}

.section :deep(h1) {
  font-size: 2.9rem;
}

.section :deep(p:not(.repere)),
.section :deep(li) {
  font-size: 1.25rem;
  line-height: 1.6;
}

.section :deep(code) {
  background: none;
  color: var(--ambre);
}

.section :deep(a),
.section :deep(strong) {
  color: var(--ambre);
}
</style>
