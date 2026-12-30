---
routeAlias: kata-2
layout: section
kata: 2
image: illustrations/cloture.svg
---

# La clôture de Nedry

Ajouter du code testé dans du code intestable.

---

# Une tempête arrive ce soir

La direction a deux demandes, pour **aujourd'hui** :

<div class="grid grid-cols-2 gap-8 mt-4">

<div class="bloc">

### La tension

« En cas de tempête, elle est doublée, sans jamais dépasser 12 000 volts. »

</div>

<div class="bloc rouge">

### La trace

« Chaque coupure demandée doit être tracée : qui, quelle clôture, à quelle heure. »

</div>

</div>

<div v-click class="mt-8 text-lg">

Le code de Nedry ne s'exécute **que sur l'île**. Et on n'a pas le temps de le refactorer.

</div>

---
class: code-long
---

# Le code de Nedry

```csharp
// D. Nedry - do not touch, it works
public void PowerUp(List<Fence> fences)
{
    for (int i = 0; i < fences.Count; i++)
    {
        int v = 0;
        if (fences[i].Damaged == false)
        {
            if (fences[i].Species == "T-Rex") { v = 10000; }
            else
            {
                if (fences[i].Species == "Velociraptor") { v = 7000; }
                else { v = 3000; }
            }
            if (DateTime.Now.Hour >= 20 || DateTime.Now.Hour < 6) { v = v + 500; }
        }
        else { Siren.Ring(fences[i].Name); }
        _grid.Apply(fences[i].Name, v);
    }
}
```

---

# Sprout et Wrap

<div class="grid grid-cols-2 gap-8">

<div v-click class="bloc">

### Sprout

<SproutWrap technique="sprout" class="h-24 my-2" />

Le nouveau code **pousse à côté**, testé. L'ancien l'appelle, en une ligne.

*Pour un calcul en plus.*

</div>

<div v-click class="bloc rouge">

### Wrap

<SproutWrap technique="wrap" class="h-24 my-2" />

Le nouveau code **enveloppe** l'ancien, et agit avant ou après.

*Pour un comportement en plus.*

</div>

</div>

<div v-click class="mt-8 text-lg">

Chacun existe en version **Method** et en version **Class**. Laquelle choisir ? C'est tout le kata.

</div>

---
layout: atelier
solution: correction/kata-2:katas/nedry-fence/NedryFence/StormProtection.cs
mode: En binôme, sans IA
enonce: K2, étapes 1 et 2
lien: katas/nedry-fence/README.md
---

# La tempête

1. Essaie de tester `PowerUp`. À **quel moment** ça explose ?
2. Fais naître la règle de la tempête **ailleurs**, en TDD, puis branche-la

<div class="pancarte mt-6">Dans le code de Nedry : une ligne, pas plus</div>

---
layout: correction
---

# Pourquoi une classe ?

<Vignette image="illustrations/cloture.svg" />

```csharp
public class FenceController
{
    private readonly PowerGrid _grid = PowerGrid.Connect(); // explose ici
```

- Impossible d'**instancier** la classe : une méthode de plus n'y serait pas testable
- Même une sous-classe de test exploserait

---
layout: avant-apres
colonnes: false
---

# Le Sprout et sa ligne de branchement

::avant::

```csharp
_grid.Apply(fences[i].Name, v);
```

::apres::

```csharp
_grid.Apply(fences[i].Name, _storm.Adjust(v, WeatherStation.IsStormy()));

// la classe neuve, entièrement testée
public class StormProtection
{
    private const int BreakerLimit = 12_000;

    public int Adjust(int volts, bool stormy) =>
        stormy ? Math.Min(volts * 2, BreakerLimit) : volts;
}
```

::note::

**Une ligne** touchée chez Nedry, et la règle se teste sans aucune clôture.

---
layout: atelier
solution: correction/kata-2:katas/nedry-fence/NedryFence/TracedShutdown.cs
mode: En binôme, sans IA
enonce: K2, étapes 3 à 6
lien: katas/nedry-fence/README.md
---

# La trace

3. Avec un **Wrap Method** : que peux-tu prouver ?
4. Avec un **Wrap Class** : et maintenant ?
5. Relis `ShutDown`, **ligne à ligne**
6. Complète le tableau des quatre techniques

---
layout: avant-apres
colonnes: false
---

# Envelopper, sans toucher

::avant::

```csharp
// dans ControlRoom
private readonly FenceController _fences = new FenceController();
```

::apres::

```csharp
public class TracedShutdown : IShutDownFences
{
    public void ShutDown(string fenceName, string operatorName)
    {
        _log.Record(fenceName, operatorName, _now());
        _fences.ShutDown(fenceName, operatorName);
    }
}

// dans ControlRoom
private readonly IShutDownFences _fences =
    new TracedShutdown(new FenceController(), new ShutdownLog(), () => DateTime.Now);
```

::note::

Un **décorateur** : dans un test, `_fences` devient un faux, et tout se prouve.

---
layout: correction
---

# Ah ah ah, you didn't say the magic word

```csharp {all|1-4}
if (operatorName == "whte_rbt.obj")
{
    foreach (var name in _grid.FenceNames()) { _grid.Apply(name, 0); }
}
else
{
    Siren.Ring(fenceName);
    _grid.Apply(fenceName, 0);
}
```

<div v-click class="mt-4 text-lg">

**Toutes** les clôtures tombent, et ton journal n'en mentionne **qu'une**.

</div>

<div v-click class="pancarte mt-4">Envelopper du code ne dispense pas de le comprendre</div>

---
layout: correction
---

# Laquelle, et à quel prix ?

| Technique | Quand | Ce qu'elle coûte |
|---|---|---|
| **Sprout Method** | un calcul, et la classe s'instancie | l'ancien code reste non testé |
| **Sprout Class** | un calcul, et elle ne s'instancie pas | un concept de plus |
| **Wrap Method** | avant ou après, pour tous les appelants | un enchaînement difficile à tester |
| **Wrap Class** | sans toucher à la classe | une interface, et un branchement |
