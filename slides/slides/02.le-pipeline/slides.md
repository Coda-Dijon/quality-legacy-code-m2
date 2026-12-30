---
routeAlias: module-2
layout: section
module: 2
image: tyrolienne.webp
---

# Le pipeline, avant de toucher au code

Livrer le legacy tel quel, automatiquement.

---
layout: atelier
mode: En équipe
---

# De ton commit à tes utilisateurs

Dans ton entreprise, dessine le trajet d'un changement :

- toutes les étapes, **automatiques ou manuelles**
- où est-ce que ça **attend** ?
- à quelle étape découvre-t-on les problèmes ?

---

# Pourquoi commencer par là ?

<Vignette image="tyrolienne.webp" />

<v-clicks>

- On connaît l'état de départ **avant** d'avoir touché au code
- Chaque refactoring passera par le **même contrôle**
- Livrer petit et souvent rend chaque échec **petit**
- Les données du dashboard commencent à **s'accumuler**

</v-clicks>

---

# Release ou déploiement ?

<div class="grid grid-cols-2 gap-8">

<div class="bloc">

### Release

Une version **prête**, numérotée et téléchargeable, avec ses notes.

</div>

<div class="bloc nuit">

### Déploiement

Cette version **installée** quelque part.

</div>

</div>

<div class="mt-8 text-lg">

Ici, on s'arrête à la **release**. Elle remplacera le déploiement dans nos mesures : c'est une approximation, on en reparlera.

</div>

---

# Un numéro qui veut dire quelque chose

<div class="text-center text-6xl font-bold my-8">1 . 4 . 2</div>

<div class="grid grid-cols-3 gap-5">

<div class="bloc rouge">

### Majeure

Ça **casse** un usage existant

</div>

<div class="bloc">

### Mineure

Une **fonctionnalité** en plus

</div>

<div class="bloc nuit">

### Correctif

Un **bug** en moins

</div>

</div>

<div class="mt-6">

Avec des commits conventionnels (`feat:`, `fix:`), un outil peut écrire les notes de version à ta place.

</div>

---

# On construit par étapes

<Pipeline etapes="Build, Tests, Release, Lint" :actif="$clicks" />

<v-clicks>

1. **Build** : le back, puis le front
2. **Tests** : un test rouge doit bloquer
3. **Release** : un tag, un changelog, l'API et le front en archives
4. **Lint** : relire le code **sans l'exécuter**, pour repérer erreurs probables et écarts de style. Ici, le front (ESLint) et les messages de commit (commitlint)

</v-clicks>

<div v-click class="pancarte mt-5">Chaque étape tourne avant de passer à la suivante</div>

---
class: code-long
---

# Le point de départ

```yaml
name: CI

on:
  push:
    branches: [ main ]
  pull_request:

jobs:
  back:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: '10.0.x'
      - run: dotnet test src/JurassicCode.Tests
```

<div v-click class="pancarte mt-4">Comment savoir que ce pipeline protège vraiment ?</div>

<!--
Réponse attendue : casser un test exprès, et vérifier que le pipeline devient rouge.
-->

---
layout: atelier
solution: correction/module-2:.github/workflows/ci.yml
---

# Publie ta v0.1.0

1. Build et tests, sur chaque push
2. **Casse un test exprès** : le pipeline doit bloquer
3. Une release à chaque tag `v*`, avec ses notes et ses archives
4. Le lint du front et des messages de commit

<div class="pancarte mt-6">Le code du parc ne change pas</div>

<!--
- git-cliff produit le changelog à partir des commits.
- `npm run lint` échoue au départ : le dépôt n'a pas de configuration ESLint. La créer fait partie du travail.
- commitlint : seulement sur les nouveaux commits, l'historique du parc ne le passerait pas.
- Équipe bloquée : la faire avancer jusqu'à la release, le lint peut attendre.
-->

---
layout: correction
---

# Qu'est-ce qui a changé ?

<Vignette image="raptor.webp" />

- Le code est **aussi mauvais** qu'avant
- Mais que sais-tu faire **maintenant** que tu ne savais pas faire ?

<div v-click class="pancarte mt-8">Tu peux livrer, et tu peux revenir en arrière</div>

---
layout: atelier
mode: Avant de partir, à chaque séance
routeAlias: releve
---

# Le relevé du parc

1. Publie une **release**, même petite
2. Note tes **indicateurs**
3. Réponds, chacun pour soi, de 1 à 5 :

<div class="pancarte mt-4">À quel point oserais-tu modifier ce code ?</div>

<!--
Slide à ressortir à la fin de chaque séance : /releve
Ces réponses nourrissent la dimension Satisfaction du dashboard, au module 10.
-->
