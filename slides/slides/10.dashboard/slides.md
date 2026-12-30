---
routeAlias: module-10
layout: section
module: 10
image: illustrations/cadran.svg
---

# Le dashboard

Mesurer pour décider, pas pour décorer.

---
layout: atelier
mode: Bonne ou mauvaise nouvelle ?
---

# « On a doublé le nombre de déploiements ! »

À deux :

- trouvez une histoire où c'est **excellent**
- trouvez une histoire où c'est **catastrophique**
- de quoi avez-vous besoin pour **trancher** ?

---

# Mesurer la livraison : DORA

<div class="grid grid-cols-2 gap-8">

<div class="bloc">

### Le débit

- **Change lead time** : du commit à la livraison
- **Deployment frequency**
- **Failed deployment recovery time** : le temps pour réparer une livraison ratée

</div>

<div class="bloc rouge">

### L'instabilité

- **Change fail rate** : la part de livraisons à réparer
- **Deployment rework rate** : la part de livraisons non prévues, pour corriger

</div>

</div>

<div v-click class="mt-6">

*Accelerate* en décrivait quatre. La recherche a continué : [dora.dev](https://dora.dev/guides/dora-metrics/)

</div>

---
layout: statement
---

# Vite **ou** bien ?

Selon DORA, vitesse et stabilité vont ensemble dans la plupart des équipes

---

# Mesurer le travail : SPACE

| | Dimension | Dans le parc |
|---|---|---|
| **S** | Satisfaction | « oserais-tu modifier ce code ? » |
| **P** | Performance | surprises traitées, régressions évitées |
| **A** | Activité | pull requests fusionnées |
| **C** | Communication | délai de première revue |
| **E** | Efficacité | durée du pipeline, attente |

<div v-click class="pancarte mt-5">Au moins trois dimensions à la fois, jamais une seule</div>

---

# Quand une mesure devient un objectif

<v-clicks>

- On récompense la **couverture** : on obtient des tests sans assertion
- On récompense les **commits** : on obtient des commits
- On compare les **personnes** : on obtient des silences

</v-clicks>

<div v-click class="mt-8 text-xl">

C'est la **loi de Goodhart** : une mesure qui devient un objectif cesse d'être une bonne mesure.

</div>

<div v-click class="pancarte mt-6">On mesure un système, pas des individus</div>

---
layout: atelier
solution: dashboard/index.html
---

# Complète ton dashboard

Repars de ta version 0, et ajoute :

1. les **métriques DORA**, à partir de tes releases
2. **trois dimensions de SPACE**
3. la **santé du code** de ta zone, avant et après

<div class="pancarte mt-6">Écris ce que tes chiffres ne permettent pas de dire</div>

<!--
Release = déploiement, par approximation. La faire écrire sur le dashboard.
Failed deployment : une release suivie d'une issue « incident ».
Le jeu de données fictif prévu dans le plan n'est pas encore produit : sans lui, travailler sur les données de l'équipe et ne pas parler de tendance.
-->

---
layout: atelier
mode: Fais parler les chiffres
---

# Trois constats, trois leviers

| Constat | Levier | On saura que ça marche quand... |
|---|---|---|
| ... | ... | ... |

Puis présente-les à une autre équipe, qui cherche **une autre explication** à chaque constat.
