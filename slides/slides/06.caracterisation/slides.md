---
routeAlias: module-6
layout: section
module: 6
image: illustrations/ambre.svg
---

# Les tests de caractérisation

Conserver le comportement tel quel, comme un moustique dans l'ambre.

---
layout: atelier
mode: Prédis, puis exécute
---

# Que renvoie cet appel ?

```csharp
parkService.AddZone("Paddock 9", true);
parkService.AddDinosaurToZone("Paddock 9", new Dinosaur
{
    Name = "Cera", Species = "Triceratops", IsCarnivorous = false, IsSick = true
});

var cera = parkService.GetDinosaursInZone("Paddock 9").Single();
```

1. **Écris** ta prédiction pour chaque propriété de `cera`
2. Exécute, et compare

<!--
Résultat : espèce absente, carnivore, en bonne santé. Laisser la surprise s'installer avant la slide suivante.
-->

---
layout: statement
---

# Décrire ce que le code **fait**

pas ce qu'il **devrait** faire

---

# La recette

<v-clicks>

1. Écris un test qui **appelle** le code
2. Attends un résultat **forcément faux**
3. Lance : l'échec te donne la **vraie** réponse
4. Recopie-la comme résultat attendu
5. **Casse** le code exprès : le test doit le voir

</v-clicks>

```csharp
Assert.Equal("???", cera.Species);
```

<div v-click class="pancarte mt-4">Quand la réponse est grosse : Approval Testing</div>

---

# À quelle hauteur poser le filet ?

| Niveau | Il protège | Il coûte |
|---|---|---|
| **API** | le contrat vu par le front, erreurs comprises | plus lent, moins précis |
| **Service** | les règles, dans le détail | lié à la structure actuelle |

<div v-click class="mt-6 text-lg">

Du legacy se tient souvent **par le haut** au début. On redescend la pyramide une fois le code repris en main.

</div>

---
layout: atelier
---

# Caractérise ta zone

1. L'IA propose des **cas**, surtout les cas tordus
2. **Toi**, tu vérifies que chaque test sait échouer
3. Chaque étrangeté entre dans le **registre des surprises**

| Comportement observé | Preuve | Décision |
|---|---|---|
| ... | test | conserver, corriger, ou demander |

<!--
Si besoin, relancer avec : un dinosaure inconnu, deux fois le même nom, une zone fermée, une zone inconnue, deux animaux de la même espèce.
Test qui échoue au hasard dès qu'on ajoute une classe : ne pas expliquer, dire de garder une seule classe pour l'instant. Le module 7 s'ouvre dessus.
-->

---
layout: avant-apres
---

# De l'idée fausse au test qui protège

::avant::

```csharp
// ce qu'on croyait
Assert.Equal("Triceratops", cera.Species);
Assert.False(cera.IsCarnivorous);
Assert.True(cera.IsSick);
```

::apres::

```csharp
// ce que le code fait
Assert.Null(cera.Species);
Assert.True(cera.IsCarnivorous);
Assert.False(cera.IsSick);
```

::note::

Ce test **décrit un bug**. Il reste vert jusqu'au jour où l'on décide de corriger.

---
layout: correction
---

# Bug, règle, ou accident ?

<Vignette image="calculs.webp" />

<v-clicks>

- Déplacer un dinosaure **inconnu** : « moved successfully »
- Deux **vélociraptors** ne peuvent pas cohabiter
- Un dinosaure peut **quitter** une zone fermée
- « T-Rex » est dangereux, « Tyrannosaurus Rex » **non**

</v-clicks>

<div v-click class="pancarte mt-8">Le code ne peut pas répondre. Demande à la direction</div>

<!--
Positions de la direction, à adapter :
- inconnu : c'est un bug, il faut un message clair
- deux raptors : ils vivent en meute, la règle est fausse
- quitter une zone fermée : voulu, c'est une évacuation
- les noms d'espèces : personne ne savait, il faut un nom officiel
-->

---
layout: atelier
mode: L'enquête
---

# Qui a fait disparaître l'espèce ?

`GetDinosaursInZone` n'a pas toujours été cassé.

```bash
git bisect start
git bisect bad HEAD
git bisect good <un commit où ça marchait>
```

1. **Quel commit** a introduit le bug ?
2. Quel problème son auteur voulait-il **résoudre** ?
3. Pourquoi **personne** ne l'a vu ?

<!--
Le projet de tests existe à partir du commit de Ian Malcolm du 24 mars : partir de là comme bon commit.
Le test de caractérisation doit être copié à chaque étape : le garder hors du suivi Git, dans un fichier à part.
Plus rapide : git log -S sur « CodeName = code ».
-->

---
layout: correction
---

# Un vendredi, 21 h 47

<Vignette image="illustrations/cloture.svg" />

```
Dennis Nedry   12 juin 2026
hotfix prod crash KeyNotFoundException, will clean later
```

<v-clicks>

- Il a fait taire le **symptôme**, un soir d'incident
- La **cause** a été corrigée cinq jours plus tard, par quelqu'un d'autre
- Les tests sont restés **verts** : aucun ne vérifiait l'espèce
- Le front a **contourné** le problème

</v-clicks>

<div v-click class="pancarte mt-6">Qu'est-ce qui aurait dû exister pour l'éviter ?</div>

<!--
Chercher les causes dans le système, pas chez Nedry : pas de revue, pas de test, pas de suivi du « will clean later ».
-->

---
layout: avant-apres
colonnes: false
---

# La ligne de trop

::avant::

```csharp
return zone.DinosaurCodes
    .Select(code => Database.Dinosaurs(_db)[code])
    .ToList();
```

::apres::

```csharp
return zone.DinosaurCodes
    .Select(code => new Entities.DinosaurEntity { CodeName = code })
    .ToList();
```

::note::

Plus d'exception... et plus d'espèce, plus de régime, plus d'état de santé.

<!--
Ici, « après » est la version de Nedry : la panne disparaît, les données aussi.
-->
