---
routeAlias: module-4
layout: section
module: 4
image: illustrations/ile.svg
---

# Discovery

Comprendre ce que fait le parc, avant de changer comment il le fait.

---
layout: atelier
mode: Sans ouvrir le code
---

# Chasse aux mots

Utilise l'application, et note **chaque mot métier** que tu rencontres.

- Que peut-on faire ici ?
- Quels mots désignent la **même chose** ?
- Quelle règle devines-tu ?

---

# Le code ne dit pas tout

<Vignette image="illustrations/ile.svg" />

<v-clicks>

- S'il est legacy, il s'est souvent **éloigné du métier**
- L'écran est plus proche des mots des **utilisateurs**
- Le code dit **ce qui se passe**, jamais si c'est **voulu**

</v-clicks>

<div v-click class="pancarte mt-8">La dette est souvent dans la conception, pas dans le style</div>

---

# Trois outils du DDD pour explorer

<div class="grid grid-cols-3 gap-5">

<div v-click class="bloc">

### Langage ubiquitaire

**Un mot, un sens**, partagé du métier jusqu'au code.

</div>

<div v-click class="bloc">

### Sous-domaine

Une **partie du métier**. Laquelle fait la valeur du parc ?

</div>

<div v-click class="bloc">

### Bounded context

La **frontière** où un modèle et ses mots restent cohérents.

</div>

</div>

<div v-click class="mt-8 text-lg">

« Zone » veut-il dire la même chose pour le soigneur, la sécurité et la billetterie ?

</div>

---

# Deux discoveries

<div class="grid grid-cols-2 gap-8">

<div class="bloc">

### Fonctionnelle

- Les fonctionnalités, des simples aux complexes
- Les parcours utilisateur
- Le vocabulaire, au front **et** au back

</div>

<div class="bloc nuit">

### Technique

- L'architecture réelle, pas celle du schéma
- Les dépendances critiques
- La **profondeur d'adhérence** : si on retire cette brique, qu'est-ce qui tombe ?

</div>

</div>

<div class="mt-6 text-sm">

D'après [Notre IA et nous contre le legacy](https://youtu.be/dE_y8bVsNLc), Benjamin Lacroix et Jordan Nourry, Touraine Tech

</div>

---

# L'IA, guide de brousse

<div class="grid grid-cols-2 gap-8">

<div class="bloc">

### Elle est forte pour

- lire vite beaucoup de code
- suivre un nom à travers les couches
- dessiner un flux

</div>

<div class="bloc rouge">

### Elle ne sait pas

- si un comportement est voulu
- ce que l'équipe a oublié
- dire qu'elle n'est pas sûre

</div>

</div>

<div v-click class="pancarte mt-8">Une affirmation retenue = une preuve : fichier et ligne, test, ou parcours dans l'application</div>

---
class: tableau-dense
---

# Le carnet de reprise

| | Étape | La question | Rendu en HTML |
|---|---|---|---|
| 1 | Discovery fonctionnelle | que fait le produit ? | fonctionnalités, parcours, glossaire |
| 2 | Event Storming | où sont les frontières ? | événements, bounded contexts |
| 3 | Discovery technique | de quoi dépend-il ? | C4, profondeur d'adhérence |
| 4 | Stratégie | par quel chemin passer ? | options, décision |
| 5 | Graphe Mikado | qu'est-ce qui casse ? | prérequis, ordre des pas |
| 6 | Backlog | dans quel ordre livrer ? | trois versions |
| 7 | Plan | quand est-ce fini ? | tâches, critères |
| 8 | Vérification | répond-il pareil ? | mesures du double run |
| 9 | Kaizen | que change-t-on ? | une amélioration |

<div class="pancarte mt-3">Chaque étape produit une page que toute l'équipe peut lire</div>

<!--
Ici, on joue les étapes 1 à 3. L'étape 5 arrive avec les seams, les autres avec le Strangler.
Le guide étudiant est dans le dossier remediation : une fiche par étape, avec le prompt et la vérification.
-->

---

# Le même geste à chaque étape

<Pipeline etapes="Prédis, Lance, Lis, Vérifie, Corrige" />

<div class="grid grid-cols-3 gap-5 mt-6">

<div class="bloc">

### Prouvé

fichier et ligne, test, ou parcours dans l'application

</div>

<div v-click class="bloc">

### Supposé

une déduction, avec un moyen de la confirmer

</div>

<div v-click class="bloc rouge">

### À demander

seul le métier peut répondre

</div>

</div>

<div v-click class="pancarte mt-6">Une page que personne n'a relue ne passe pas à l'étape suivante</div>

---
layout: atelier
solution: carnet/01-produit.html
mode: Étape 1
enonce: 01-produit.html
lien: remediation/01-produit.md
---

# Que fait le parc ?

1. **Prédis** : cinq fonctionnalités, avant de lancer l'agent
2. Fais produire la page : fonctionnalités, parcours **« déplacer »**, glossaire
3. Vérifie **trois affirmations**, et note le résultat dans ton journal
4. Corrige la page, puis fais un commit

<!--
Cartes de prompt : « Gather Product Insights », « Explain the Architecture », « Detail a Flow ».
Demander si le nombre de visiteurs affiché est réel : il est tiré au hasard. Beaucoup de pages le présenteront comme une fonctionnalité.
Pour aller plus vite : une moitié de l'équipe joue l'étape 1, l'autre l'étape 3, puis chacune relit la page de l'autre.
-->

---
clicks: 3
---

# Raconter le métier dans le temps

<EventStorming exemple="visite" :clic="$clicks" class="mt-4" />

<div class="grid grid-cols-3 gap-5 mt-5 text-base">

<div v-click="1"><b>Le temps</b> va de gauche à droite. Les doublons fusionnent.</div>

<div v-click="2"><b>Un pivot</b> : après lui, on ne peut plus faire la même chose.</div>

<div v-click="3"><b>Un bounded context</b> : en pointillés, avec un nom.</div>

</div>

<!--
Au départ, tout est en vrac, c'est voulu : chacun colle ses événements sans discuter.
Clic 1 : on impose la frise. « Place réservée » et « Billet acheté », c'est le même fait ? La discussion construit le langage commun.
Clic 2 : les pivots. Un visiteur entré ne peut plus être remboursé, une visite terminée laisse place à la boutique.
Clic 3 : les frontières se lisent sur l'histoire. On ne range jamais les post-its par contexte dès le début.
Notation d'Alberto Brandolini, « Introducing EventStorming ».
-->

---

# Zoomer sur un process

<EventStorming exemple="grammaire" class="mt-6" />

<div class="mt-6 text-lg">

Une **personne** regarde des informations, demande quelque chose, une **règle** décide, et un **fait** se produit.

</div>

<div v-click class="pancarte mt-5">Toujours de gauche à droite</div>

---
layout: atelier
solution: carnet/02-event-storming.html
mode: Étape 2, avec la direction du parc
enonce: 02-event-storming.html
lien: remediation/02-event-storming.md
---

# Mini Event Storming

Un seul parcours : **placer et déplacer un dinosaure**.

1. Sans l'agent : tes **événements** au passé, puis dans l'ordre
2. L'agent complète la **frise** : acteurs, hotspots, événements absents
3. **Historise** ce premier jet, puis corrige-le avec la direction
4. Marque les événements **pivots**, et entoure les **bounded contexts** en pointillés

<div class="pancarte mt-6">La direction est dans la salle : interroge-la</div>

<!--
Jouer la direction. Répondre aux questions posées, ne rien révéler de soi-même.
Si personne ne demande « deux raptors peuvent-ils vivre ensemble ? », le noter : la question reviendra au module 6.
-->

---
layout: correction
---

# Un parc, plusieurs langues

| Le métier dit | Le code dit aussi |
|---|---|
| Nom | `Name`, `CodeName` |
| Carnivore | `IsCarnivorous`, et son contraire `IsVegan` |
| Zone ouverte | `IsOpen`, `AccessStatus` |
| Tyrannosaure | `T-Rex`, `Tyrannosaurus Rex` |

<div v-click class="pancarte mt-6">Et si deux noms ne donnaient pas le même résultat ?</div>

<!--
Faire essayer le vérificateur de compatibilité avec « T-Rex » puis « Tyrannosaurus Rex » face à un Triceratops : la réponse change.
-->

---
layout: correction
---

# Deux noms, deux réponses

<div class="grid grid-cols-2 gap-7">

<div>

<Ecran image="ecran-compat-a.webp" url="localhost:3000/compatibility" />

« T-Rex » et Triceratops : **incompatibles**

</div>

<div v-click>

<Ecran image="ecran-compat-b.webp" url="localhost:3000/compatibility" />

« Tyrannosaurus Rex » et Triceratops : **compatibles**

</div>

</div>

---
layout: correction
clicks: 4
---

# L'histoire du parc

<EventStorming exemple="parc" :clic="$clicks" />

<!--
Clics : 1 les acteurs, 2 les hotspots et l'événement absent du code, 3 les pivots, 4 les bounded contexts.
Pivot « Zone ouverte » : avant, aucun dinosaure ne peut arriver. Pivot « Dinosaure déplacé » : après, on ne peut plus refuser, seulement réagir.
« Cohabitation refusée » n'existe pas : c'est la demande de la direction, et la frise montre sa place, juste avant le pivot.
Population revient deux fois : elle demande, Cohabitation répond, puis elle agit. Un autre découpage est recevable, s'il est argumenté.
-->

---
layout: correction
---

# Le process « déplacer »

<Ecran image="carnet-event-storming.webp" url="carnet/02-event-storming.html" lien="carnet/02-event-storming.html" class="w-[43rem]" />

<div v-click class="pancarte mt-4">La règle demandée a déjà sa place, juste avant le pivot</div>

<!--
Cliquer sur l'image pour ouvrir la page complète. Elle donne accès à l'historique : la version 1, sans axe du temps, y est gardée avec la raison du changement.
La version 1 fait un bon exercice : demander ce qui cloche avant de le dire.
-->

---
layout: atelier
solution: carnet/03-technique.html
mode: Étape 3
enonce: 03-technique.html
lien: remediation/03-technique.md
---

# De quoi le parc dépend-il ?

1. **Prédis** : quelle dépendance serait la plus dure à retirer ?
2. Fais produire la page : C4, dépendances, **profondeur d'adhérence**
3. **Relance** une des commandes de comptage
4. Retire une dépendance « inutilisée », lance le build, puis annule

<!--
Confluent.Kafka et Polly ne sont utilisés nulle part en C#, axios nulle part dans le front : l'agent inventera peut-être un usage.
La plus profonde n'est pas une bibliothèque : c'est DataAccessLayer, 16 accès directs dans Class1.cs.
-->

---
layout: correction
routeAlias: composants
---

# À l'intérieur de l'API

<C4 niveau="composants" class="w-full max-h-[22rem]" />

<!--
En rouge, ce qui rendra les tests difficiles : un accès statique, et un service qui passe à côté pour lire _db directement.
Comparer avec le schéma produit par les agents.
WeatherForecastController existe aussi : un reste du modèle de projet, sans aucun lien avec le parc.
-->
