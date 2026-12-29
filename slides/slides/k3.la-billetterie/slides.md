---
routeAlias: kata-3
layout: section
kata: 3
image: logo-carre.webp
---

# La billetterie

Prouver que le remplaçant répond pareil.

---

# Les guichets restent ouverts

- Le calcul des tarifs est **illisible**, il faut le remplacer
- La billetterie vend **toute la journée**
- Une erreur de prix se voit **tout de suite**

<div v-click class="mt-8 text-xl">

L'ancien code s'exécute très bien. Alors, où est le **risque** ?

</div>

---

# Le Strangler

<Etranglement class="w-full mt-4" />

<div v-click class="pancarte mt-2">À chaque temps, on peut s'arrêter, ou revenir en arrière</div>

---
layout: atelier
mode: En binôme, sans IA
enonce: K3, étapes 1 à 4
lien: katas/ticket-office/README.md
---

# Remplace le calcul

1. Compare avec K1 et K2
2. Pose la **façade**
3. Écris le nouveau calcul, à partir de la **brochure**
4. Lance le **double run** sur toutes les visites possibles

<div class="pancarte mt-6">Tes tests sont verts. Tu bascules ?</div>

---
layout: correction
---

# Combien d'écarts ?

<div class="grid grid-cols-3 gap-6 text-center">

<div class="bloc">
<div class="text-5xl font-bold">42 000</div>
visites comparées
</div>

<div v-click class="bloc rouge">
<div class="text-5xl font-bold">4 128</div>
différences
</div>

<div v-click class="bloc nuit">
<div class="text-5xl font-bold">2</div>
causes
</div>

</div>

<v-clicks class="mt-8">

- Les groupes d'**exactement 10** personnes
- Les **résidents**, le mercredi

</v-clicks>

<div v-click class="pancarte mt-6">Bug, ou règle oubliée ? Demande à la direction</div>

<!--
Réponses de la direction :
- groupes de 10 : une erreur, personne n'avait remarqué
- résidents le mercredi : un accord signé avec les habitants de l'île, la brochure l'a oublié
-->

---
layout: atelier
mode: En binôme, sans IA
enonce: K3, étapes 5 et 6
lien: katas/ticket-office/README.md
---

# Décide, bascule, corrige

5. Rends le double run **vert**
6. Bascule, **puis** corrige le bug, en deux commits

<div v-click class="pancarte mt-6">Pourquoi reproduire un bug que l'on connaît ?</div>

<!--
Pour ne pas mélanger deux changements : si un prix bouge pendant la bascule, on doit savoir que c'est une erreur de migration.
Étape 7 en bonus pour les plus rapides.
-->

---
layout: atelier
mode: Et dans le parc ?
---

# Calculer deux fois, déplacer deux fois

Calculer deux fois un prix ne change rien.

- Que se passe-t-il si tu **déplaces** deux fois un dinosaure ?
- Que faudrait-il comparer, et sur **quelles données** ?

<!--
Il faut deux copies de l'état, une par version, et comparer les états obtenus. C'est possible seulement si le module 7 a sorti la base du statique.
-->
