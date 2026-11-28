# JUTRAX — CAHIER DES CHARGES INTERNATIONAL V1.1 (CROSS-PLATFORM)

- **Studio :** JTB STUDIOS
- **Jeu :** JUTRAX
- **Genre :** Battle Royale 3D réaliste
- **Plateformes cibles :** Android, Apple (iOS / iPadOS / macOS) et PC (Windows) — Cross-Play simultané
- **Moteur :** Unity 3D (C#)

## 1. Vision générale
Créer un Battle Royale 3D original, réaliste, performant et accessible à l'international, ancré dans un univers sahélien inspiré du Tchad (carte **SAHEL** : villages, marchés, bases militaires fictives, oasis, dunes, camps abandonnés).

## 2. Capacité des parties & Cross-Play
- Objectif compétitif final : 100 joueurs par partie (solo, duo, escouade).
- **Jeu multiplateforme simultané (Cross-Play) :** Joueurs Android, Apple (iOS/macOS) et PC réunis sur des serveurs autoritaires unifiés.
- Adaptation automatique des entrées (`CrossPlatformManager`) : contrôles tactiles sur mobile, clavier/souris sur PC et Mac.

## 3. Caméras, gameplay et compatibilité
- Modes FPS et TPS avec détection des obstacles (aucune vision à travers les murs).
- Postures, balistique, véhicules 4x4, zone de sécurité et 3 profils graphiques Android (`GraphicsQualityManager`).
- Politique qualité stricte par portes de validation (`scripts/check_quality.py`).
