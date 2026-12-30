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
solution: correction/module-3:.github/workflows/ci.yml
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
layout: atelier
mode: En binôme
lien: src/JurassicCode.Tests/Tests.cs
enonce: Tests.cs
routeAlias: pyramide
---

# Définis la pyramide de tests

1. Ouvre [La pyramide de tests](https://ythirion.github.io/outils-du-bouchonnois/pyramide/), puis **Saisir mes chiffres**
2. **Mon architecture** : dessine le front, l'API et la base
3. Pour chaque test : par où **entre**-t-il ? Que **traverse**-t-il ?
4. Remplis chaque étage : nombre de tests et temps

```bash
dotnet test JurassicCode.Tests --logger "console;verbosity=detailed"
```

<div class="pancarte mt-3">Un étage vide se garde aussi : c'est une information</div>

<!--
La commande se lance depuis src, et donne le temps de chaque test.
Dans l'outil, le « ? » à côté de chaque type ouvre la définition de Martin Fowler. Les laisser se mettre d'accord avec elle, sans trancher à leur place.
Faire garder le lien (bouton « Copier le lien ») : la pyramide ressert au module 6 et à la restitution.
-->

---
layout: correction
---

# Une pyramide ? Un seul étage

<a href="https://ythirion.github.io/outils-du-bouchonnois/pyramide/#p=WzIsIkp1cmFzc2ljIENvZGUiLFtbIkVuZC1Uby1FbmQgVGVzdHMiLDMsMCwwLCIiLCIxMTExMSJdLFsiQnJvYWQgSW50ZWdyYXRpb24gVGVzdHMiLDIsMCwwLCIiLCIwMTExMSJdLFsiTmFycm93IEludGVncmF0aW9uIFRlc3RzIiwxLDAsMCwiIiwiMTIyMjAiXSxbIlVuaXQgVGVzdHMiLDAsMywwLjAzNywibGVzIHRlc3RzIHNldWxzIiwiMDAxMTEiXV0sW1siRW5kLVRvLUVuZCBUZXN0cyIsMywwLDAsIiIsIjExMTExIl0sWyJCcm9hZCBJbnRlZ3JhdGlvbiBUZXN0cyIsMiwwLDAsIiIsIjAxMTExIl0sWyJOYXJyb3cgSW50ZWdyYXRpb24gVGVzdHMiLDEsMCwwLCIiLCIxMjIyMCJdLFsiVW5pdCBUZXN0cyIsMCwwLDAsIiIsIjAwMTAwIl1dLFswLFtbIkZyb250IFJlYWN0IiwwLFsxXSwtMV0sWyJBUEkiLDEsWzJdLDBdLFsiQmFzZSBlbiBtw6ltb2lyZSIsNCxbXSwtMV1dXV0" target="_blank" title="Ouvrir dans l'outil" class="block w-fit mx-auto !border-0"><img src="/pyramide-parc.svg" alt="Pyramide du parc : 3 Unit Tests, et aucun test aux trois étages au-dessus" class="h-[20.5rem]" /></a>

<!--
L'image est cliquable : elle ouvre la pyramide dans l'outil.
Temps mesurés à la préparation du cours, 37 ms en tout. Ils changent d'une machine à l'autre.
-->

---
layout: correction
---

# Unitaires, vraiment ?

<div class="grid grid-cols-2 gap-6">

<div v-click class="bloc">

### Oui

- Ni vraie base, ni réseau, ni fichier
- Quelques **millisecondes**

</div>

<div v-click class="bloc rouge">

### Mais...

- Ils traversent le métier **et** l'accès aux données
- Ils partagent une base **statique**

</div>

</div>

<div v-click class="mt-6 text-lg">

Et personne ne teste l'**API**, ni le **front**. Un choix, ou un oubli ?

</div>

<div v-click class="pancarte mt-5">89 % de couverture, avec un seul étage</div>

<!--
Le nom de l'étage compte moins que l'accord dans l'équipe. Un binôme qui a choisi Narrow Integration peut avoir raison, s'il sait dire pourquoi.
La base statique revient au module 7 : c'est elle qui empêche les tests de tourner en parallèle.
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
solution: carnet/photo-de-depart.html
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
