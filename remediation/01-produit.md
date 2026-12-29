# Étape 1 : Discovery fonctionnelle

> Que fait le produit, et avec quels mots ?

| | |
|---|---|
| **Entrée** | l'application lancée, puis `src/` |
| **Rendu** | `carnet/01-produit.html` |
| **Ce que tu sauras** | les fonctionnalités, les parcours et le vocabulaire |

## Prompt
```text
Tu m'aides à comprendre une application que personne ne documente plus.
Parcours d'abord l'application sur http://localhost:3000 si tu sais piloter un navigateur, puis lis src/.
Ne modifie aucun fichier de src/.

Écris carnet/01-produit.html avec :
1. le produit en quelques phrases, puis ses écrans
2. les fonctionnalités, classées simple, moyenne, complexe, avec ce qui peut mal tourner
3. le parcours complet « déplacer un dinosaure », de l'écran aux données
4. un glossaire : le mot du métier, puis le mot utilisé par le front, l'API et le stockage. Signale chaque écart
5. les questions à poser au métier

Pars de remediation/carnet/gabarit.html et respecte ses règles.
```

## Vérifie
- [ ] Rejoue le parcours « déplacer » dans l'application : le document dit-il la même chose ?
- [ ] Choisis trois affirmations « prouvé » et ouvre le fichier cité
- [ ] Trouve un mot de l'interface absent du glossaire

Corrige le rendu, puis fais un commit.

[Étape 2 : Event Storming](02-event-storming.md)
