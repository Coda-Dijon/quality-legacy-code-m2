# Étape 5 : Graphe Mikado

> Qu'est-ce qui casse si on commence ?

| | |
|---|---|
| **Entrée** | un but, et un dépôt sans modification en cours. Pour un autre but, change la première ligne du prompt |
| **Rendu** | `carnet/05-mikado.html` |
| **Ce que tu sauras** | les vrais impacts, et l'ordre des pas |

## Prompt
```text
But : deux classes de tests du parc passent en parallèle.
Applique la méthode Mikado. Travaille dans une branche jetable, à partir d'un dépôt propre.

Répète :
1. fais le changement le plus direct
2. lance le build, les tests et la console VB.NET
3. note chaque blocage, avec le message exact, comme prérequis
4. annule tout ton changement
5. recommence à partir d'un prérequis, jusqu'à en trouver qui passent seuls

Écris carnet/05-mikado.html avec les essais et leurs erreurs, le graphe en SVG,
et l'ordre des pas, des feuilles vers le but. Ne garde aucun changement de code.

Pars de remediation/carnet/gabarit.html et respecte ses règles.
```

## Vérifie
- [ ] `git status` ne montre que des fichiers du carnet
- [ ] Refais un essai : obtiens-tu la même erreur ?
- [ ] Chaque feuille peut-elle être livrée seule ?

Corrige le rendu, puis fais un commit.

[Étape 6 : Backlog](06-backlog.md)
