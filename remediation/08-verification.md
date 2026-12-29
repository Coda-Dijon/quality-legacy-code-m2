# Étape 8 : Exécution et vérification

> Le nouveau répond-il comme l'ancien ?

| | |
|---|---|
| **Entrée** | `carnet/07-plan.html`, validé par l'équipe |
| **Rendu** | `carnet/08-verification.html` |
| **Ce que tu sauras** | une preuve chiffrée, et ses limites |

## Prompt
```text
Exécute carnet/07-plan.html, une tâche à la fois.
Après chaque tâche : build, tests, puis arrête-toi pour notre relecture.
Ne modifie jamais un test existant pour le faire passer.
Si un comportement te surprend, note-le et conserve-le.

Écris carnet/08-verification.html à partir des sorties réelles du double run :
1. nombre d'essais et d'écarts, avec la graine utilisée
2. répartition des essais : refusés, acceptés sans effet, vraiment effectués
3. ce qui est comparé, et ce qui ne l'est pas
4. chaque écart, avec sa cause
5. la décision : basculer ou non

Pars de remediation/carnet/gabarit.html et respecte ses règles.
```

## Vérifie
- [ ] Casse volontairement le nouveau code : le double run le voit-il ?
- [ ] Relance avec la même graine : mêmes chiffres ?
- [ ] Combien d'essais testent vraiment le cas principal ?

Corrige le rendu, puis fais un commit.

[Étape 9 : Kaizen](09-kaizen.md)
