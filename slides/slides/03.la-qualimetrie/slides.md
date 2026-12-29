---
routeAlias: module-3
layout: section
module: 3
image: calculs.webp
---

# La qualimétrie

Photographier l'existant, avec des chiffres.

---
layout: atelier
mode: Fais tes jeux
---

# Avant de mesurer, parie

Sur un post-it, sans ouvrir d'outil :

- la **couverture** des tests du parc
- le nombre de **bugs** que tu penses y trouver
- le **pire fichier**

---

# Deux façons d'observer

<div class="grid grid-cols-2 gap-8">

<div v-click class="bloc">

### Analyse statique

Lit le code **sans l'exécuter**.

- Linter, compilateur
- SonarCloud
- CodeScene, qui lit aussi l'**historique Git**

</div>

<div v-click class="bloc rouge">

### Analyse dynamique

Observe le code **pendant** qu'il s'exécute.

- Couverture
- Mutation testing
- Mesures en production

</div>

</div>

---

# Chaque outil a son angle mort

| Outil | Il voit | Il ne voit pas |
|---|---|---|
| **Linter** | le style, les erreurs fréquentes | l'intention |
| **SonarCloud** | bugs probables, duplications, failles connues | si la règle métier est juste |
| **Couverture** | le code jamais exécuté | le code exécuté mais **jamais vérifié** |
| **CodeScene** | où le code change, et qui le connaît | pourquoi il change |

---
layout: atelier
---

# La photo de départ

1. Ajoute la **couverture** à ton pipeline
2. Branche **SonarCloud** et **CodeScene** sur ton dépôt
3. Demande un **audit de qualité** à ton agent
4. Compare : sur quoi sont-ils d'accord ? Qui a raison sinon ?

<div class="pancarte mt-6">Pas de preuve, pas d'affirmation : fichier, ligne, ou test</div>

<!--
Couverture : ajouter coverlet.collector au projet de tests.
Cartes de prompt utiles : « Rate Code Quality » et « Make Some Cleanup ».
Repérer une affirmation fausse de l'IA et la garder pour le débrief.
-->

---
layout: correction
---

# Alors, ces paris ?

<div class="grid grid-cols-2 gap-10 items-center">

<div>

<div class="text-8xl font-bold">89 %</div>

de lignes couvertes dans le projet `JurassicCode`

</div>

<div v-click>

### Et pourtant

- **3** tests seulement
- Des **bugs** que tu vas découvrir
- **26** vulnérabilités npm, dont 3 critiques

</div>

</div>

<div v-click class="pancarte mt-8">Une bonne couverture ne prouve pas que les tests sont bons</div>

<!--
89 % des lignes, 78 % des branches, au moment de la préparation du cours.
Le nombre de vulnérabilités bouge avec le temps : relancer npm audit avant la séance.
-->

---
layout: avant-apres
---

# La même couverture, pas la même valeur

::avant::

```csharp
// exécute le code, ne vérifie rien
[Fact]
public void TestCompatibility()
{
    var park = new ParkService();

    park.CanSpeciesCoexist(
        "T-Rex", "Velociraptor");
}
```

::apres::

```csharp
// exécute le code, et vérifie
[Fact]
public void Keeps_a_T_Rex_away_from_raptors()
{
    var park = new ParkService();

    Assert.False(park.CanSpeciesCoexist(
        "T-Rex", "Velociraptor"));
}
```

::note::

Les deux exécutent **les mêmes lignes**. Un seul peut échouer.

<!--
Exemple écrit pour le cours : le premier test ne vient pas du parc.
-->

---

# Quality gate : viser le nouveau code

<div class="grid grid-cols-2 gap-8">

<div v-click class="bloc rouge">

### Sur tout le code

Rouge dès le premier jour, rouge dans un an.

Tout le monde apprend à **l'ignorer**.

</div>

<div v-click class="bloc">

### Sur le nouveau code

Atteignable dès maintenant.

Ce qu'on touche **s'améliore**, le reste attend.

</div>

</div>

<div v-click class="pancarte mt-8">Un gate toujours rouge ne protège rien</div>

---
layout: atelier
---

# Ta version 0 du dashboard

1. Active le **quality gate** sur le nouveau code
2. Choisis **cinq indicateurs**, pas un de plus
3. Affiche-les au même endroit, avec la date

Pour chacun, complète la phrase :

<div class="pancarte mt-4">« Si ce chiffre change, alors on décide de... »</div>

<!--
Un indicateur sans décision associée est retiré.
-->

---
layout: correction
---

# La moyenne rassure

<Ecran image="codescene-sante.webp" url="codescene.io" lien="https://codescene.io/projects/89864" class="w-[42rem]" />

<div v-click class="mt-5 text-lg">

**9,5** en moyenne, **8,7** sur les fichiers que l'on modifie le plus. Lequel de ces deux chiffres vas-tu rencontrer au travail ?

</div>

<!--
« Insufficient data » : CodeScene demande plus d'historique pour prioriser la dette. Un outil qui dit qu'il ne sait pas est plutôt fiable.
Ne pas encore dévoiler quel fichier : c'est la question du module « Où attaquer ? ».
-->
