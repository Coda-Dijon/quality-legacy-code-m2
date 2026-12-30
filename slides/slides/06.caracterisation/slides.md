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

<div v-click class="pancarte mt-5">Reprends <Link to="pyramide">ta pyramide</Link>, côté « Cible » : à quel étage vas-tu écrire ?</div>

---
layout: atelier
solution: correction/module-6:src/JurassicCode.Tests/Characterization.cs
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
clicks: 3
---

# L'Approval Testing

<Approval :clic="$clicks" class="w-full max-h-[21rem]" />

<!--
Le même principe que la recette, mais c'est l'outil qui recopie la réponse, en entier.
Valider, ce n'est pas dire que le comportement est juste. C'est dire : voilà ce que le code fait aujourd'hui.
Aussi appelé Golden Master, ou snapshot testing côté front.
-->

---
class: code-long
---

# Tout le parc, en une assertion

```csharp
// Une ligne pour vérifier, zéro valeur attendue à écrire
[Fact]
public Task The_whole_park_on_opening_day()
{
    DataAccessLayer.Init(new Database());

    return Verify(new ParkService().GetAllZones());
}
```

<div class="grid grid-cols-2 gap-6 mt-4">
<div class="bloc rouge">

### Premier run : rouge

`Verify` écrit la réponse, **253 lignes**, dans un fichier `.received.txt`

</div>
<div v-click class="bloc">

### Tu la relis, puis tu valides

Renomme `.received` en `.verified`, et commite-le. Une surprise ? Au **registre**

</div>
</div>

<div v-click class="pancarte mt-3">Valider sans lire, c'est approuver les bugs sans le savoir</div>

<!--
Verify exige une version plus récente de xunit que celle du parc :
dotnet add package xunit --version 2.9.3
dotnet add package Verify.Xunit
Les fichiers .received sont déjà ignorés par Git.
Écrire ce test dans la classe existante tant que la base est statique.
-->

---
layout: avant-apres
---

# Validé, et pourtant il rougit encore

::avant::

```csharp
return Verify(park.GetAllZones());
```

```text
Name: Ornitho,
LastFed: DateTime_33   // validé
LastFed: DateTime_32   // run suivant
```

::apres::

```csharp
return Verify(park.GetAllZones())
    .ScrubMember("LastFed");
```

```text
Name: Ornitho,
LastFed: {Scrubbed}
```

::note::

Le parc s'ouvre avec des `DateTime.Now`. **Masque** ce qui change à chaque run : dates, identifiants, hasard. Et **seulement** ça : ce qui est masqué n'est plus testé.

<!--
Verify remplace déjà chaque date par un numéro, un par date différente. Deux dinosaures créés au même instant partagent leur numéro, et tout se décale d'un run à l'autre.
-->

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

---

# Et si ce test avait existé ce soir-là ?

```csharp
return Verify(park.GetDinosaursInZone("Paddock 9"));
```

<div v-click>

```diff
   {
     Name: Cera,
-    Species: Triceratops,
-    IsCarnivorous: false,
-    IsSick: true
+    IsCarnivorous: true,
+    IsSick: false
   }
```

</div>

<div v-click class="mt-4 text-lg">

Personne n'avait pensé à vérifier l'espèce. L'Approval Testing vérifie **tout**, même ce à quoi on n'a pas pensé.

</div>

<div v-click class="pancarte mt-4">Voulu, ou pas voulu ? Le diff pose la question avant la prod</div>

<!--
Sortie réelle : test validé sur la version d'avant le hotfix, puis relancé après.
-->
