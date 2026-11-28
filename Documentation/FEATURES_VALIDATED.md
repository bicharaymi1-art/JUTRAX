# Registre des Fonctionnalités Validées — JUTRAX

**Projet :** JUTRAX (Battle Royale 3D Mobile — Unity 6)  
**Studio :** JTB STUDIOS

---

## Légende des statuts
* **`[CODE PRÊT]`** : Script C# écrit, audité et poussé sur GitHub (en attente du test en jeu Unity 6).
* **`[VALIDÉ PC]`** : Testé et fonctionnel dans l'éditeur Unity 6.
* **`[VALIDÉ ANDROID]`** : Testé et fluide (60 FPS) sur Google Pixel 8 Pro.

---

## 1. Joueur, Caméra & Animations

| Fonctionnalité | Fichier(s) | Statut |
| :--- | :--- | :--- |
| Déplacements (Marche, Sprint, Accroupi, Allongé, Saut) | `PlayerController.cs` | `[CODE PRÊT]` |
| Caméra hybride FPS / TPS anti-traversée des murs | `CameraController.cs`, `PlayerVisualController.cs` | `[CODE PRÊT]` |
| Parachutage de début de match (Chute libre + Ouverture) | `ParachuteController.cs` | `[CODE PRÊT]` |
| Roster officiel de 4 personnages réalistes + Animations | `Ch08`, `Swat`, `Ch02`, `Ch28` + `Idle/Run/Dying` | `[CODE PRÊT]` |

## 2. Combat, Armes & Survie

| Fonctionnalité | Fichier(s) | Statut |
| :--- | :--- | :--- |
| Tir Raycast, munitions et rechargement | `WeaponController.cs`, `IDamageable.cs` | `[CODE PRÊT]` |
| Grenades explosives avec dégâts de zone | `GrenadeController.cs` | `[CODE PRÊT]` |
| Trousses de soins (Medkits) et ramassage au sol | `MedkitInventory.cs`, `MedkitPickup.cs` | `[CODE PRÊT]` |
| Inventaire d'armes et ramassage interactif | `InventoryController.cs`, `PickupInteractor.cs` | `[CODE PRÊT]` |

## 3. Boucle Battle Royale, IA & Audio

| Fonctionnalité | Fichier(s) | Statut |
| :--- | :--- | :--- |
| Gestionnaire de match et compteur de survivants | `MatchManager.cs`, `MatchParticipant.cs` | `[CODE PRÊT]` |
| Zone de sécurité qui rétrécit (Safe Zone) | `SafeZoneController.cs`, `SafeZoneVisual.cs` | `[CODE PRÊT]` |
| Intelligence artificielle des bots (Patrouille, Tir, Repli) | `BotController.cs` | `[CODE PRÊT]` |
| Compteur d'éliminations (Kills) | `KillTracker.cs` | `[CODE PRÊT]` |
| Audio spatial 3D et synthétiseur SFX de secours | `AudioManager.cs` | `[CODE PRÊT]` |

## 4. Interface Mobile & Outils Éditeur

| Fonctionnalité | Fichier(s) | Statut |
| :--- | :--- | :--- |
| Joysticks et boutons tactiles + Pont automatique | `MobileJoystick.cs`, `MobileInputBridge.cs` | `[CODE PRÊT]` |
| Assemblage 1-clic Scène, Animator, Bots et HUD | `JutraxAutoSetup.cs`, `JutraxMobileUISetup.cs` | `[CODE PRÊT]` |
| Compilation Android APK dans le cloud | `.github/workflows/build-android.yml` | `[CODE PRÊT]` |
