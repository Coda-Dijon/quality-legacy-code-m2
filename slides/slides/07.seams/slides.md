---
routeAlias: module-7
layout: section
module: 7
image: diplodocus.webp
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

# Garder l'ancien chemin ouvert

```csharp
public ParkService() : this(new Database()) { }

public ParkService(Database database)
{
    // ...
}
```

<v-clicks>

- Les appelants actuels **ne changent pas**
- Les tests reçoivent **leur** base
- On supprimera l'ancien constructeur **plus tard**, quand plus personne ne l'appelle

</v-clicks>

<!--
Extrait volontairement incomplet : c'est la direction, pas la solution. La console VB.NET et l'API appellent toujours le constructeur vide et DataAccessLayer.Init.
-->

---
layout: atelier
---

# Libère le parc

Sors de `DataAccessLayer` statique :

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

# Ton plus petit pas

- Quel a été ton plus petit pas **utile** ?
- Combien de fois as-tu **annulé** ?
- Aurais-tu pu t'arrêter **au milieu**, et livrer ?

<div v-click class="pancarte mt-8">Un refactoring qu'on ne peut pas interrompre est un pari</div>
