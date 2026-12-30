---
routeAlias: module-7
layout: section
module: 7
image: illustrations/couture.svg
---

# Les seams dans le parc

Défaire les coutures, une par une.

---
layout: atelier
mode: Une expérience
---

# Deux classes de tests

1. Duplique ta classe de tests, change **seulement** son nom
2. Lance la suite **plusieurs fois**
3. Explique ce que tu vois

<!--
xUnit exécute les classes en parallèle, et toutes partagent DataAccessLayer._db.
Faire formuler l'explication par les étudiants avant de continuer.
-->

---

# Le coupable

<Vignette image="t-rex.webp" />

```csharp {all|3}
public static class DataAccessLayer
{
    public static Database _db;
    public static void Init(Database db) => _db = db;
    // ...
}
```

<v-clicks>

- **Un seul** parc, partagé par tous les tests
- Chacun peut effacer celui des autres
- Désactiver le parallélisme cache le problème, sans le **résoudre**

</v-clicks>

---

# La boîte à outils

| Technique | L'idée |
|---|---|
| **Subclass and Override** | remplacer une méthode, comme dans K1 |
| **Extract Interface** | dépendre d'un contrat plutôt que d'une classe |
| **Introduce Instance Delegator** | une méthode d'instance qui appelle la méthode statique |
| **Parameterize Constructor** | recevoir la dépendance, avec l'ancienne par défaut |

<div class="mt-4 text-sm">

Michael Feathers, *Working Effectively with Legacy Code*

</div>

---

# Reprendre la main

<div class="grid grid-cols-2 gap-8">

<div class="bloc rouge">

### Le tunnel

- Je change une ligne, trois endroits cassent
- Je répare, deux autres cassent
- Le soir : 40 fichiers modifiés, rien ne compile

</div>

<div v-click class="bloc">

### La méthode Mikado

- J'essaie, **pour apprendre** ce qui casse
- Je le note, puis j'**annule**
- Je recommence par ce qui bloquait

</div>

</div>

<div v-click class="pancarte mt-8">Le vrai résultat d'un essai, c'est la liste de ses impacts</div>

<!--
Le nom vient du jeu : on retire d'abord les baguettes que rien ne retient.
Référence : Ola Ellnestam et Daniel Brolund, « The Mikado Method ».
-->

---
clicks: 6
---

# La méthode Mikado

<div class="grid grid-cols-[1fr_32rem] gap-6 items-center">

<div>

1. Fixe un **but**
2. Essaie, **naïvement**
3. Note ce qui **bloque**
4. **Annule** tout
5. Recommence depuis un **prérequis**
6. Rien ne bloque ? **Commit**

</div>

<Mikado :clic="$clicks" class="w-full" />

</div>

<!--
Au clic : l'essai échoue, on note que le raptor est dans l'enclos. On essaie de le déplacer : deux nouveaux blocages.
Les feuilles d'abord, puis on remonte, et le but tombe tout seul.
Le graphe se lit de haut en bas, le travail se fait de bas en haut.
-->

---
layout: statement
---

# Annuler, ce n'est pas perdre son travail

Le code s'efface, le **graphe** reste

---
layout: atelier
solution: carnet/05-mikado.html
mode: Étape 5
enonce: 05-mikado.html
lien: remediation/05-mikado.md
---

# Ton graphe Mikado

Le but : **deux classes de tests en parallèle**.

1. Sur papier : quels fichiers vont casser ?
2. Un premier essai, à la main. **Note** les erreurs, puis annule
3. Continue avec l'agent, jusqu'aux **feuilles**
4. Compare le graphe avec ta prédiction

<div class="pancarte mt-4">À la fin : un graphe, et zéro ligne de code modifiée</div>

<!--
Annuler : git restore . pour les fichiers suivis. Les nouveaux fichiers se suppriment à part, après un git status.
Essai le plus fréquent : rendre _db non statique. Le compilateur s'arrête à la première erreur et cache le reste : essai trop gros.
Beaucoup oublient la console en VB.NET. Leur demander ce qu'ils ont lancé pour vérifier.
-->

---
layout: atelier
solution: correction/module-7:src/JurassicCode/Class1.cs
---

# Libère le parc

Suis ton graphe, **des feuilles vers le but** :

- par **petits pas**, chacun compilable
- tests de caractérisation **verts à chaque commit**
- en publiant **au moins une release** en chemin

<div class="pancarte mt-6">C'est fini quand deux classes de tests passent en parallèle</div>

<!--
Équipe bloquée : commencer par faire circuler une instance de Database dans une seule méthode.
Si un pas dépasse quelques minutes sans revenir au vert : annuler, et faire plus petit.
-->

---
layout: correction
---

# Ce que le parc a répondu

<div class="grid grid-cols-[1fr_33rem] gap-6 items-center">

<div class="text-base">

**Essai** : `ParkService` exige une base

```text
Program.cs:24  CS7036
Program.vb:7   BC30455
Tests.cs:13    CS7036
```

L'API, les tests, et une **console** que personne n'avait citée.

<div v-click class="pancarte mt-3">4 pas, tous livrables</div>

</div>

<Mikado exemple="parc" class="w-full" />

</div>

<!--
Page complète : carnet/05-mikado.html dans le carnet de référence.
Chaque pas a été rejoué : build vert, tests verts, console qui fonctionne. Après le pas 4, deux classes de tests passent en parallèle.
Le second constructeur garde l'ancien : c'est lui qui évite de casser l'API et la console.
-->

---
layout: avant-apres
---

# Garder l'ancien chemin ouvert

::avant::

```csharp
public ParkService()
{
    DataAccessLayer.Init();
    Init();
}

// partout dans la classe
DataAccessLayer._db.Zones
```

::apres::

```csharp
private readonly Database? _own;
private Database Db =>
    _own ?? DataAccessLayer._db;

public ParkService() { /* inchangé */ }

public ParkService(Database database) =>
    _own = database;

// partout dans la classe
Db.Zones
```

::note::

L'API et la console **ne changent pas**. Les tests, eux, apportent leur base.

<!--
C'est un Parameterize Constructor, avec un repli sur l'ancien chemin.
Piège : écrire `ParkService() : this(new Database())` a l'air plus propre, mais la console VB.NET appelle DataAccessLayer.Init juste après avoir créé le service. Elle remplirait alors un autre parc.
Les méthodes de DataAccessLayer reçoivent aussi la base en paramètre.
Vérifié avec trois classes de tests en parallèle.
-->

---
layout: avant-apres
---

# Chaque test a son parc

::avant::

```csharp
public ParkServiceTests()
{
    _parkService = new ParkService();
}

[Fact]
public void TestZoneToggle()
{
    // efface le parc des autres tests
    DataAccessLayer.Init(new Database());
    // ...
}
```

::apres::

```csharp
private readonly ParkService _park =
    new(new Database());

[Fact]
public void Lists_every_zone()
{
    _park.AddZone("Paddock 9", true);

    Assert.Single(_park.GetAllZones());
}
```

::note::

xUnit crée une instance de la classe **par test** : plus rien à partager.

---
layout: correction
---

# Ton plus petit pas

<Vignette image="illustrations/couture.svg" />

- Quel a été ton plus petit pas **utile** ?
- Combien de fois as-tu **annulé** ?
- Aurais-tu pu t'arrêter **au milieu**, et livrer ?

<div v-click class="pancarte mt-8">Un refactoring qu'on ne peut pas interrompre est un pari</div>
