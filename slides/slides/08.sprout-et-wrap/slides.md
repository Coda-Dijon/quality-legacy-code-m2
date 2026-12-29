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

<v-clicks>

- **Quelle règle**, exactement ? Celle de `CanSpeciesCoexist` a surpris tout le monde
- **Quels noms** d'espèces acceptes-tu ?
- Que faire des zones **déjà** en infraction ?
- Quel **message** reçoit l'utilisateur ?

</v-clicks>

<div v-click class="pancarte mt-8">Prépare tes questions, la direction t'écoute</div>

---

# Un concept qui manquait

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
layout: correction
---

# Le parc ne démarre plus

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
