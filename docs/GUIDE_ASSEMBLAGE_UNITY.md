# Guide d'Assemblage Unity Editor — JUTRAX (Phase 2)

Suis cet ordre exact dès que tu ouvres le projet sur ton PC pour valider les **Portes 2 (Compilation)** et **6 (Test réel Android)**.

## 1. Hiérarchie de la scène de test (`Test_Sahel_Arena`)

1. **Sol (`Terrain` ou `Plane`)**
   - Scale : `(20, 1, 20)` (arène de 200 × 200 m).
   - Ajouter quelques cubes comme obstacles/abris pour tester la caméra anti-murs.

2. **Systèmes de Jeu (`GameSystems` - GameObject vide)**
   - Ajouter `MatchManager` :
     - `Minimum Players` : `2`
     - `Countdown Duration` : `5` (rapide pour les tests)
     - `Auto Start When Ready` : `Coché`
   - Ajouter `SafeZoneController` :
     - `Initial Radius` : `100`
     - `Final Radius` : `10`
     - `Wait Between Phases` : `15`
     - `Shrink Duration` : `20`

3. **Joueur (`Player` - Capsule avec `CharacterController`)**
   - Composants à ajouter :
     - `PlayerController`
     - `HealthController`
     - `MatchParticipant`
     - `InventoryController`
     - `PickupInteractor`
     - `PlayerVisualController`
   - Enfant `WeaponHolder` -> enfant `Rifle` (avec `WeaponController`, glisser la `Main Camera` dans `Aim Camera`).
   - Glisser `Rifle` dans `InventoryController`.

4. **Caméra (`CameraRig` - GameObject vide)**
   - Ajouter `CameraController`.
   - Glisser `Player` dans `Player` et `Main Camera` dans `Camera Transform`.

5. **Bots d'entraînement (`Bot_01`, `Bot_02`...)**
   - Créer une Capsule (`CharacterController`), ajouter `HealthController`, `MatchParticipant` et `BotController`.
   - Dupliquer 3 ou 4 fois autour de la carte.

6. **Interface Tactile (`Canvas`)**
   - Ajouter `HUDController` et relier les textes (`AliveCountText`, `MatchStateText`, `CountdownText`, `MatchResultText`, `HealthText`, `AmmoText`).
   - Relier `MobileJoystick` (déplacement), `MobileLookJoystick` (caméra) et `MobileActionButton` (Tir, Saut, Accroupir, Recharger, Caméra FPS/TPS).

## 2. Checklist de validation avant Build APK (Google Pixel)
- [ ] Aucune erreur rouge dans la Console Unity (Porte 2).
- [ ] Lancer le mode Play : le compte à rebours démarre automatiquement dès que le joueur et les bots sont actifs.
- [ ] Tester la vue TPS contre un cube : la caméra s'approche sans traverser le mur.
- [ ] Tirer sur un bot : ses PV baissent, il est éliminé à 0 PV, et `SURVIVANTS` diminue.
- [ ] Compiler en APK (`File > Build Settings > Android > Build`) et installer sur le Google Pixel (Porte 6).
