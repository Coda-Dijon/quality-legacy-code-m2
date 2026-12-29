# Reprendre la main sur un legacy, avec un agent
Neuf étapes. Chacune répond à **une question** et produit **une page HTML**, lisible par toute l'équipe, qui sert d'entrée à la suivante.

| | Étape | La question | Rendu, dans `carnet/` |
|---|---|---|---|
| 1 | [Discovery fonctionnelle](01-produit.md) | Que fait le produit, et avec quels mots ? | `01-produit.html` |
| 2 | [Event Storming](02-event-storming.md) | Que se passe-t-il dans le métier, et où sont les frontières ? | `02-event-storming.html` |
| 3 | [Discovery technique](03-technique.md) | De quoi le code dépend-il, et à quel point ? | `03-technique.html` |
| 4 | [Stratégie](04-strategie.md) | Par quel chemin passer ? | `04-strategie.html` |
| 5 | [Graphe Mikado](05-mikado.md) | Qu'est-ce qui casse si on commence ? | `05-mikado.html` |
| 6 | [Backlog](06-backlog.md) | Dans quel ordre livrer ? | `06-backlog.html` |
| 7 | [Plan](07-plan.md) | Que fait-on exactement, et comment saura-t-on que c'est fini ? | `07-plan.html` |
| 8 | [Exécution et vérification](08-verification.md) | Le nouveau répond-il comme l'ancien ? | `08-verification.html` |
| 9 | [Kaizen](09-kaizen.md) | Que change-t-on dans notre façon de faire ? | `09-kaizen.html` |

## Préparer
À la racine de ton dépôt :

```bash
mkdir -p carnet
cp remediation/carnet/carnet.css carnet/
```

Ouvre ensuite `remediation/carnet/gabarit.html` dans ton navigateur : c'est le modèle de toutes les pages.

## À chaque étape
1. **Prédis** : note ta réponse à la question, avant de lancer l'agent
2. **Lance** le prompt, et adapte-le à ton outil
3. **Lis** la page en équipe
4. **Vérifie** avec la liste de l'étape
5. **Historise** la page dans `carnet/historique/` si la relecture la change en profondeur, avec la raison
6. **Corrige**, puis fais un commit

## Les règles
- Une affirmation a un statut : **prouvé** (fichier et ligne, test, parcours dans l'application), **supposé** ou **à demander**
- L'agent propose, un outil vérifie, l'équipe décide
- Une page fausse est pire qu'une page absente : ce que personne n'a relu ne passe pas à l'étape suivante
- Une nouvelle conversation par étape : ce qui compte est dans le carnet

## D'où ça vient
La démarche s'inspire de [Notre IA et nous contre le legacy](https://youtu.be/dE_y8bVsNLc), de Benjamin Lacroix et Jordan Nourry. L'Event Storming en HTML et le graphe Mikado sont des ajouts de ce cours.
