<script setup lang="ts">
// Une frise Event Storming : le temps va de gauche à droite.
// "visite" explique la méthode, "grammaire" montre un process, "parc" est la correction. clic avance dans la construction.
type Postit = { x: number, type: string, texte: string, pivot?: boolean, absent?: boolean, vrac?: string }
type Contexte = { nom: string, de: number, a: number, c: string }
type Frise = { n: number, qui: Postit[], quoi: Postit[], doute: Postit[], contextes: Contexte[], etapes: { ordre: number, qui: number, doute: number, pivot: number, contexte: number } }

const props = withDefaults(defineProps<{ exemple: 'visite' | 'grammaire' | 'parc', clic?: number }>(), { clic: 99 })
const evt = (x: number, texte: string, plus: Partial<Postit> = {}): Postit => ({ x, type: 'evt', texte, ...plus })
const doute = (x: number, texte: string): Postit => ({ x, type: 'hotspot', texte })
const bleu = '#1f6f8f', vert = '#2f7d3b', rouge = '#c4160f', brun = '#7a4a00'

const frises: Record<string, Frise> = {
  visite: {
    n: 6, qui: [], doute: [],
    quoi: [
      evt(1, 'Billet acheté', { vrac: 'translate(210%, -45%) rotate(-5deg)' }),
      evt(2, 'Visiteur entré', { pivot: true, vrac: 'translate(-90%, 40%) rotate(4deg)' }),
      evt(3, 'Visite commencée', { vrac: 'translate(210%, 50%) rotate(3deg)' }),
      evt(4, 'T-Rex aperçu', { vrac: 'translate(-215%, -40%) rotate(-3deg)' }),
      evt(5, 'Visite terminée', { pivot: true, vrac: 'translate(-90%, 65%) rotate(5deg)' }),
      evt(6, 'Souvenir acheté', { vrac: 'translate(-20%, -50%) rotate(-4deg)' }),
    ],
    contextes: [{ nom: 'Billetterie', de: 1, a: 2, c: bleu }, { nom: 'Visite', de: 3, a: 5, c: vert }, { nom: 'Boutique', de: 6, a: 6, c: brun }],
    etapes: { ordre: 1, qui: 0, doute: 0, pivot: 2, contexte: 3 },
  },
  grammaire: {
    n: 5, qui: [], doute: [{ x: 4, type: 'hotspot', texte: 'Hotspot : et si le parc est plein ?' }],
    quoi: [
      { x: 1, type: 'vue', texte: 'Read model : places restantes' }, { x: 2, type: 'acteur', texte: 'Acteur : visiteur' },
      { x: 3, type: 'commande', texte: 'Commande : acheter un billet' }, { x: 4, type: 'regle', texte: 'Règle : il reste une place' },
      evt(5, 'Événement : billet acheté'),
    ],
    contextes: [{ nom: 'Billetterie', de: 1, a: 5, c: bleu }],
    etapes: { ordre: 0, qui: 0, doute: 0, pivot: 0, contexte: 0 },
  },
  parc: {
    n: 8, qui: [{ x: 1, type: 'acteur', texte: 'Équipe du parc' }],
    quoi: [
      evt(1, 'Zone ajoutée'), evt(2, 'Zone ouverte', { pivot: true }), evt(3, 'Dinosaure ajouté'), evt(4, 'Compatibilité vérifiée'),
      evt(5, 'Cohabitation refusée', { absent: true }), evt(6, 'Dinosaure déplacé', { pivot: true }), evt(7, 'Alerte affichée'), evt(8, 'Zone fermée'),
    ],
    doute: [
      doute(1, 'Qui fait quoi ?'), doute(2, 'Ouverte à qui ?'), doute(3, 'Et le repas ?'), doute(4, 'Rien n\'y oblige'),
      doute(5, 'Absent du code'), doute(6, 'Même un inconnu ?'), doute(7, 'Trop tard ?'), doute(8, 'On peut en sortir ?'),
    ],
    contextes: [
      { nom: 'Zones', de: 1, a: 2, c: bleu }, { nom: 'Population', de: 3, a: 3, c: vert }, { nom: 'Cohabitation', de: 4, a: 5, c: rouge },
      { nom: 'Population', de: 6, a: 6, c: vert }, { nom: 'Sécurité', de: 7, a: 8, c: brun },
    ],
    etapes: { ordre: 0, qui: 1, doute: 2, pivot: 3, contexte: 4 },
  },
}
const f = frises[props.exemple]
const vu = (etape: keyof Frise['etapes']) => props.clic >= f.etapes[etape]
</script>

<template>
  <div class="mur" :class="{ dense: f.n > 6 }">
    <div class="temps" :class="{ cache: !vu('ordre') }"><span>Temps</span></div>
    <div class="frise" :style="{ gridTemplateColumns: `repeat(${f.n}, minmax(0, 1fr))` }">
      <div v-for="c in f.contextes" :key="c.nom + c.de" class="ctx" :class="{ cache: !vu('contexte') }" :style="{ gridColumn: `${c.de} / ${c.a + 1}`, '--c': c.c }">{{ c.nom }}</div>
      <i v-for="p in f.quoi.filter(q => q.pivot)" :key="'l' + p.x" class="ligne" :class="{ cache: !vu('pivot') }" :style="{ gridColumn: p.x }" />
      <div v-for="p in f.qui" :key="'q' + p.x" class="st qui" :class="[p.type, { cache: !vu('qui') }]" :style="{ gridColumn: p.x }">{{ p.texte }}</div>
      <div
        v-for="p in f.quoi" :key="'e' + p.x" class="st quoi"
        :class="[p.type, { pivot: p.pivot && vu('pivot'), absent: p.absent, cache: p.absent && !vu('doute') }]"
        :style="{ gridColumn: p.x, transform: vu('ordre') ? 'none' : p.vrac }"
      ><b v-if="p.pivot && vu('pivot')">PIVOT</b>{{ p.texte }}</div>
      <div v-if="exemple === 'visite'" class="st quoi evt" :class="{ cache: vu('ordre') }" style="grid-column: 5; transform: translate(60%, 25%) rotate(-3deg)">Place réservée</div>
      <div v-for="p in f.doute" :key="'d' + p.x" class="st doute hotspot" :class="{ cache: !vu('doute') }" :style="{ gridColumn: p.x }">{{ p.texte }}</div>
    </div>
  </div>
</template>

<style scoped>
.mur { padding: 0.6rem 1.1rem 1rem; border: 3px solid var(--nuit); background: #fff; }
.temps { display: flex; align-items: center; gap: 0.6rem; margin-bottom: 0.7rem; font: 500 0.8rem 'Fira Code', monospace; transition: opacity 0.3s; }
.temps::after { content: ''; flex: 1; height: 3px; background: linear-gradient(var(--nuit), var(--nuit)); clip-path: none; }
.temps span::after { content: ' →'; }
.frise { display: grid; grid-template-rows: 1.5rem auto minmax(4.3rem, auto) auto 0.2rem; gap: 0.5rem 1.2rem; }
.st { position: relative; z-index: 1; padding: 0.4rem 0.55rem; border: 2px solid var(--nuit); background: var(--fond); font-size: 0.95rem; font-weight: 700; line-height: 1.25; transition: transform 0.5s, opacity 0.3s; }
.st b { display: block; width: max-content; margin-bottom: 0.2rem; padding: 0 0.35rem; background: var(--nuit); color: var(--ambre) !important; font-size: 0.65rem; letter-spacing: 0.06em; }
.qui { grid-row: 2; }
.quoi { grid-row: 3; }
.doute { grid-row: 4; align-self: start; }
.evt { --fond: #ffa94d; }
.commande { --fond: #74c0fc; }
.acteur { --fond: #ffe066; }
.regle { --fond: #d0bfff; }
.vue { --fond: #8ce99a; }
.hotspot { --fond: #ff6b6b; transform: rotate(-2deg); }
.absent { border: 3px dashed #d97706; background: #fff; }
.pivot { border-width: 4px; box-shadow: 4px 4px 0 var(--nuit); }
.ctx { grid-row: 1 / 6; margin: 0 -0.38rem; padding: 0.15rem 0.5rem; border: 3px dashed var(--c); border-radius: 0.7rem; color: var(--c); font: 700 1rem 'Josefin Sans', sans-serif; transition: opacity 0.3s; }
.ligne { grid-row: 1 / 6; justify-self: end; width: 0; border-right: 4px solid var(--nuit); transform: translateX(calc(0.6rem + 2px)); transition: opacity 0.3s; }
.dense .frise { gap: 0.5rem 1rem; }
.dense .st { padding: 0.35rem 0.3rem; font-size: 0.7rem; }
.dense .ctx { margin: 0 -0.32rem; padding: 0.15rem 0.35rem; font-size: 0.85rem; }
.dense .ligne { transform: translateX(calc(0.5rem + 2px)); }
.cache { opacity: 0; }
</style>
