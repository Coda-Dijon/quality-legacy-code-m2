# K3 - La billetterie

## Contexte
La billetterie du parc vend des entrées toute la journée. Le calcul des tarifs, [`LegacyPricing`](TicketOffice/LegacyPricing.cs), est illisible et doit être remplacé. **Impossible de fermer les guichets** pendant les travaux, et une erreur de prix se voit tout de suite.

**Objectif** : remplacer le calcul de l'entrée à la journée (`DAY`), progressivement et sans interruption. Le safari (`SAFARI`) reste sur l'ancien code.

C'est le **Strangler** : le nouveau code grandit autour de l'ancien, prend sa place morceau par morceau, puis l'ancien disparaît.

### La brochure officielle
| Entrée à la journée | Prix par personne |
|---|---|
| Moins de 4 ans | gratuit |
| De 4 à 12 ans | 60 $ |
| De 13 à 64 ans | 100 $ |
| 65 ans et plus | 80 $ |

- Le samedi et le dimanche : 15 $ de plus, sauf pour les entrées gratuites
- Groupes à partir de 10 personnes : 20 % de remise, supplément du week-end compris

## Les règles
- En binôme, sans IA
- Un commit par étape, **et chaque commit pourrait partir en production**
- On ne modifie pas `LegacyPricing`
- Le nouveau code s'écrit en TDD, **à partir de la brochure**, sans recopier l'ancien

```bash
cd katas/ticket-office
dotnet test
```

La solution de chaque étape est repliée. Ne l'ouvrez qu'après avoir essayé.

## Étape 1 : comparer avec K1 et K2
Écrivez un test de `LegacyPricing`. Est-il difficile à exécuter ? Alors, où est le risque ici ?

<details>
<summary>Solution</summary>

Ce code est une fonction pure : pas de base, pas d'horloge, aucun seam à créer.

Le risque n'est pas de l'exécuter, mais de le **remplacer** par un code qui répond autrement. Bonne nouvelle : l'ancien code sait répondre à toutes les questions. Il va servir d'**oracle**.
</details>

## Étape 2 : poser la façade
`Booth` appelle directement l'ancien code. Placez entre les deux une façade, `Pricing`, qui se contente de déléguer.

<details>
<summary>Solution</summary>

```csharp
public record Visit(int Age, int GroupSize, bool Resident, DayOfWeek Day);
```

```csharp
public class Pricing
{
    private readonly LegacyPricing _legacy = new();

    public int PriceFor(string type, Visit visit) =>
        _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
}
```

Dans `Booth` :

```csharp
private readonly Pricing _pricing = new Pricing();

public string Quote(string type, int age, int groupSize, bool resident, DayOfWeek day) =>
    $"{_pricing.PriceFor(type, new Visit(age, groupSize, resident, day)) / 100} $ per person";
```

Rien n'a changé pour les visiteurs, et on dispose d'un endroit unique où choisir entre l'ancien et le nouveau.
</details>

## Étape 3 : écrire le nouveau calcul
En TDD, écrivez `DayPricing` à partir de la **brochure**. Il n'est encore branché nulle part.

<details>
<summary>Solution</summary>

```csharp
public class DayPricing
{
    private const int WeekendSupplement = 1500;
    private const int GroupThreshold = 10;

    public int PriceFor(Visit visit)
    {
        if (visit.Age < 4) return 0;

        var price = BasePrice(visit.Age);
        if (IsWeekend(visit.Day)) price += WeekendSupplement;
        if (visit.GroupSize >= GroupThreshold) price = price * 80 / 100;

        return price;
    }

    private static int BasePrice(int age) => age switch
    {
        < 13 => 6000,
        < 65 => 10000,
        _ => 8000
    };

    private static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
```

```csharp
public class DayPricingTest
{
    private static readonly Visit AnAdultOnMonday = new(Age: 30, GroupSize: 1, Resident: false, DayOfWeek.Monday);

    [Theory]
    [InlineData(3, 0)]
    [InlineData(4, 6000)]
    [InlineData(12, 6000)]
    [InlineData(13, 10000)]
    [InlineData(64, 10000)]
    [InlineData(65, 8000)]
    public void Depends_on_age(int age, int expected) =>
        Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Age = age }));

    [Theory]
    [InlineData(DayOfWeek.Friday, 10000)]
    [InlineData(DayOfWeek.Saturday, 11500)]
    [InlineData(DayOfWeek.Sunday, 11500)]
    public void Costs_more_on_weekends(DayOfWeek day, int expected) =>
        Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Day = day }));

    [Theory]
    [InlineData(9, 10000)]
    [InlineData(10, 8000)]
    public void Is_reduced_for_groups(int groupSize, int expected) =>
        Assert.Equal(expected, PriceOf(AnAdultOnMonday with { GroupSize = groupSize }));

    [Fact]
    public void Stays_free_for_toddlers_on_weekends() =>
        Assert.Equal(0, PriceOf(AnAdultOnMonday with { Age = 3, Day = DayOfWeek.Sunday }));

    private static int PriceOf(Visit visit) => new DayPricing().PriceFor(visit);
}
```
</details>

## Étape 4 : le double run
Vos tests sont verts. Oseriez-vous basculer ?

Faites calculer **les deux** prix par la façade. Elle renvoie toujours l'ancien, et note les différences. Puis passez-lui **toutes** les visites possibles : âges de 0 à 99, groupes de 1 à 30, résident ou non, chaque jour de la semaine.

Combien de différences ? Combien de **causes** ?

<details>
<summary>Solution</summary>

Dans `Pricing` :

```csharp
private readonly DayPricing _day = new();

public List<string> Differences { get; } = [];

public int PriceFor(string type, Visit visit)
{
    var legacy = _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
    if (type == "DAY") Compare(visit, legacy, _day.PriceFor(visit));

    return legacy;
}

private void Compare(Visit visit, int legacy, int candidate)
{
    if (legacy != candidate) Differences.Add($"{visit}: legacy {legacy}, new {candidate}");
}
```

```csharp
public class DoubleRunTest
{
    [Fact]
    public void Day_tickets_cost_the_same_with_both_versions()
    {
        var pricing = new Pricing();

        foreach (var visit in AllVisits()) pricing.PriceFor("DAY", visit);

        Assert.Empty(pricing.Differences);
    }

    private static IEnumerable<Visit> AllVisits() =>
        from age in Enumerable.Range(0, 100)
        from groupSize in Enumerable.Range(1, 30)
        from resident in new[] { true, false }
        from day in Enum.GetValues<DayOfWeek>()
        select new Visit(age, groupSize, resident, day);
}
```

Sur 42 000 visites, **4 128 différences**, mais seulement **2 causes** :
1. Les groupes d'**exactement 10** personnes : l'ancien code n'accorde pas la remise promise par la brochure
2. Les résidents, le **mercredi** : l'ancien code divise le prix par deux, et la brochure n'en parle pas

En production, la même façade comparerait les vraies visites. Il faudrait alors qu'une erreur du nouveau calcul n'empêche jamais de vendre un billet.
</details>

## Étape 5 : décider
Pour chaque cause : est-ce un bug, ou une règle oubliée ? **Ce n'est pas au code de répondre.** Interrogez la direction, jouée par le formateur.

Puis rendez le double run vert.

<details>
<summary>Solution</summary>

| Cause | Réponse de la direction | Décision |
|---|---|---|
| Résidents le mercredi | un accord signé avec les habitants de l'île | la règle est vraie, on la documente et on la reprend |
| Groupes de 10 | personne n'avait remarqué, c'est une erreur | **on la reproduit d'abord**, on la corrigera ensuite |

Pourquoi reproduire un bug connu ? Pour ne pas mélanger deux changements. Si un prix bouge pendant la bascule, on doit savoir que c'est une erreur de migration.

Dans `DayPricing` :

```csharp
private const int GroupThreshold = 11; // same as legacy, the brochure says 10
```

```csharp
if (visit.Resident && visit.Day == DayOfWeek.Wednesday) price /= 2;
```

La ligne des résidents se place avant la remise de groupe. Chaque règle a son test, y compris le bug :

```csharp
[Theory]
[InlineData(true, DayOfWeek.Wednesday, 5000)]
[InlineData(true, DayOfWeek.Thursday, 10000)]
[InlineData(false, DayOfWeek.Wednesday, 10000)]
public void Is_half_price_for_residents_on_wednesdays(bool resident, DayOfWeek day, int expected) =>
    Assert.Equal(expected, PriceOf(AnAdultOnMonday with { Resident = resident, Day = day }));

[Theory]
[InlineData(10, 10000)] // known bug, kept during the migration
[InlineData(11, 8000)]
public void Is_reduced_for_groups(int groupSize, int expected) =>
    Assert.Equal(expected, PriceOf(AnAdultOnMonday with { GroupSize = groupSize }));
```
</details>

## Étape 6 : basculer, puis corriger
En deux commits distincts :
1. la façade renvoie le nouveau prix pour `DAY`
2. le bug des groupes est corrigé

Si un problème survient après le premier commit, comment revient-on en arrière ?

<details>
<summary>Solution</summary>

Premier commit, dans `Pricing`. Le retour en arrière tient en une ligne :

```csharp
public class Pricing
{
    private readonly LegacyPricing _legacy = new();
    private readonly DayPricing _day = new();

    public int PriceFor(string type, Visit visit) => type switch
    {
        "DAY" => _day.PriceFor(visit),
        _ => _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day)
    };
}
```

`DoubleRunTest` compare maintenant directement l'ancien et le nouveau calcul :

```csharp
[Fact]
public void Day_tickets_cost_the_same_with_both_versions()
{
    foreach (var visit in AllVisits())
        Assert.Equal(
            new LegacyPricing().Calc("DAY", visit.Age, visit.GroupSize, visit.Resident, visit.Day),
            new Pricing().PriceFor("DAY", visit));
}
```

Second commit : `GroupThreshold` passe à 10, avec son test. Le double run devient rouge, **et c'est normal** : les deux versions ne doivent plus répondre pareil. Il a rempli son rôle, on le supprime.
</details>

## Étape 7 (bonus) : étrangler le safari
Même démarche pour `SAFARI`. Que signifie `-1`, et que voit un enfant de 10 ans au guichet ? Quand peut-on supprimer `LegacyPricing` ?

<details>
<summary>Pistes</summary>

- `-1` veut dire "interdit aux moins de 12 ans". Le guichet affiche `0 $ per person` : la division entière fait disparaître le signal, et le safari semble gratuit
- Le nouveau calcul doit rendre ce refus explicite, donc la façade traduit pendant la migration
- Le même bug des groupes de 10 est présent dans le safari
- `LegacyPricing` disparaît quand plus aucune route de la façade ne l'appelle. Un Strangler qui n'atteint jamais cette étape laisse **deux** systèmes à maintenir
</details>

## Et dans le parc ?
Vous allez remplacer `MoveDinosaur` dans [`ParkService`](../../src/JurassicCode/Class1.cs) :
- Où poser la façade ? Une interface existe déjà
- Ici, calculer deux fois un prix est sans conséquence. Que se passe-t-il si l'on **déplace** deux fois un dinosaure ?
- Que faut-il alors comparer, et sur quelles données ?
