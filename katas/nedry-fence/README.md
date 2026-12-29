# K2 - La clôture de Nedry

## Contexte
Dennis Nedry a quitté le parc. Il laisse [`FenceController`](NedryFence/FenceController.cs), qui alimente toutes les clôtures électriques. Impossible de l'exécuter hors de l'île, et une tempête arrive ce soir.

La direction a deux demandes, **pour aujourd'hui** :
1. *"En cas de tempête, la tension est doublée, sans jamais dépasser 12 000 volts : au-delà, les disjoncteurs sautent."*
2. *"Chaque coupure demandée doit être tracée : qui, quelle clôture, à quelle heure."*

**Objectif** : livrer les deux demandes avec du code testé, en touchant le moins possible à celui de Nedry.

## Les règles
- En binôme, sans IA
- Un commit par étape
- Tout code **nouveau** naît en TDD
- Dans `FenceController`, seuls les refactorings automatisés et les branchements d'une ligne sont autorisés
- Le dossier `Hardware` ne se modifie pas

Dans K1, on ne touchait jamais au code non couvert. Ici, on accepte d'y ajouter **une ligne**, parce que tout le reste est testé ailleurs. C'est un compromis : discutez-le.

```bash
cd katas/nedry-fence
dotnet test
```

La solution de chaque étape est repliée. Ne l'ouvrez qu'après avoir essayé.

## Étape 1 : lire, puis essayer de tester
- Écrivez un test naïf de `PowerUp`. Que se passe-t-il, et à quel moment ?
- Quelles sont toutes les dépendances qui vous échappent ?

<details>
<summary>Solution</summary>

```csharp
[Fact]
public void Powers_up() =>
    new FenceController().PowerUp([new Fence { Name = "Paddock 9", Species = "T-Rex" }]);
```

Le test échoue **dès le constructeur**, avec `NotOnTheIslandException`. Une sous-classe de test, comme dans K1, n'y changerait rien : l'initialisation du champ `_grid` s'exécute quand même.

Les dépendances cachées : `PowerGrid.Connect()`, `Siren.Ring()` et `DateTime.Now`.
</details>

## Étape 2 : la tempête, avec un Sprout
Un **Sprout Method** ajouterait une méthode dans `FenceController`. Pourriez-vous la tester ?

Faites naître la règle ailleurs, puis branchez-la. La météo est donnée par `WeatherStation.IsStormy()`.

<details>
<summary>Solution</summary>

`FenceController` ne s'instancie pas dans un test, donc une nouvelle méthode d'instance ne se testerait pas non plus. On passe au **Sprout Class** :

```csharp
public class StormProtection
{
    private const int BreakerLimit = 12_000;

    public int Adjust(int volts, bool stormy) =>
        stormy ? Math.Min(volts * 2, BreakerLimit) : volts;
}
```

```csharp
public class StormProtectionTest
{
    private readonly StormProtection _storm = new();

    [Fact]
    public void Keeps_the_voltage_in_calm_weather() => Assert.Equal(7000, _storm.Adjust(7000, stormy: false));

    [Fact]
    public void Doubles_the_voltage_during_a_storm() => Assert.Equal(6000, _storm.Adjust(3000, stormy: true));

    [Fact]
    public void Never_exceeds_the_breaker_limit() => Assert.Equal(12000, _storm.Adjust(7000, stormy: true));

    [Fact]
    public void Never_powers_a_damaged_fence() => Assert.Equal(0, _storm.Adjust(0, stormy: true));
}
```

Le branchement dans `FenceController` :

```csharp
private readonly StormProtection _storm = new StormProtection();
```

```csharp
_grid.Apply(fences[i].Name, _storm.Adjust(v, WeatherStation.IsStormy()));
```
</details>

## Étape 3 : la trace, avec un Wrap Method
Les appelants de `ShutDown` ne doivent pas changer. Renommez la méthode existante, puis créez une nouvelle méthode `ShutDown` qui l'enveloppe.

Le format attendu : `1993-06-11 21:30 Arnold shut down Paddock 9`

<details>
<summary>Solution</summary>

Le journal naît en TDD :

```csharp
public class ShutdownLog
{
    private readonly List<string> _entries = [];

    public IReadOnlyList<string> Entries => _entries;

    public void Record(string fenceName, string operatorName, DateTime at) =>
        _entries.Add($"{at:yyyy-MM-dd HH:mm} {operatorName} shut down {fenceName}");
}
```

Dans `FenceController`, l'ancienne méthode devient `private void CutPower(...)`, et :

```csharp
private readonly ShutdownLog _log = new ShutdownLog();

public void ShutDown(string fenceName, string operatorName)
{
    _log.Record(fenceName, operatorName, DateTime.Now);
    CutPower(fenceName, operatorName);
}
```

**La limite** : le journal est testé, mais rien ne prouve que `ShutDown` l'appelle.
</details>

## Étape 4 : la trace, avec un Wrap Class
Annulez l'étape 3 dans `FenceController`, en gardant `ShutdownLog`. Cette fois, prouvez par un test que la coupure est tracée **et** qu'elle a toujours lieu.

<details>
<summary>Solution</summary>

*Extract Interface* sur `FenceController`, puis une classe qui l'enveloppe. C'est un décorateur :

```csharp
public interface IShutDownFences
{
    void ShutDown(string fenceName, string operatorName);
}
```

```csharp
public class TracedShutdown : IShutDownFences
{
    private readonly IShutDownFences _fences;
    private readonly ShutdownLog _log;
    private readonly Func<DateTime> _now;

    public TracedShutdown(IShutDownFences fences, ShutdownLog log, Func<DateTime> now)
    {
        _fences = fences;
        _log = log;
        _now = now;
    }

    public void ShutDown(string fenceName, string operatorName)
    {
        _log.Record(fenceName, operatorName, _now());
        _fences.ShutDown(fenceName, operatorName);
    }
}
```

```csharp
public class TracedShutdownTest
{
    private readonly ShutdownLog _log = new();
    private readonly FakeFences _fences = new();
    private readonly TracedShutdown _traced;

    public TracedShutdownTest() =>
        _traced = new TracedShutdown(_fences, _log, () => new DateTime(1993, 6, 11, 21, 30, 0));

    [Fact]
    public void Records_who_shut_down_which_fence_and_when()
    {
        _traced.ShutDown("Paddock 9", "Arnold");

        Assert.Equal(["1993-06-11 21:30 Arnold shut down Paddock 9"], _log.Entries);
    }

    [Fact]
    public void Still_shuts_the_fence_down()
    {
        _traced.ShutDown("Paddock 9", "Arnold");

        Assert.Equal(["Paddock 9 by Arnold"], _fences.ShutDowns);
    }

    private class FakeFences : IShutDownFences
    {
        public List<string> ShutDowns { get; } = [];

        public void ShutDown(string fenceName, string operatorName) =>
            ShutDowns.Add($"{fenceName} by {operatorName}");
    }
}
```

Le branchement se fait dans `ControlRoom` :

```csharp
private readonly IShutDownFences _fences =
    new TracedShutdown(new FenceController(), new ShutdownLog(), () => DateTime.Now);
```
</details>

## Étape 5 : relire Nedry
Relisez la méthode `ShutDown` d'origine, ligne à ligne. Quelle coupure votre journal raconte-t-il **mal** ?

<details>
<summary>Solution</summary>

Avec l'opérateur `whte_rbt.obj`, **toutes** les clôtures sont coupées, sans sirène. Le journal n'en mentionne qu'une.

Envelopper du code ne dispense pas de le comprendre.
</details>

## Étape 6 : choisir
Complétez le tableau en binôme, puis comparez avec un autre binôme.

| Technique | Quand la choisir ? | Ce qu'elle coûte |
|---|---|---|
| Sprout Method | | |
| Sprout Class | | |
| Wrap Method | | |
| Wrap Class | | |

<details>
<summary>Solution</summary>

| Technique | Quand la choisir ? | Ce qu'elle coûte |
|---|---|---|
| Sprout Method | un calcul nouveau, et la classe s'instancie dans un test | l'ancienne méthode reste non testée |
| Sprout Class | un calcul nouveau, et la classe ne s'instancie pas | un concept de plus, parfois minuscule |
| Wrap Method | un comportement à ajouter avant ou après, pour tous les appelants | un renommage, et un enchaînement difficile à tester |
| Wrap Class | un comportement à ajouter sans toucher à la classe, ou pour certains appelants | une interface, et un branchement chez l'appelant |
</details>

## Et dans le parc ?
Ouvrez [`ParkService`](../../src/JurassicCode/Class1.cs) :
- La règle de cohabitation : Sprout Method ou Sprout Class ?
- La trace des déplacements : Wrap Method ou Wrap Class ? Regardez ce que `ParkController` connaît déjà
