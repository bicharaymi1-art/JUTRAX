# JUTRAX — Battle Royale 3D Mobile

**Studio :** JTB STUDIOS  
**Moteur :** Unity 6 (C#)  
**Plateforme cible :** Android (Optimise Mobile / Google Pixel)  
**Univers :** Sahelien realiste inspire du Tchad (Carte : *SAHEL*)

## Fonctionnalites integrees

- **Joueur & Camera (`Assets/Scripts/Player/`, `Camera/`) :** Deplacements debout/accroupi/allonge, saut, parachutage de debut de match (`ParachuteController`), camera hybride FPS/TPS anti-collision.
- **Combat & Equipement (`Weapons/`, `Inventory/`) :** Tir raycast, rechargement, grenades explosives (`GrenadeController`), trousses de soins (`MedkitInventory`), ramassage au sol.
- **Boucle Battle Royale & IA (`Game/`, `AI/`) :** Gestionnaire de match (`MatchManager`), zone de securite qui retrecit (`SafeZoneController`), compteur de kills (`KillTracker`), bots autonomes (`BotController`).
- **Interface Mobile & Outils (`UI/`, `Editor/`, `.github/workflows/`) :** Joysticks et boutons tactiles relies automatiquement (`MobileInputBridge`), assemblage 1-clic dans Unity Editor (`JutraxAutoSetup`, `JutraxMobileUISetup`) et build APK cloud GitHub Actions.
