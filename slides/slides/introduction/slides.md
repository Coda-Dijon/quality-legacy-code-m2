---
routeAlias: introduction
---

# Bienvenue sur Isla Nublar

<div class="grid grid-cols-[1fr_17rem] gap-12 items-center">

<div>

Le parc gère ses zones et ses dinosaures avec une application interne.

<v-clicks>

- Elle **tourne** en production
- Son auteur principal **est parti**
- Plus personne n'**ose** y toucher

</v-clicks>

<div v-click class="pancarte mt-6">Et la direction a une demande</div>

</div>

<Carte image="bienvenue.webp" />

</div>

---
layout: statement
---

# « Plus aucun dinosaure dans une zone où il ne peut pas cohabiter avec les occupants. »

La direction du parc

<!--
C'est LE fil rouge : toute la suite sert à livrer cette demande sans rien casser, et à le prouver.
-->

---

# Le chemin

<div class="grid grid-cols-2 gap-x-12 text-lg">

<div>

1. <Link to="module-1">Bienvenue au parc</Link>
2. <Link to="module-2">Le pipeline, avant de toucher au code</Link>
3. <Link to="module-3">La qualimétrie</Link>
4. <Link to="module-4">Discovery</Link>
5. <Link to="module-5">Où attaquer ?</Link>
6. <Link to="module-6">Les tests de caractérisation</Link>
7. <Link to="module-7">Les seams</Link>
8. <Link to="module-8">Sprout et Wrap dans le parc</Link>
9. <Link to="module-9">Strangler, avec l'IA</Link>
10. <Link to="module-10">Le dashboard</Link>
11. <Link to="module-11">Dette et culture qualité</Link>

</div>

<div>

<div class="bloc rouge">

### Trois katas, avant d'appliquer

- <Link to="kata-1">Trip Service</Link>
- <Link to="kata-2">La clôture de Nedry</Link>
- <Link to="kata-3">La billetterie</Link>

</div>

<div class="pancarte mt-6">S'entraîner petit, puis appliquer dans le parc</div>

</div>

</div>

---

# Comment on travaille

- On **mesure** avant de changer
- On **livre** souvent, même petit
- Dans le parc, l'IA est une équipière : elle propose, un outil vérifie, **l'équipe décide**
- Pendant les katas, **pas d'IA** : on apprend le geste avant de le déléguer
- Chaque équipe tient un **journal** : ce qu'on a demandé à l'IA, vérifié, rejeté

---
layout: atelier
enonce: Lancer le parc
lien: README.md
---

# Entre dans le parc

1. Formez les équipes, créez votre copie du dépôt
2. Lancez l'application et les tests
3. Faites le tour : zones, dinosaures, compatibilité

<div class="pancarte mt-6">Ne corrige rien, observe</div>

<!--
Ports : front 3000, API 5080.
Vérifier que chaque équipe a l'application ET les tests qui tournent avant d'avancer.
Préciser que l'historique Git est fictif, comme l'indique le README.
-->
