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
L'adresse suffit : `/introduction`, `/module-1` à `/module-11`, `/kata-1` à `/kata-3`, `/conclusion`, `/restitution`, `/checklist`, `/architecture`, `/composants`, `/carnet`.

`/releve` affiche le relevé des indicateurs, à refaire à la fin de chaque séance.

## Bon à savoir
- **Bande ambre** (`layout: atelier`) : les étudiants travaillent
- **Bande noire** (`layout: correction`) : on en parle ensemble. Ces slides **dévoilent les réponses**
- **Avant / Après** (`layout: avant-apres`) : la solution apparaît au clic. `colonnes: false` empile les deux codes
- **Cadre rouge** : un kata
- **Le carnet de référence** ([`public/carnet`](public/carnet)) contient un exemple des neuf rendus demandés dans [`remediation`](../remediation/README.md). Il est publié avec les slides et **dévoile les réponses**. Les versions remplacées restent dans `historique/`, expliquées dans `historique.html`
- Les notes de la vue présentateur (`/presenter/`) contiennent les relances, les pièges et les réponses de la direction du parc
- L'adresse du dépôt, utilisée par les liens vers les énoncés, est dans [`depot.ts`](depot.ts)
- Les avatars viennent de l'atelier [Jurassic Code](https://github.com/ythirion/jurassic-code), les autres illustrations ([`public/illustrations`](public/illustrations)) ont été dessinées pour ce cours
