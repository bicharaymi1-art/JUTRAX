# JUTRAX — CAHIER DES CHARGES INTERNATIONAL V1.0

- **Studio :** JTB STUDIOS
- **Jeu :** JUTRAX
- **Genre :** Battle Royale 3D réaliste
- **Plateforme initiale :** Android
- **Moteur :** Unity 3D (C#)
- **Statut :** SPÉCIFICATION DE RÉFÉRENCE — EN COURS DE CONSTRUCTION

## 1. Vision générale
Créer un Battle Royale 3D original, réaliste, performant et accessible à l'international, ancré dans un univers sahélien inspiré du Tchad (carte **SAHEL** : villages, marchés, bases militaires fictives, oasis, dunes, camps abandonnés).

## 2. Capacité des parties
- Objectif compétitif final : 100 joueurs par partie (solo, duo, escouade).
- Bots pour entraînement et tests.
- Serveurs autoritaires, gestion des déconnexions/reconnexions et anti-triche.

## 3. Caméras et gameplay
- Modes FPS et TPS interchangeables en partie avec détection des obstacles (aucune vision à travers les murs).
- Postures : debout, accroupi, couché, sprint, saut.
- Tir, recul, rechargement, balistique, inventaire, ramassage et zone de sécurité.

## 4. Compatibilité Android
Trois profils graphiques (`GraphicsQualityManager`) :
- **Faible :** 30 FPS stables, priorité fluidité et compatibilité.
- **Moyen :** Compromis qualité / performances (60 FPS).
- **Élevé :** Qualité graphique supérieure (60 FPS, appareils recommandés).

## 5. Politique qualité (Portes de validation)
1. Analyse statique (`scripts/check_quality.py`).
2. Compilation Unity Editor.
3. Tests unitaires.
4. Tests d'intégration.
5. Tests de régression.
6. Tests réels sur Android (Google Pixel).
7. Tests réseau et charge.
