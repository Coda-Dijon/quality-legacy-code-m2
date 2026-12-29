# Qualité logicielle et refactoring de code legacy

[![Première slide du cours : Qualité logicielle et refactoring de code legacy, apprivoiser les dinosaures](docs/cover.webp)](https://coda-dijon.github.io/quality-legacy-code-m2/)

[![Santé des hotspots](https://codescene.io/projects/89864/status-badges/hotspot-code-health)](https://codescene.io/projects/89864)
[![Santé moyenne du code](https://codescene.io/projects/89864/status-badges/average-code-health)](https://codescene.io/projects/89864)
[![Connaissance du système](https://codescene.io/projects/89864/status-badges/system-mastery)](https://codescene.io/projects/89864)

Module de M2 Architecture et Développement Logiciel Durable, Coda Dijon.

> Le parc tourne, personne n'ose toucher au code, et la direction demande une nouvelle fonctionnalité :
> *"Plus aucun dinosaure ne doit être ajouté ou déplacé dans une zone où il ne peut pas cohabiter avec les occupants."*

## Pré-requis
- [.NET 10](https://dotnet.microsoft.com/download)
- [Node.js 24](https://nodejs.org/)
- Un IDE avec des refactorings automatisés (Rider, Visual Studio ou VS Code avec C# Dev Kit)

## Lancer le parc
```bash
./src/run.sh
```

Sans `bash`, dans deux terminaux ouverts dans `src` :

```bash
dotnet run --project JurassicCode.API
```

```bash
cd jurassic-ui
npm ci
npm run dev
```

| Quoi | Où |
|---|---|
| Application | http://localhost:3000 |
| API et sa documentation | http://localhost:5080 |

## Lancer les tests
```bash
cd src
dotnet test JurassicCode.Tests
```

## Le contenu
| Dossier | Rôle |
|---|---|
| `src/JurassicCode` | le métier et l'accès aux données |
| `src/JurassicCode.API` | l'API |
| `src/JurassicCode.Tests` | les tests existants |
| `src/JurrassicCode.Console` | une console en VB.NET |
| `src/jurassic-ui` | le front en React |
| [`katas/trip-service`](katas/trip-service/README.md) | K1 : apprivoiser des dépendances globales |
| [`katas/nedry-fence`](katas/nedry-fence/README.md) | K2 : ajouter du code testé dans du code qui ne l'est pas |
| [`katas/ticket-office`](katas/ticket-office/README.md) | K3 : remplacer du code sans interruption |
| [`remediation`](remediation/README.md) | reprendre la main avec un agent : neuf étapes, un prompt et un rendu HTML par étape |
| [`slides`](slides/README.md) | le support de cours |

## L'historique Git est fictif
Les commits du parc, de janvier à décembre 2026, ont été **fabriqués pour le cours**. Leurs auteurs sont des personnages de *Jurassic Park* et *Jurassic World*, avec des adresses en `@ingen.example`. Les dates, les messages et les intentions sont inventés, mais le code évolue réellement d'un commit à l'autre.

Il s'explore comme celui d'un vrai projet : `git log`, `git blame`, `git bisect`, CodeScene.

## Origine
Le parc vient de l'atelier [Jurassic Code](https://github.com/ythirion/jurassic-code).

## Licence
Le contenu du cours est sous [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/deed.fr), le code sous MIT. Les éléments de tiers sont exclus : voir [`LICENSE`](LICENSE).
