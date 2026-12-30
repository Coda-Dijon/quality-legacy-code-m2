---
routeAlias: kata-3
layout: section
kata: 3
image: illustrations/billet.svg
---

# La billetterie

Prouver que le remplaçant répond pareil.

---

# Les guichets restent ouverts

<Vignette image="illustrations/billet.svg" />

- Le calcul des tarifs est **illisible**, il faut le remplacer
- La billetterie vend **toute la journée**
- Une erreur de prix se voit **tout de suite**

<div v-click class="mt-8 text-xl">

L'ancien code s'exécute très bien. Alors, où est le **risque** ?

</div>

---
class: code-long
---

# Le prix d'une journée

```csharp
// price for ONE person, in cents
public int Calc(string type, int a, int nb, bool res, DayOfWeek d)
{
    int p = 0;
    if (type == "DAY")
    {
        if (a < 4) { p = 0; }
        else
        {
            if (a < 13) { p = 6000; }
            else
            {
                if (a >= 65) { p = 8000; }
                else { p = 10000; }
            }
            if (d == DayOfWeek.Saturday || d == DayOfWeek.Sunday) { p = p + 1500; }
            if (res && d == DayOfWeek.Wednesday) { p = p / 2; }
            if (nb > 10) { p = p - p * 20 / 100; }
        }
    }
    // ... et le safari
```

<!--
Les deux écarts sont visibles ici : `nb > 10`, et la ligne des résidents. Ne rien dire, le double run les trouvera.
-->

---

# Le Strangler

<Etranglement class="w-full mt-4" />

<div v-click class="pancarte mt-2">À chaque temps, on peut s'arrêter, ou revenir en arrière</div>

---
layout: atelier
solution: 3a76d06fb349b586b87aade62ef9830058d067e4:katas/ticket-office/TicketOffice.Tests/DoubleRunTest.cs
mode: En binôme, sans IA
enonce: K3, étapes 1 à 4
lien: katas/ticket-office/README.md
---

# Remplace le calcul

1. Compare avec K1 et K2
2. Pose la **façade**
3. Écris le nouveau calcul, à partir de la **brochure**
4. Lance le **double run** sur toutes les visites possibles

<div class="pancarte mt-6">Tes tests sont verts. Tu bascules ?</div>

---
layout: avant-apres
colonnes: false
---

# La façade

::avant::

```csharp
// Booth
_pricing.Calc(type, age, groupSize, resident, day)
```

::apres::

```csharp
// Booth
_pricing.PriceFor(type, new Visit(age, groupSize, resident, day))

public class Pricing
{
    private readonly LegacyPricing _legacy = new();

    public int PriceFor(string type, Visit visit) =>
        _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
}
```

::note::

Rien ne change pour les visiteurs, mais il existe un **endroit unique** où choisir.

---
layout: avant-apres
colonnes: false
---

# Le double run

::avant::

```csharp
public int PriceFor(string type, Visit visit) =>
    _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
```

::apres::

```csharp
public int PriceFor(string type, Visit visit)
{
    var legacy = _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
    if (type == "DAY") Compare(visit, legacy, _day.PriceFor(visit));

    return legacy;
}
```

::note::

Le nouveau calcul travaille, mais c'est **l'ancien** qui répond.

---
layout: correction
---

# Combien d'écarts ?

<div class="grid grid-cols-3 gap-6 text-center">

<div class="bloc">
<div class="text-5xl font-bold">42 000</div>
visites comparées
</div>

<div v-click class="bloc rouge">
<div class="text-5xl font-bold">4 128</div>
différences
</div>

<div v-click class="bloc nuit">
<div class="text-5xl font-bold">2</div>
causes
</div>

</div>

<v-clicks class="mt-8">

- Les groupes d'**exactement 10** personnes
- Les **résidents**, le mercredi

</v-clicks>

<div v-click class="pancarte mt-6">Bug, ou règle oubliée ? Demande à la direction</div>

<!--
Réponses de la direction :
- groupes de 10 : une erreur, personne n'avait remarqué
- résidents le mercredi : un accord signé avec les habitants de l'île, la brochure l'a oublié
-->

---
layout: atelier
solution: correction/kata-3:katas/ticket-office/TicketOffice/DayPricing.cs
mode: En binôme, sans IA
enonce: K3, étapes 5 et 6
lien: katas/ticket-office/README.md
---

# Décide, bascule, corrige

5. Rends le double run **vert**
6. Bascule, **puis** corrige le bug, en deux commits

<div v-click class="pancarte mt-6">Pourquoi reproduire un bug que l'on connaît ?</div>

<!--
Pour ne pas mélanger deux changements : si un prix bouge pendant la bascule, on doit savoir que c'est une erreur de migration.
Étape 7 en bonus pour les plus rapides.
-->

---
layout: avant-apres
---

# La brochure, devenue du code

::avant::

```csharp
if (a < 4) { p = 0; }
else
{
    if (a < 13) { p = 6000; }
    else
    {
        if (a >= 65) { p = 8000; }
        else { p = 10000; }
    }
    // week-end, résidents, groupes
}
```

::apres::

```csharp
if (visit.Age < 4) return 0;

var price = BasePrice(visit.Age);
// week-end, résidents, groupes
return price;

int BasePrice(int age) => age switch
{
    < 13 => 6000,
    < 65 => 10000,
    _ => 8000
};
```

::note::

Chaque règle a un **nom**, et un test.

---
layout: avant-apres
colonnes: false
---

# La bascule

::avant::

```csharp
var legacy = _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day);
if (type == "DAY") Compare(visit, legacy, _day.PriceFor(visit));

return legacy;
```

::apres::

```csharp
public int PriceFor(string type, Visit visit) => type switch
{
    "DAY" => _day.PriceFor(visit),
    _ => _legacy.Calc(type, visit.Age, visit.GroupSize, visit.Resident, visit.Day)
};
```

::note::

Revenir en arrière ? **Une ligne** à enlever. Le safari attend son tour.

---
layout: atelier
mode: Et dans le parc ?
---

# Calculer deux fois, déplacer deux fois

Calculer deux fois un prix ne change rien.

- Que se passe-t-il si tu **déplaces** deux fois un dinosaure ?
- Que faudrait-il comparer, et sur **quelles données** ?

<!--
Il faut deux copies de l'état, une par version, et comparer les états obtenus. C'est possible seulement si le module 7 a sorti la base du statique.
-->
