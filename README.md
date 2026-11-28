# JUTRAX — Battle Royale 3D Mobile
**Studio :** JTB STUDIOS  
**Moteur :** Unity 3D (C#)  
**Plateforme cible :** Android (Optimisé Mobile / Google Pixel)  
**Univers :** Sahélien réaliste inspiré du Tchad (Carte : *SAHEL*)

## Architecture actuelle (Phase 1 & 2)
- `Assets/Scripts/Game/` : Boucle de match (`MatchManager`), inscription (`MatchParticipant`), tempête/zone (`SafeZoneController`).
- `Assets/Scripts/Player/` : Déplacements et postures (`PlayerController`), santé (`HealthController`), visuels FPS/TPS (`PlayerVisualController`).
- `Assets/Scripts/Camera/` : Caméra hybride FPS/TPS avec anti-collision (`CameraController`).
- `Assets/Scripts/Weapons/` : Balistique raycast, recul/cadence et rechargement (`WeaponController`, `IDamageable`).
- `Assets/Scripts/Inventory/` : Inventaire et ramassage au sol (`InventoryController`, `PickupInteractor`, `PickupController`).
- `Assets/Scripts/UI/` : HUD sans allocation mémoire (`HUDController`) et contrôles tactiles (`MobileJoystick`, `MobileLookJoystick`, `MobileActionButton`).
- `Assets/Scripts/AI/` : Bots d'entraînement et de test (`BotController`).

## Documentation
- [Cahier des Charges International V1.0](docs/CAHIER_DES_CHARGES_V1.md)
- [Guide d'Assemblage Unity Editor](docs/GUIDE_ASSEMBLAGE_UNITY.md)
