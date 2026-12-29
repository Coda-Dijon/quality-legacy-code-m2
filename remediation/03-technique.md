# Étape 3 : Discovery technique

> De quoi le code dépend-il, et à quel point ?

| | |
|---|---|
| **Entrée** | `src/`, la photo de départ (SonarCloud, CodeScene) |
| **Rendu** | `carnet/03-technique.html` |
| **Ce que tu sauras** | les composants, les dépendances et leur profondeur d'adhérence |

## Prompt
```text
Fais la discovery technique de src/. Ne modifie aucun fichier de src/.

Écris carnet/03-technique.html avec :
1. ce qui tourne, au format C4 : conteneurs, puis composants de l'API
2. chaque dépendance, interne ou externe, avec sa profondeur d'adhérence :
   combien de fichiers la touchent, et ce qui tombe si on la retire
3. les dépendances déclarées mais jamais utilisées
4. l'état global : qui l'écrit, qui le lit
5. ce qui aide un refactoring, ce qui manque, et les décisions à prendre

Compte avec des commandes, et montre ces commandes. N'estime pas.

Pars de remediation/carnet/gabarit.html et respecte ses règles.
```

## Vérifie
- [ ] Relance une des commandes de comptage
- [ ] Retire une dépendance « jamais utilisée », lance le build, puis annule
- [ ] Compare avec CodeScene : le document parle-t-il des mêmes fichiers ?

Corrige le rendu, puis fais un commit.

[Étape 4 : Stratégie](04-strategie.md)
