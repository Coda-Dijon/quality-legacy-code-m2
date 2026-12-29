---
routeAlias: module-1
layout: section
module: 1
image: meteore.webp
---

# Bienvenue au parc

De quoi a-t-on peur, au juste ?

---
layout: atelier
mode: À deux
---

# Le pire code que tu aies touché

- Qu'est-ce qui le rendait **effrayant** ?
- Qu'est-ce qui t'aurait **rassuré** ?

Un post-it par raison.

<!--
Regrouper au mur en trois colonnes, sans les annoncer : technique, humain, organisationnel.
Garder les post-it, le module 11 y revient.
-->

---

# C'est quoi, du code legacy ?

<div class="grid grid-cols-2 gap-8">

<div v-click class="bloc">

### Michael Feathers

Du code **sans tests**.

Le danger ne vient pas de l'âge, mais de l'absence de filet.

</div>

<div v-click class="bloc rouge">

### Adam Tornhill

Du code que **plus personne ne comprend**, et que l'on craint de modifier.

Le danger est aussi **social** : qui sait encore ?

</div>

</div>

<div v-click class="pancarte mt-8">Le code que tu as écrit hier peut être du legacy</div>

---

# Et celui-ci, il te rassure ?

```csharp
public bool CanSpeciesCoexist(string species1, string species2)
{
    // Logique complexe et inutile pour déterminer la coexistence
    int compatibilityScore = 0;
    if (species1 == "T-Rex" || species2 == "T-Rex") { compatibilityScore -= 10; }
    if (species1 == "Velociraptor" || species2 == "Velociraptor") { compatibilityScore -= 5; }
    if (species1 == "Triceratops" || species2 == "Triceratops") { compatibilityScore += 5; }
    return compatibilityScore >= 0;
}
```

<v-clicks>

- Qui a choisi **-10** ? Et pourquoi pas -8 ?
- Que se passe-t-il pour **deux** vélociraptors ?

</v-clicks>

<!--
Extrait réel de ParkService, accolades resserrées.
Ne pas répondre à la deuxième question : elle revient au module 6.
-->

---

# Un problème, trois visages

| Enjeu | Ce qu'on observe | Ce que ça coûte |
|---|---|---|
| **Technique** | dépendances globales, pas de tests, versions dépassées | chaque changement est un pari |
| **Humain** | peur, savoir concentré, départs | on contourne au lieu de corriger |
| **Organisationnel** | pression, dette invisible, responsabilité floue | les délais s'allongent sans explication |

<!--
Replacer les post-it dans ce tableau.
-->

---

# Quatre dimensions de la qualité

<div class="grid grid-cols-2 gap-5">

<div v-click class="bloc">

### Fiabilité

Fait-il ce qu'on attend, à chaque fois ?

</div>

<div v-click class="bloc">

### Testabilité

Peut-on le vérifier vite, et sans tout démarrer ?

</div>

<div v-click class="bloc">

### Maintenabilité

Combien coûte le prochain changement ?

</div>

<div v-click class="bloc">

### Sécurité

Que peut en faire quelqu'un de malveillant ?

</div>

</div>

<div v-click class="pancarte mt-6">Laquelle conditionne les trois autres, dans du legacy ?</div>

<!--
Pas de réponse unique. La testabilité est souvent citée : sans elle, on ne peut améliorer les autres qu'à l'aveugle.
-->

---
layout: atelier
mode: L'approche enthousiaste
---

# Un prompt, et c'est livré ?

Sur une branche **jetable** :

1. Demande la fonctionnalité à ton agent, en **un seul prompt**
2. Laisse-le finir, sans l'aider
3. Garde la branche et le prompt

<div class="pancarte mt-6">Livre-nous ça comme si c'était vrai</div>

<!--
L'IA est autorisée ici, exprès.
Ne pas évoquer le piège des données initiales : certains verront l'API refuser de démarrer, d'autres verront l'agent modifier les données ou les tests pour passer au vert. Tout est bon à noter.
On rouvre cette branche à la fin du module 8.
-->

---
layout: correction
---

# Tu le mets en production ?

<Vignette image="t-rex.webp" />

<v-clicks>

- Qu'est-ce qui te **prouve** que ça marche ?
- Qu'est-ce qui a changé **en dehors** de ta demande ?
- Saurais-tu **revenir en arrière** ?
- Saurais-tu l'**expliquer** à quelqu'un ?

</v-clicks>

<div v-click class="pancarte mt-8">Ce qui te manque pour répondre, c'est le programme du cours</div>

---
layout: statement
---

# « Your scientists were so preoccupied with whether or not they could, they didn't stop to think if they should. »

Ian Malcolm, *Jurassic Park*
