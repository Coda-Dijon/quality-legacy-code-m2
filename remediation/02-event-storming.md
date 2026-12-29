# Étape 2 : Event Storming

> Que se passe-t-il dans le métier, et où sont les frontières ?

| | |
|---|---|
| **Entrée** | `carnet/01-produit.html` et `src/` |
| **Rendu** | `carnet/02-event-storming.html` |
| **Ce que tu sauras** | les événements, les règles, et les événements pivots, et des bounded contexts candidats |

## Prompt
```text
À partir de carnet/01-produit.html et de src/, prépare un Event Storming.
C'est un brouillon : il sera corrigé avec le métier.
Le temps se lit de gauche à droite, sur une seule frise. Ne range jamais les post-its par contexte.

Écris carnet/02-event-storming.html, dans cet ordre :
1. Big Picture : les événements métier au passé, dans l'ordre où ils arrivent
2. les acteurs et les systèmes externes au-dessus, les hotspots en dessous
3. les événements que le métier attendrait, mais que le code n'a pas
4. les événements pivots : ceux après lesquels on ne peut plus faire la même chose.
   Pour chacun : avant, après, et l'indice
5. les bounded contexts candidats, dessinés en pointillés sur la frise, chacun avec un nom.
   Un contexte peut revenir plus loin dans le temps
6. le process « déplacer un dinosaure », toujours de gauche à droite :
   read model, acteur, commande, règle, événement, avec les mêmes pointillés et les pivots
7. un tableau : l'indice qui justifie chaque frontière, et la question à poser au métier

Un événement est un fait métier (« Dinosaure déplacé »), pas un appel technique (« POST envoyé »).
Un dossier ou une classe ne suffit pas à justifier une frontière.
Pars de remediation/carnet/gabarit.html et respecte ses règles : la frise y est montrée.
```

## Vérifie
- [ ] Raconte la frise à voix haute, de gauche à droite : l'histoire tient-elle debout ?
- [ ] Les événements seraient-ils dits ainsi par le métier ?
- [ ] Pour chaque pivot : que ne peut-on plus faire après ?
- [ ] Pour chaque frontière en pointillés, cherche une raison de la supprimer
- [ ] Déplace, ajoute ou supprime des post-its avec la direction du parc

## Historise
Le premier jet a de la valeur : garde-le **avant** de le corriger avec la direction.

```bash
mkdir -p carnet/historique
cp carnet/carnet.css carnet/historique/
cp carnet/02-event-storming.html carnet/historique/02-event-storming-v1.html
```

Puis note dans `carnet/historique/README.md` ce qui a changé, et **pourquoi**.

[Étape 3 : Discovery technique](03-technique.md)
