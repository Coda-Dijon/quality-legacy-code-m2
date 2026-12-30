---
routeAlias: module-5
layout: section
module: 5
image: t-rex.webp
---

# Où attaquer ?

On ne refactorera pas tout. Et c'est une bonne nouvelle.

---
layout: atelier
mode: Vote à main levée
---

# Un seul fichier

Tu as le droit d'améliorer **un seul fichier** du parc.

Lequel ? Et **pourquoi** celui-là ?

<!--
Noter les votes au tableau, sans commenter. On y revient après l'atelier.
-->

---

# Un hotspot

<Vignette image="meteore.webp" />

<div class="text-center text-4xl font-bold my-10">complexité <span class="text-parc-brique">×</span> fréquence de changement</div>

<v-clicks>

- Un code affreux que personne ne modifie **ne coûte presque rien**
- Un code moyen modifié chaque semaine coûte **chaque semaine**

</v-clicks>

---

# L'historique raconte l'équipe

<Vignette image="illustrations/ambre.svg" />

<v-clicks>

- **Quels fichiers** changent le plus ?
- Lesquels changent **ensemble**, sans raison visible ?
- **Qui** les connaît ? Cette personne est-elle encore là ?

</v-clicks>

```bash
git log --format= --name-only -- src | sort | uniq -c | sort -rn | head
git shortlog -sn HEAD -- src/JurassicCode
```

---

# Choisir une zone

| Critère | Où trouver la réponse |
|---|---|
| Ça change souvent | historique Git, CodeScene |
| C'est complexe | SonarCloud, CodeScene |
| Le métier en dépend | Event Storming |
| La demande **passe par là** | le flux que tu as retracé |

<div v-click class="mt-6 text-lg">

Puis, dans la zone, les questions de Feathers : quels sont les **points de changement** ? Et d'où peut-on **observer** l'effet ?

</div>

---
layout: atelier
solution: carnet/zone.html
---

# Ta zone, sur une page

1. Le **périmètre** : quelles méthodes, quels fichiers ?
2. **Pourquoi** elle, avec deux preuves
3. Ce que tu **laisses** volontairement
4. Le **risque** que tu acceptes

<div class="pancarte mt-6">Moins de 10 % du code</div>

---
layout: correction
---

# Le parc, vu par son historique

<Hotspots class="w-full max-h-[21rem]" />

<!--
styled/index.ts est le plus gros fichier, mais il change peu : il peut attendre.
Class1.cs change dans 25 commits sur 64, avec 7 auteurs. Le principal, Dennis Nedry, est parti en juin.
Survoler un point affiche ses chiffres.
Zone attendue : placer et déplacer un dinosaure, dans ParkService, et la couche d'accès aux données. Une autre zone bien argumentée se discute, mais la fonctionnalité doit passer par elle.
-->

---
layout: correction
---

# La même histoire, dans CodeScene

<div class="grid grid-cols-[19rem_1fr] gap-7 items-center">

<Ecran image="codescene-hotspots.webp" url="codescene.io" lien="https://codescene.io/projects/89864" />

<div>

- Un cercle : un fichier. Sa taille : le nombre de lignes
- Plus il est rouge, plus il **change**
- Le plus gros n'est pas le plus rouge

<div v-click class="pancarte mt-6">Le point rouge, c'est Class1.cs</div>

</div>

</div>

---
layout: correction
---

# Pourquoi lui ?

<Ecran image="codescene-fichiers.webp" url="codescene.io" lien="https://codescene.io/projects/89864" class="w-[33rem]" />

<div v-click class="mt-4">

*Deep, Nested Complexity* : des branches dans des branches. Tu sauras bientôt par laquelle commencer.

</div>

---
layout: correction
---

# Et si Nedry s'en va ?

<div class="grid grid-cols-[27rem_1fr] gap-7 items-center">

<Ecran image="codescene-depart.webp" url="codescene.io" lien="https://codescene.io/projects/89864" />

<div>

En rouge, ce que l'équipe **ne connaît plus**.

<div v-click>

Il est parti en juin. Le code, lui, est resté.

</div>

</div>

</div>

<!--
Simulation de départ de CodeScene : Simulations, puis Offboarding. Nedry est l'auteur principal de 15 fichiers.
Demander qui l'on simulerait dans leur propre équipe.
-->
