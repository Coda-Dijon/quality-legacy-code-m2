# Le dashboard du parc

```bash
node --test                 # les calculs
node collect.mjs --exemple  # avec les données fictives
open index.html
```

Avec les vraies données :

```bash
GITHUB_REPOSITORY=organisation/depot GITHUB_TOKEN=$(gh auth token) node collect.mjs
```

## Les conventions
- Une **release** tient lieu de déploiement
- Un **incident** est une issue avec le label `incident`, dont le titre cite la release fautive : « v0.5.0 : le parc ne démarre plus ». On la ferme une fois la réparation publiée
- `sondage.json` : `[{ "date": "2027-01-04", "answers": [1, 2, 1, 2] }]`, sans aucun nom
- `code.json` se met à jour à la main, à partir de Stryker, coverlet et ESLint

## Un chiffre à ne pas croire trop vite
97 % des mutants sont tués, mais une grande part vient d'un seul test d'approbation : il fige les données de `Init.cs`. Sans ce fichier, le score est de 91 %. C'est ce second chiffre qui parle des règles du parc.

## Trois constats, trois leviers
À partir des données fictives de l'exemple.

| Constat | Levier | On saura que ça marche quand... |
|---|---|---|
| Une revue attend parfois plus de 3 heures | des pull requests plus petites, et une revue avant de commencer autre chose | la médiane passe sous l'heure |
| La seule release en incident contenait la nouvelle règle, essayée seulement en test | lancer l'application avant chaque tag | plus aucun incident « le parc ne démarre plus » |
| Une personne répond encore 2 sur 5 | la faire travailler en binôme sur la zone | la réponse la plus basse monte, pas seulement la médiane |
