# Registre de Suivi des Bugs — JUTRAX

**Projet :** JUTRAX (Battle Royale 3D Mobile — Unity 6)  
**Studio :** JTB STUDIOS  
**Dernière mise à jour :** Novembre 2026

---

## Légende des priorités
* **[CRITIQUE]** : Bloque le démarrage, fait crasher le jeu ou empêche de jouer.
* **[MAJEUR]** : Fonctionnalité cassée (tir qui ne touche pas, caméra dans un mur, bot bloqué).
* **[MINEUR]** : Décalage visuel UI, son trop fort/faible, détail esthétique.

---

## Bugs ouverts (À vérifier lors du premier test Unity 6)

| ID | Priorité | Module | Description du problème | Statut |
| :--- | :--- | :--- | :--- | :--- |
| **BUG-001** | `[MAJEUR]` | **Animation / Rig** | Vérifier l'alignement des mains du personnage Mixamo (`Ch08`, `Swat`, `Ch02`, `Ch28`) avec le modèle d'arme Quaternius en vue TPS. | `À tester` |
| **BUG-002** | `[MAJEUR]` | **Caméra / Décors** | Tester le `SphereCast` de `CameraController` dans les intérieurs étroits des maisons sahéliennes Krea AI. | `À tester` |
| **BUG-003** | `[MINEUR]` | **Mobile UI** | Vérifier la taille et l'espacement des boutons tactiles (`JUTRAX_MobileHUD`) sur l'écran du Google Pixel 8 Pro. | `À tester` |

---

## Bugs corrigés (Audit statique mobile)

| ID | Module | Correction appliquée | Commit |
| :--- | :--- | :--- | :--- |
| **FIX-001** | `CameraController` | Calcul de la position TPS depuis le pivot des épaules et exclusion des colliders du joueur. | `307228e` |
| **FIX-002** | `PlayerController` | Fusion de `HandleMovement` et `HandleGravity` en un seul appel `CharacterController.Move()`. | `307228e` |
| **FIX-003** | `MinimapController` | Remplacement de `FindObjectOfType` obsolète par `FindFirstObjectByType` pour Unity 6. | `307228e` |
| **FIX-004** | `AudioManager` | Ajout de sons procéduraux de secours pour éviter le silence avant l'import des fichiers `.wav`. | `5974b44` |
