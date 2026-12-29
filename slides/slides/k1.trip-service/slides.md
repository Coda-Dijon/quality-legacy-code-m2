---
routeAlias: kata-1
layout: section
kata: 1
image: logo-carre.webp
---

# Trip Service

Tester du code qui dépend du monde entier.

---
layout: statement
---

# On ne modifie pas du code qui n'est pas couvert par des tests

Seule exception : les refactorings **automatisés** de l'IDE, pour pouvoir écrire ces tests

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

<div v-click class="mt-10 text-xl">

La sortie : un **seam**, un endroit où l'on peut changer le comportement du programme **sans modifier le code à cet endroit**.

</div>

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

# Deux sens de lecture

<div class="grid grid-cols-2 gap-8">

<div v-click class="bloc">

### Pour tester

De la branche **la plus courte** à la plus profonde.

Chaque test demande un peu plus de préparation que le précédent.

</div>

<div v-click class="bloc rouge">

### Pour refactorer

De la branche **la plus profonde** à la plus courte.

Le cœur ne dépend de rien d'autre : on peut le simplifier sans tout déplacer.

</div>

</div>

---
layout: atelier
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
layout: correction
---

# Avant, après

```csharp
public List<Trip> GetTripsByUser(User.User user, User.User loggedUser)
{
    if (loggedUser == null) throw new UserNotLoggedInException();

    return user.IsFriendWith(loggedUser)
        ? tripDAO.TripsBy(user)
        : new List<Trip>();
}
```

- Le seam était un **échafaudage** : on l'a retiré
- `IsFriendWith` était un **Sprout** : du code neuf, né testé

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
