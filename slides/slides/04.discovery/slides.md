---
routeAlias: module-4
layout: section
module: 4
image: hautes-herbes.webp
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
layout: atelier
---

# Explore avec ton agent

1. Les **fonctionnalités** et les parcours
2. Le flux complet de **« déplacer un dinosaure »**, de l'écran aux données
3. Les **dépendances** du projet : lesquelles servent vraiment ?

Vérifie **trois affirmations** de l'agent, et note le résultat dans ton journal.

<!--
Cartes de prompt : « Gather Product Insights », « Explain the Architecture », « Detail a Flow ».
Confluent.Kafka et Polly ne sont utilisés nulle part dans le code C# : l'agent inventera peut-être un usage.
-->

---
layout: atelier
mode: Avec la direction du parc
---

# Mini Event Storming

Un seul parcours : **placer et déplacer un dinosaure**.

1. Les **événements**, au passé : « Dinosaure déplacé »
2. Dans l'ordre, sur une ligne
3. Les **règles** qui autorisent ou interdisent
4. Les **questions** pour la direction, en rouge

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
