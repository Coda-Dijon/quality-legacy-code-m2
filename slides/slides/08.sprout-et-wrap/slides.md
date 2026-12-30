---
routeAlias: module-8
layout: section
module: 8
image: raptor.webp
---

# Sprout et Wrap dans le parc

Il est temps de livrer.

---
layout: statement
---

# « Plus aucun dinosaure dans une zone où il ne peut pas cohabiter avec les occupants. »

Tu te souviens ? Où écrirais-tu cette règle, maintenant ?

---

# Avant de coder

<Vignette image="calculs.webp" />

<v-clicks>

- **Quelle règle**, exactement ? Celle de `CanSpeciesCoexist` a surpris tout le monde
- **Quels noms** d'espèces acceptes-tu ?
- Que faire des zones **déjà** en infraction ?
- Quel **message** reçoit l'utilisateur ?

</v-clicks>

<div v-click class="pancarte mt-8">Prépare tes questions, la direction t'écoute</div>

---

# Un concept qui manquait

<Vignette image="raptor.webp" />

```csharp
bool CanSpeciesCoexist(string species1, string species2)
```

<v-clicks>

- `string` accepte `"T-Rex"`, `"t-rex"`, `"Tyrannosaurus Rex"`, `""` et `"Nedry"`
- Un **Value Object** `Species` n'accepte que ce qui existe dans le métier
- La règle de cohabitation a enfin un **endroit** où vivre

</v-clicks>

---
layout: atelier
solution: correction/module-8:src/JurassicCode/Cohabitation.cs
---

# Livre la fonctionnalité

1. **Sprout** : la règle naît en TDD, dans une classe neuve
2. **Branche-la** à l'ajout et au déplacement
3. **Wrap** : trace chaque déplacement, sans modifier `MoveDinosaur`
4. Lance l'application, **pour de vrai**
5. Publie la release

<!--
L'étape 4 compte : une fois la règle branchée, l'API ne démarre plus, car les données initiales violent la règle.
Ne pas prévenir. Si une équipe ne lance que ses tests, demander : « tu l'as vue tourner ? »
-->

---
layout: avant-apres
---

# Du score mystère à la règle du métier

::avant::

```csharp
int compatibilityScore = 0;
if (species1 == "T-Rex"
    || species2 == "T-Rex")
{
    compatibilityScore -= 10;
}
if (species1 == "Velociraptor"
    || species2 == "Velociraptor")
{
    compatibilityScore -= 5;
}
// ...
return compatibilityScore >= 0;
```

::apres::

```csharp
bool AreSafe(Species a, Species b)
{
    if (a == TRex || b == TRex)
        return false;
    if (a == b) return true;
    if (a == Velociraptor || b == Velociraptor)
        return a == Triceratops
            || b == Triceratops;

    return true;
}
```

::note::

Même réponse que le score, sauf pour **deux vélociraptors** : la direction a tranché.

<!--
Une solution possible, dans une classe Cohabitation. Les constantes sont préfixées par Species dans le vrai code.
Comparée à l'ancienne règle sur cinq espèces, toutes les paires : seule la paire de vélociraptors change.
-->

---
layout: avant-apres
colonnes: false
---

# Une espèce n'est pas une chaîne

::avant::

```csharp
bool CanSpeciesCoexist(string species1, string species2)
```

::apres::

```csharp
public record Species
{
    public string Name { get; }
    private Species(string name) => Name = name;

    public static Species Of(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A species needs a name.");
        return name == "T-Rex" ? TRex : new Species(name);
    }
}
```

::note::

`Species.Of("T-Rex")` et `Species.Of("Tyrannosaurus Rex")` sont enfin **la même espèce**.

---
layout: avant-apres
colonnes: false
---

# Le branchement, et la trace

::avant::

```csharp
DataAccessLayer.SaveDinosaur(zoneName, dinosaurEntity);
```

::apres::

```csharp
EnsureCohabitation(zone, dinosaur.Species);          // Sprout
DataAccessLayer.SaveDinosaur(zoneName, dinosaurEntity);

// Wrap : TracedParkService implémente IParkService et reçoit le vrai service
public void MoveDinosaur(string fromZoneName, string toZoneName, string dinosaurName)
{
    park.MoveDinosaur(fromZoneName, toZoneName, dinosaurName);
    trace($"{dinosaurName}: {fromZoneName} -> {toZoneName}");
}
```

::note::

Ici, on trace **après** : un déplacement refusé n'a pas eu lieu.

<!--
Extrait simplifié : dans ParkService, la zone vient de la boucle.
Dans K2, on traçait avant, car c'est la demande de coupure qui comptait.
La même vérification est à brancher dans le déplacement.
-->

---
layout: correction
---

# Le parc ne démarre plus

<Vignette image="meteore.webp" />

```
Unhandled exception. System.Exception: Species cannot coexist.
   at JurassicCode.ParkService.AddDinosaurToZone(...)
   at JurassicCode.ParkService.Init()
   at JurassicCode.ParkService..ctor()
```

<v-clicks>

- Les **données existantes** ne respectent pas la nouvelle règle
- Chez un client, ce serait la base de **production**

</v-clicks>

<div v-click class="pancarte mt-5">Corriger les données, tolérer l'existant, ou refuser de démarrer ?</div>

<!--
Le message dépend de l'implémentation de l'équipe.
Faire trancher la direction. Tolérer l'existant et n'appliquer la règle qu'aux nouveaux mouvements est souvent le plus prudent.
-->

---
layout: atelier
mode: Retour vers le passé
---

# Rouvre ta branche jetable

Compare avec ce que l'IA avait livré en un prompt :

- Est-ce que l'application **démarrait** ?
- Qu'avait-elle **modifié** sans le dire ?
- Quelle version saurais-tu **défendre** en revue ?
