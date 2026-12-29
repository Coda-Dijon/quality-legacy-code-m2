# Slides du module
Un seul deck [Slidev](https://sli.dev), organisé en modules et en katas, sans horaires : le rythme se décide pendant le cours.

```bash
cd slides
npm install
npm run slides
```

## Choisir son déroulé
[`slides.md`](slides.md) enchaîne les sections, une par dossier de [`slides/`](slides). C'est le seul fichier à modifier :
- **Changer l'ordre** : déplacer le bloc de la section
- **Sauter une section** : ajouter `hide: true` à son bloc
- **Afficher une section masquée** : enlever ce `hide: true`

Trois sections sont masquées au départ : la reprise de Trip Service, le ticket de sortie et l'évaluation.

## Aller directement quelque part
L'adresse suffit : `/introduction`, `/module-1` à `/module-11`, `/kata-1` à `/kata-3`, `/conclusion`, `/restitution`, `/checklist`.

`/releve` affiche le relevé des indicateurs, à refaire à la fin de chaque séance.

## Bon à savoir
- **Bande ambre** (`layout: atelier`) : les étudiants travaillent
- **Bande noire** (`layout: correction`) : on en parle ensemble. Ces slides **dévoilent les réponses**
- **Cadre rouge** : un kata
- Les notes de la vue présentateur (`/presenter/`) contiennent les relances, les pièges et les réponses de la direction du parc
- L'adresse du dépôt, utilisée par les liens vers les énoncés, est dans [`depot.ts`](depot.ts)
- Les illustrations viennent de l'atelier [Jurassic Code](https://github.com/ythirion/jurassic-code)
