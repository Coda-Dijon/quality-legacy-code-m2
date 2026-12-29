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

<div class="text-center text-4xl font-bold my-10">complexité <span class="text-parc-brique">×</span> fréquence de changement</div>

<v-clicks>

- Un code affreux que personne ne modifie **ne coûte presque rien**
- Un code moyen modifié chaque semaine coûte **chaque semaine**

</v-clicks>

---

# L'historique raconte l'équipe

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
