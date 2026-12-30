---
routeAlias: kata-1
layout: section
kata: 1
image: illustrations/voyage.svg
---

# Trip Service

Tester du code qui dépend du monde entier.

---
layout: statement
---

# On ne modifie pas du code qui n'est pas couvert par des tests

Seule exception : les refactorings **automatisés** de l'IDE, pour pouvoir écrire ces tests

---
clicks: 3
---

# Modifier du legacy : les règles

<Branches :clic="$clicks" class="w-full max-h-[10.2rem]" />

<div class="grid grid-cols-2 gap-8 mt-3">

<div v-click="1" class="bloc">

**Tester** : de la branche la plus **courte** à la plus profonde.

Un peu plus de préparation à chaque test.

</div>

<div v-click="2" class="bloc rouge">

**Refactorer** : de la branche la plus **profonde** à la plus courte.

Le cœur ne dépend de rien d'autre.

</div>

</div>

<div v-click="3" class="pancarte mt-4">La couverture montre la prochaine branche à tester</div>

<!--
La branche courte sort tôt et demande peu de données : c'est le test le plus facile à écrire.
Une fois tout couvert, on repart du fond : extraire le cœur d'abord réduit l'imbrication autour.
Couvert ne veut pas dire vérifié : Stryker le dira à la fin du kata.
-->

---

# Le cercle vicieux

<div class="grid grid-cols-2 gap-8 text-lg">

<div class="bloc rouge">

Pour **modifier** ce code, il me faut des tests.

</div>

<div v-click class="bloc rouge">

Pour **tester** ce code, il faut que je le modifie.

</div>

</div>

<div v-click class="mt-10">

La sortie : un **seam**, un endroit où l'on peut changer le comportement du programme **sans modifier le code à cet endroit**.

</div>

---

# Un seam

<Seam class="w-full mt-6" />

---
class: code-long
---

# Le code

```csharp
public List<Trip> GetTripsByUser(User.User user)
{
    List<Trip> tripList = new List<Trip>();
    User.User loggedUser = UserSession.GetInstance().GetLoggedUser();
    bool isFriend = false;
    if (loggedUser != null)
    {
        foreach(User.User friend in user.GetFriends())
        {
            if (friend.Equals(loggedUser)) { isFriend = true; break; }
        }
        if (isFriend) { tripList = TripDAO.FindTripsByUser(user); }
        return tripList;
    }
    else { throw new UserNotLoggedInException(); }
}
```

<div v-click class="pancarte mt-4">Quelle est la branche la plus courte ? La plus profonde ?</div>

---
layout: atelier
solution: 9b240ed5a95d0dcda96d4161fe48d1d943d7d573:katas/trip-service/TripServiceKata.Tests/TripServiceTest.cs
mode: En binôme, sans IA
enonce: K1, étapes 1 à 4
lien: katas/trip-service/README.md
---

# Poser le filet

1. Nomme ce qui rend ce code **difficile à tester**
2. Écris un test naïf, regarde ce qui **explose**
3. Crée un **seam**
4. Laisse la **couverture** te guider

<div class="pancarte mt-6">Un commit par étape</div>

---
layout: correction
---

# Le seam

```csharp
// TripService : extrait par l'IDE
protected virtual User.User GetLoggedUser() => UserSession.GetInstance().GetLoggedUser();
```

```csharp
// Dans les tests seulement
private class TestableTripService : TripService
{
    private readonly User.User loggedUser;
    public TestableTripService(User.User loggedUser) => this.loggedUser = loggedUser;
    protected override User.User GetLoggedUser() => loggedUser;
}
```

<div v-click class="pancarte mt-4">Le comportement change, la méthode testée ne change pas</div>

---
layout: atelier
solution: correction/kata-1:katas/trip-service/TripServiceKata/Trip/TripService.cs
mode: En binôme, sans IA
enonce: K1, étapes 5 à 8
lien: katas/trip-service/README.md
---

# Refactorer, enfin

5. Rends les tests **lisibles**
6. Fais naître `IsFriendWith` en TDD, puis simplifie
7. **Supprime les seams** : rends les dépendances explicites
8. Doute de tes tests, avec Stryker

---
layout: avant-apres
---

# Des tests qui se lisent

::avant::

```csharp
var user = new User.User();
user.AddFriend(new User.User());
user.AddFriend(loggedUser);
user.AddTrip(portugal);
user.AddTrip(springfield);

var service = new TestableTripService(loggedUser);
var trips = service.GetTripsByUser(user);

Assert.Equal(2, trips.Count);
```

::apres::

```csharp
var user = AUser()
    .FriendsWith(AStranger, LoggedUser)
    .WithTrips(ToPortugal, ToSpringfield)
    .Build();

Assert.Equal(
    new[] { ToPortugal, ToSpringfield },
    new TestableTripService(LoggedUser)
        .GetTripsByUser(user));
```

::note::

Un **Test Data Builder** : la préparation raconte la situation.

---
layout: avant-apres
---

# L'amitié change de maison

::avant::

```csharp
bool isFriend = false;
foreach (User.User friend in user.GetFriends())
{
    if (friend.Equals(loggedUser))
    {
        isFriend = true;
        break;
    }
}
if (isFriend)
{
    tripList = TripDAO.FindTripsByUser(user);
}
```

::apres::

```csharp
// dans User, né en TDD
public bool IsFriendWith(User other) =>
    friends.Contains(other);

// dans TripService
return user.IsFriendWith(loggedUser)
    ? FindTripsByUser(user)
    : new List<Trip>();
```

::note::

`IsFriendWith` est un **Sprout** : du code neuf, né testé, à côté de l'ancien.

---
layout: correction
---

# Tout le service, sous nos yeux

````md magic-move
```csharp
public List<Trip> GetTripsByUser(User.User user)
{
    List<Trip> tripList = new List<Trip>();
    User.User loggedUser = UserSession.GetInstance().GetLoggedUser();
    bool isFriend = false;
    if (loggedUser != null)
    {
        foreach(User.User friend in user.GetFriends())
        {
            if (friend.Equals(loggedUser)) { isFriend = true; break; }
        }
        if (isFriend) { tripList = TripDAO.FindTripsByUser(user); }
        return tripList;
    }
    else { throw new UserNotLoggedInException(); }
}
```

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

```csharp
public List<Trip> GetTripsByUser(User.User user, User.User loggedUser)
{
    if (loggedUser == null) throw new UserNotLoggedInException();

    return user.IsFriendWith(loggedUser)
        ? tripDAO.TripsBy(user)
        : new List<Trip>();
}
```
````

<!--
Trois états : l'original, avec les seams, puis sans. Le seam était un échafaudage, on l'a retiré.
-->

---
layout: atelier
mode: Et dans le parc ?
enonce: DataAccessLayer.cs
lien: src/JurassicCode/Db2/DataAccessLayer.cs
---

# Retrouve les mêmes odeurs

Ouvre `DataAccessLayer` et `ParkService` :

- Où sont les équivalents de `UserSession` et de `TripDAO` ?
- Celles du kata **explosent** dans un test. Que fait celle du parc ?
- Est-ce **mieux**, ou **pire** ?

<!--
Pire : elle ne dit rien, et partage son état entre tous les tests. Ne pas montrer l'effet, le module 7 s'ouvre dessus.
-->
