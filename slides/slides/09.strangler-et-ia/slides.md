---
routeAlias: module-9
layout: section
module: 9
image: serpent.webp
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

<Pipeline etapes="Discovery, Stratégie, Backlog, Plan, Exécution, Kaizen" :actif="1" />

<v-clicks>

- **Stratégie** : l'agent questionne, l'équipe décide
- **Backlog** : vu par l'architecte, puis par le développeur, puis par **parcours utilisateur**
- **Plan** : relu **avant** la moindre ligne de code
- **Exécution** : vérifiée par un outil, pas par l'avis du modèle
- **Kaizen** : une amélioration après chaque itération

</v-clicks>

---

# Où couper ?

<v-clicks>

- Le long d'un **bounded context**, pas d'une couche technique
- Une façade à la frontière : `IParkService` existe déjà
- Les mots du **nouveau** modèle ne copient pas ceux de l'ancien : on **traduit** à la frontière

</v-clicks>

<div v-click class="pancarte mt-8">CodeName reste dehors</div>

---
layout: atelier
---

# La stratégie, à deux cerveaux

1. Demande à ton agent de te **poser ses questions** avant de proposer
2. Discute, puis **décide** en équipe
3. Écris une **ADR** : contexte, décision, conséquences, options écartées
4. Découpe le backlog du parcours **« déplacer »**

<!--
Fournir la passe « architecte » du backlog si l'équipe tarde.
Questions que l'agent devrait poser : interruption tolérée ? retour en arrière ? qui appelle MoveDinosaur ? quelles bizarreries conserver ?
-->

---
layout: atelier
mode: Revue croisée
---

# L'étape la plus dangereuse

Échange ton plan avec une autre équipe.

- Quelle étape est la plus **risquée** ?
- Laquelle n'a **pas de preuve** de réussite ?
- Où peut-on **s'arrêter** ?

---

# Un plan vérifiable

| Vague | Vérifiable |
|---|---|
| « Refactorer le déplacement » | « `MoveDinosaur` passe par la façade, l'API répond comme avant » |
| « Ajouter des tests » | « Le double run ne trouve aucun écart sur 500 déplacements » |
| « Le code est propre » | « Le quality gate passe » |

<div v-click class="pancarte mt-6">Si l'agent peut dire « c'est fait » sans rien exécuter, le critère est mauvais</div>

---
layout: atelier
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
layout: atelier
mode: Kaizen
---

# Une rétro, avec l'agent

- Où as-tu dû **reprendre la main** ?
- Qu'est-ce qui lui **manquait** pour réussir ?
- Quelle consigne ajouter, et laquelle **enlever** ?

<div class="pancarte mt-6">Une seule amélioration. Un contexte trop chargé se paie aussi</div>
