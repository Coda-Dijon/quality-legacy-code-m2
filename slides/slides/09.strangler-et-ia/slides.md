---
routeAlias: module-9
layout: section
module: 9
image: illustrations/liane.svg
---

# Strangler, avec l'IA

Remplacer `MoveDinosaur`, sans lâcher le volant.

---
layout: atelier
mode: Débat mouvant
---

# « Autant tout réécrire »

D'accord à gauche, pas d'accord à droite.

- Donne **un argument**, puis laisse la parole
- Tu peux **changer de côté** à tout moment

<!--
Relancer avec : et si le legacy faisait 20 lignes ? Et si l'IA réécrit tout pendant la nuit ? Et si personne ne connaît les règles ?
-->

---

# L'enthousiaste et le prudent

<div class="grid grid-cols-2 gap-8">

<div class="bloc rouge">

### L'enthousiaste

« Refais-moi ça, au propre. »

- Rapide, spectaculaire
- Quand est-ce **fini** ?
- Un legacy neuf, écrit par personne

</div>

<div class="bloc">

### Le prudent

« Comprenons, découpons, vérifions. »

- Une stratégie, un backlog
- Chaque étape a sa **preuve**
- L'équipe se **réapproprie** le produit

</div>

</div>

<div class="mt-6 text-sm">

D'après [Notre IA et nous contre le legacy](https://youtu.be/dE_y8bVsNLc), Benjamin Lacroix et Jordan Nourry, Touraine Tech

</div>

---

# Legacy Remediation

<Pipeline etapes="Discovery, Stratégie, Mikado, Backlog, Plan, Vérification, Kaizen" :actif="1" />

<v-clicks>

- **Stratégie** : l'agent questionne, l'équipe décide
- **Mikado** : les impacts se découvrent en essayant
- **Backlog** : vu par l'architecte, puis par le développeur, puis par **parcours utilisateur**
- **Plan** : relu **avant** la moindre ligne de code
- **Vérification** : par un outil, pas par l'avis du modèle
- **Kaizen** : une amélioration après chaque itération

</v-clicks>

---

# Où couper ?

<Vignette image="illustrations/liane.svg" />

<v-clicks>

- Le long d'un **bounded context**, pas d'une couche technique
- Une façade à la frontière : `IParkService` existe déjà
- Les mots du **nouveau** modèle ne copient pas ceux de l'ancien : on **traduit** à la frontière

</v-clicks>

<div v-click class="pancarte mt-8">CodeName reste dehors</div>

---
layout: atelier
solution: carnet/04-strategie.html
mode: Étape 4
enonce: 04-strategie.html
lien: remediation/04-strategie.md
---

# La stratégie, à deux cerveaux

1. Demande à ton agent de te **poser ses questions** avant de proposer
2. Discute, puis **décide** en équipe
3. Écris une **ADR** : contexte, décision, conséquences, options écartées
4. Essaie de **brancher la façade**, annule, et complète ton graphe Mikado

<!--
Questions que l'agent devrait poser : interruption tolérée ? retour en arrière ? qui appelle MoveDinosaur ? quelles bizarreries conserver ?
-->

---
layout: atelier
solution: carnet/06-backlog.html
mode: Étape 6
enonce: 06-backlog.html
lien: remediation/06-backlog.md
---

# Un backlog, trois regards

1. L'**architecte** : les grands blocs
2. Le **développeur** : la bonne taille, les dépendances
3. L'**utilisateur** : chaque story se livre et se montre

Entre deux passes, **critique** la précédente.

<div class="pancarte mt-6">Un seul parcours : « déplacer »</div>

<!--
Équipe en retard : partir de la passe « architecte » du carnet de référence.
La V1 ne montre rien avant la fin : c'est ce que la V3 corrige.
-->

---
layout: atelier
solution: carnet/07-plan.html
mode: Étape 7, revue croisée
enonce: 07-plan.html
lien: remediation/07-plan.md
---

# L'étape la plus dangereuse

Écris le plan de ta **première story**, puis échange-le avec une autre équipe.

- Quelle étape est la plus **risquée** ?
- Laquelle n'a **pas de preuve** de réussite ?
- Où peut-on **s'arrêter** ?

---

# Un plan vérifiable

| Vague | Vérifiable |
|---|---|
| « Refactorer le déplacement » | « `MoveDinosaur` passe par la façade, l'API répond comme avant » |
| « Ajouter des tests » | « Le double run ne trouve aucun écart, sur 200 dinosaures **vraiment déplacés** » |
| « Le code est propre » | « Le quality gate passe » |

<div v-click class="pancarte mt-6">Si l'agent peut dire « c'est fait » sans rien exécuter, le critère est mauvais</div>

---
layout: atelier
solution: correction/module-9:src/JurassicCode/Relocation.cs
mode: Étape 8
enonce: 08-verification.html
lien: remediation/08-verification.md
---

# Remplace MoveDinosaur

1. La **façade**
2. Le nouveau déplacement, avec **ton** modèle
3. Le **double run** : deux copies du parc, les mêmes déplacements, puis on compare
4. La **bascule**, et la release
5. Les **tests unitaires** du nouveau modèle

<div class="pancarte mt-6">Relis chaque plan avant de dire oui</div>

<!--
Le double run se fait dans les tests, sur deux bases distinctes.
Rappel de K3 : reproduire d'abord, corriger ensuite.
Équipe en retard : s'arrêter après l'étape 3, c'est un état livrable.
-->

---
layout: correction
---

# MoveDinosaur, avant et après

````md magic-move
```csharp
if (fromZone != null && toZone != null)
{
    string dinosaur = null;
    for (int j = 0; j < fromZone.DinosaurCodes.Count; j++)
    {
        if (fromZone.DinosaurCodes[j] == dinosaurName)
        {
            dinosaur = fromZone.DinosaurCodes[j];
            fromZone.DinosaurCodes.RemoveAt(j);
            break;
        }
    }
    if (dinosaur != null) { toZone.DinosaurCodes.Add(dinosaur); }
}
else { throw new Exception("Zones are closed or do not exist."); }
```

```csharp
public void Move(string dinosaur, string from, string to)
{
    var origin = park.Zones.GetValueOrDefault(from);
    var destination = park.Zones.GetValueOrDefault(to);

    if (origin is null || destination is not { AccessStatus: true })
        throw new Exception("Zones are closed or do not exist.");

    if (origin.DinosaurCodes.Remove(dinosaur)) destination.DinosaurCodes.Add(dinosaur);
}
```
````

<!--
La boucle qui cherche les deux zones est coupée dans la version d'origine.
Le bug du dinosaure inconnu est conservé exprès : on le corrige après la bascule.
Cette version travaille encore sur les entités : ton modèle viendra après, avec ses propres mots.
-->

---
layout: correction
---

# Deux parcs, les mêmes déplacements

```csharp
var (before, after) = (APark(), APark());
var legacy = new ParkService(before);
var candidate = new Relocation(after);

for (var i = 0; i < 500; i++)
{
    var (dinosaur, from, to) = ARandomMove();

    Assert.Equal(
        Outcome(() => legacy.MoveDinosaur(from, to, dinosaur)),
        Outcome(() => candidate.Move(dinosaur, from, to)));
    Assert.Equal(State(before), State(after));
}
```

<div v-click class="pancarte mt-3">On compare la réponse, et l'état du parc</div>

<!--
Outcome renvoie « ok » ou le message de l'exception. State liste les zones et leurs occupants.
Les déplacements tirés au hasard comprennent des zones fermées, des zones et des dinosaures inconnus. Fixer la graine pour pouvoir rejouer un échec.
-->

---
layout: correction
---

# Zéro écart, vraiment ?

<Ecran image="carnet-verification.webp" url="carnet/08-verification.html" lien="carnet/08-verification.html" class="w-[42rem]" />

<div v-click class="pancarte mt-5">Demande toujours ce que la preuve a exercé</div>

<!--
500 essais identiques, mais 35 déplacements réels : 318 sont refusés, 147 ne changent rien.
La preuve n'est pas fausse, elle est mince. On corrige le tirage, puis on relance avec la même graine.
C'est la même leçon qu'avec la couverture : exécuté ne veut pas dire vérifié.
-->

---
layout: atelier
solution: carnet/09-kaizen.html
mode: Étape 9
enonce: 09-kaizen.html
lien: remediation/09-kaizen.md
---

# Une rétro, avec l'agent

- Où as-tu dû **reprendre la main** ?
- Qu'est-ce qui lui **manquait** pour réussir ?
- Quelle consigne ajouter, et laquelle **enlever** ?

<div class="pancarte mt-6">Une seule amélioration. Un contexte trop chargé se paie aussi</div>

---
layout: correction
routeAlias: carnet
---

# Le carnet, au complet

<div class="grid grid-cols-[29rem_1fr] gap-7 items-center">

<Ecran image="carnet-index.webp" url="carnet/index.html" lien="carnet/index.html" />

<div>

Compare avec le tien :

- Quelle page a le plus **servi** ?
- Laquelle s'est révélée **fausse** ?
- Que donnerais-tu à quelqu'un qui **arrive** demain ?

</div>

</div>

<!--
Cliquer sur l'image pour ouvrir le carnet de référence. Ce n'est pas un corrigé unique : un autre découpage argumenté est recevable.
-->
