# K1 - Trip Service Kata

D'après le [kata de Sandro Mancuso](https://github.com/sandromancuso/trip-service-kata/).

## Contexte
Vous héritez de [`TripService`](TripServiceKata/Trip/TripService.cs). Il renvoie les voyages d'un utilisateur, à condition que la personne connectée soit son amie.

**Objectif** : rendre ce code propre, **sans jamais modifier du code non couvert par des tests**.

## Les règles
- En binôme, sans IA
- Un commit par étape
- Sur du code non couvert, seuls les refactorings automatisés de l'IDE sont autorisés
- On teste **de la branche la plus courte à la plus profonde**
- On refactore **de la branche la plus profonde à la plus courte**
- `UserSession` et `TripDAO` sont utilisés ailleurs : leurs méthodes existantes ne changent pas

```bash
cd katas/trip-service
dotnet test
```

La solution de chaque étape est repliée. Ne l'ouvrez qu'après avoir essayé.

## Étape 1 : lire
- Quels code smells voyez-vous ?
- Qu'est-ce qui rend ce code difficile à tester ?

<details>
<summary>Solution</summary>

- `UserSession.GetInstance()` : un singleton global
- `TripDAO.FindTripsByUser(user)` : un appel statique, donc une dépendance en dur
- La boucle sur les amis : *Feature Envy*, cette question concerne `User`
- `isFriend` et `tripList` : des variables mutables pour porter un résultat
- Le cas d'erreur est tout en bas, loin de sa condition
</details>

## Étape 2 : écrire un test naïf
Dans `TripServiceTest`, testez le cas le plus court : personne n'est connecté. Que se passe-t-il ?

<details>
<summary>Solution</summary>

```csharp
[Fact]
public void Fails_when_nobody_is_logged_in()
{
    var tripService = new TripService();

    Assert.Throws<UserNotLoggedInException>(() => tripService.GetTripsByUser(new User.User()));
}
```

Le test échoue avec une `DependendClassCallDuringUnitTestException` : on ne choisit pas qui est connecté.
</details>

## Étape 3 : créer un seam
Un **seam** est un endroit où l'on peut changer le comportement d'un programme sans modifier le code à cet endroit.

Avec *Extract Method*, isolez l'accès à la session. Puis remplacez-le depuis une sous-classe réservée aux tests.

<details>
<summary>Solution</summary>

Dans `TripService` :

```csharp
protected virtual User.User GetLoggedUser() => UserSession.GetInstance().GetLoggedUser();
```

Dans `TripServiceTest` :

```csharp
private class TestableTripService : TripService
{
    private readonly User.User loggedUser;

    public TestableTripService(User.User loggedUser) => this.loggedUser = loggedUser;

    protected override User.User GetLoggedUser() => loggedUser;
}
```

Le premier test passe avec `new TestableTripService(null)`.
</details>

## Étape 4 : laisser la couverture guider
Affichez la couverture dans l'IDE et couvrez les branches restantes, de la plus courte à la plus profonde. Vous aurez besoin d'un second seam.

<details>
<summary>Solution</summary>

| Situation | Résultat |
|---|---|
| Personne n'est connecté | `UserNotLoggedInException` |
| Connecté, mais pas ami | aucun voyage |
| Connecté et ami | les voyages |

Dans `TripService` :

```csharp
protected virtual List<Trip> FindTripsByUser(User.User user) => TripDAO.FindTripsByUser(user);
```

Dans `TestableTripService` :

```csharp
protected override List<Trip.Trip> FindTripsByUser(User.User user) => user.Trips();
```

Les seules lignes non couvertes sont maintenant les deux seams : c'est voulu.
</details>

## Étape 5 : rendre les tests lisibles
La préparation des utilisateurs prend trop de place. Introduisez un **Test Data Builder**.

<details>
<summary>Solution</summary>

```csharp
public class UserBuilder
{
    private readonly List<User.User> friends = new List<User.User>();
    private readonly List<Trip.Trip> trips = new List<Trip.Trip>();

    public static UserBuilder AUser() => new UserBuilder();

    public UserBuilder FriendsWith(params User.User[] users)
    {
        friends.AddRange(users);
        return this;
    }

    public UserBuilder WithTrips(params Trip.Trip[] newTrips)
    {
        trips.AddRange(newTrips);
        return this;
    }

    public User.User Build()
    {
        var user = new User.User();
        friends.ForEach(user.AddFriend);
        trips.ForEach(user.AddTrip);
        return user;
    }
}
```

```csharp
[Fact]
public void Returns_the_trips_of_a_friend()
{
    var user = AUser().FriendsWith(AStranger, LoggedUser).WithTrips(ToPortugal, ToSpringfield).Build();

    Assert.Equal(new[] { ToPortugal, ToSpringfield }, new TestableTripService(LoggedUser).GetTripsByUser(user));
}
```
</details>

## Étape 6 : refactorer, avec un Sprout
*"Est-il ami avec cette personne ?"* est une question pour `User`. Faites naître la réponse **en TDD**, dans une méthode neuve, puis branchez-la. C'est un **Sprout Method**.

Simplifiez ensuite `GetTripsByUser`, tests verts à chaque pas.

<details>
<summary>Solution</summary>

```csharp
[Fact]
public void Knows_when_users_are_not_friends() =>
    Assert.False(AUser().FriendsWith(Bob).Build().IsFriendWith(Paul));

[Fact]
public void Knows_when_users_are_friends() =>
    Assert.True(AUser().FriendsWith(Bob, Paul).Build().IsFriendWith(Paul));
```

Dans `User` :

```csharp
public bool IsFriendWith(User other) => friends.Contains(other);
```

Dans `TripService` :

```csharp
public List<Trip> GetTripsByUser(User.User user)
{
    var loggedUser = GetLoggedUser();
    if (loggedUser == null) throw new UserNotLoggedInException();

    return user.IsFriendWith(loggedUser)
        ? FindTripsByUser(user)
        : new List<Trip>();
}
```
</details>

## Étape 7 : supprimer les seams
Les seams étaient un échafaudage. Rendez les dépendances explicites :
1. la personne connectée devient un paramètre (*Change Signature*)
2. `TripDAO` arrive par le constructeur

`FindTripsByUser` est statique et ne doit pas changer. Comment passer par une instance ?

<details>
<summary>Solution</summary>

Avec un **Introduce Instance Delegator**. Dans `TripDAO` :

```csharp
public virtual List<Trip> TripsBy(User.User user) => FindTripsByUser(user);
```

`TripService` n'a plus aucune dépendance cachée :

```csharp
public class TripService
{
    private readonly TripDAO tripDAO;

    public TripService(TripDAO tripDAO) => this.tripDAO = tripDAO;

    public List<Trip> GetTripsByUser(User.User user, User.User loggedUser)
    {
        if (loggedUser == null) throw new UserNotLoggedInException();

        return user.IsFriendWith(loggedUser)
            ? tripDAO.TripsBy(user)
            : new List<Trip>();
    }
}
```

Dans les tests, `TestableTripService` laisse la place à :

```csharp
private class InMemoryTripDAO : TripDAO
{
    public override List<Trip.Trip> TripsBy(User.User user) => user.Trips();
}
```
</details>

## Étape 8 : douter de ses tests
```bash
dotnet tool install -g dotnet-stryker   # une seule fois
cd TripServiceKata.Tests
dotnet stryker --open-report
```

Aucun mutant ne doit survivre dans `TripService` ni dans `User`. Les mutants de `UserSession` et de `TripDAO` ne sont pas couverts : pourquoi est-ce acceptable ici ?

## Et dans le parc ?
Ouvrez [`DataAccessLayer`](../../src/JurassicCode/Db2/DataAccessLayer.cs) et [`ParkService`](../../src/JurassicCode/Class1.cs) :
- Où sont les équivalents de `UserSession` et de `TripDAO` ?
- Ici, la dépendance globale **explose** dans un test. Que fait celle du parc ? Est-ce mieux ou pire ?
- Quelle question posée par `ParkService` devrait appartenir à un autre objet ?
