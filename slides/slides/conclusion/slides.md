---
routeAlias: conclusion
layout: section
image: rien-senti.webp
---

# Tu es encore en vie

Le parc aussi.

---
layout: atelier
mode: Restitution
routeAlias: restitution
---

# Raconte ta zone

Chaque équipe présente :

1. La zone, **avant et après**, avec ses deux pyramides de tests
2. Une décision **assumée**, et ce qu'elle a coûté
3. Une **erreur de l'IA**, et comment tu l'as détectée
4. Ton **dashboard**, et ce qu'il t'a fait décider

---

# Ce qu'on retient

<Vignette image="raptor.webp" />

<v-clicks>

- **Mesurer** avant de changer, **livrer** pendant qu'on change
- Un filet d'abord : décrire ce que le code **fait**
- Un **seam** pour tester, un **Sprout** ou un **Wrap** pour ajouter, un **Strangler** pour remplacer
- L'IA va vite. La **direction** et la **preuve** restent à toi
- Un indicateur sert à **décider**, sinon il décore

</v-clicks>

---
routeAlias: checklist
---

# Lundi matin

<div class="grid grid-cols-2 gap-5">

<div class="bloc">

### Regarder

- Les 10 fichiers les plus modifiés
- Qui est **seul** à les connaître ?

</div>

<div class="bloc">

### Sécuriser

- Un test de caractérisation sur le premier
- Le casser, pour vérifier qu'il **voit**

</div>

<div class="bloc rouge">

### Avancer

- Un Sprout pour la prochaine demande
- Un quality gate, sur le **nouveau** code

</div>

<div class="bloc nuit">

### Partager

- Un indicateur, avec sa décision
- Une revue qualité, à essayer une fois

</div>

</div>

<div class="pancarte mt-6">Choisis-en une. Dis-la à ton voisin</div>

---
routeAlias: ressources
class: ressources
---

# Ressources : les livres

<Livres />

<!--
Chaque couverture est cliquable.
Un seul pour commencer : Feathers. Pour s'en servir dès demain : Carlo.
-->

---
class: ressources
---

# Ressources : en ligne

<div class="grid grid-cols-2 gap-4">
<div class="bloc">

### Lire et regarder

- Nicolas Carlo, [Understand Legacy Code](https://understandlegacycode.com/)
- Martin Fowler, [Strangler Fig](https://martinfowler.com/bliki/StranglerFigApplication.html)
- Sandro Mancuso, [Testing and Refactoring Legacy Code](https://youtu.be/LSqbXorkyfQ) (vidéo)
- Benjamin Lacroix et Jordan Nourry, [Notre IA et nous contre le legacy](https://youtu.be/dE_y8bVsNLc) (vidéo)

</div>
<div class="bloc nuit">

### S'entraîner

- [Trip Service Kata](https://github.com/sandromancuso/trip-service-kata/), Sandro Mancuso
- [Gilded Rose](https://github.com/emilybache/GildedRose-Refactoring-Kata), idéal pour l'Approval Testing
- [Jurassic Code](https://github.com/ythirion/jurassic-code), l'atelier d'origine
- [Samman Coaching](https://sammancoaching.org/), Emily Bache

</div>
<div class="bloc nuit">

### S'outiller

- [Verify](https://github.com/VerifyTests/Verify) et [ApprovalTests](https://approvaltests.com/)
- [La pyramide de tests](https://ythirion.github.io/outils-du-bouchonnois/pyramide/), pour dessiner la tienne
- [CodeScene](https://codescene.io/projects/89864), le projet du parc
- [C4 model](https://c4model.com), Simon Brown
- [EventStorming](https://www.eventstorming.com/), Alberto Brandolini

</div>
<div class="bloc">

### Mesurer

- [Les métriques DORA](https://dora.dev/guides/dora-metrics/)
- Forsgren et al., [The SPACE of Developer Productivity](https://queue.acm.org/detail.cfm?id=3454124)

</div>
</div>

---
layout: cover
---

# Merci !

La vie trouve toujours un chemin. Ton refactoring aussi.
