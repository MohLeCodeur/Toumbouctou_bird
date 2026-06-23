# 🦅 Documentation Technique - Tombouctou Bird

Ce document rassemble tous les détails de conception, d'architecture de code et d'implémentation de **Tombouctou Bird** (Unity & C#). Il est structuré de façon à vous servir de guide complet pour préparer une présentation orale ou écrite de votre projet (rapport de projet, diapositives, démonstration).

---

## 1. Fiche d'Identité du Projet (Le Pitch)

* **Nom du projet** : Tombouctou Bird
* **Concept** : Un jeu d'adresse en 2D basé sur la boucle de gameplay classique de *Flappy Bird*, entièrement personnalisé avec un thème culturel et désertique centré sur la ville historique de Tombouctou (Mali) et l'envol majestueux d'un faucon.
* **Moteur de jeu** : **Unity 6.5** (Universal Render Pipeline - URP 2D)
* **Langage de programmation** : **C#** (C-Sharp)
* **Public cible** : Tout public (jeu d'arcade occasionnel, mobile ou PC)
* **Objectif** : Naviguer avec le faucon à travers les obstacles du désert, accumuler le plus haut score possible, tout en découvrant un cycle de temps dynamique (jour/nuit) et en personnalisant son confort avec des options audio avancées.

---

## 2. Choix Technologiques & Outils

* **Unity 6.5** : Utilisation des fonctionnalités modernes du moteur, notamment la physique 2D, les générateurs d'événements et le système d'interface utilisateur (UGUI).
* **C# Orienté Objet** : Structuration propre en scripts composants (`MonoBehaviour`) pour assurer une communication fluide et découplée (séparation des rôles entre le joueur, le gestionnaire de jeu, l'audio, et les générateurs d'obstacles).
* **Universal Render Pipeline (URP) 2D** : Permet de gérer efficacement le rendu des sprites 2D et d'appliquer des filtres de teintes dynamiques pour simuler le cycle jour/nuit.
* **Persistence locale (PlayerPrefs)** : Sauvegarde instantanée et persistante du meilleur score (HighScore) et des volumes choisis par l'utilisateur.

---

## 3. Architecture des Scripts (C#)

Le projet s'appuie sur 5 scripts clés interagissant de façon synchrone :

```mermaid
graph TD
    GameManager[GameManager.cs] -->|Contrôle les états du jeu| Player[Player.cs]
    GameManager -->|Gère la vitesse globale| Pipes[Pipes.cs]
    GameManager -->|Gère les éléments d'interface| Canvas[Canvas UI]
    Spawner[Spawner.cs] -->|Instancie| Pipes
    Player -->|Déclenche la mort| GameManager
    Parallax[Parallax.cs] -->|Fait défiler le décor| Background[MeshRenderer Décor]
```

### 1. `Player.cs` (Physique & Contrôles du Faucon)
* **Gravité personnalisée** : Applique une force verticale descendante constante, compensée par des impulsions instantanées (sauts) lors d'un clic de souris, de la barre d'espace ou d'un écran tactile.
* **Rotation dynamique** : Le faucon s'incline doucement vers le haut lorsqu'il s'envole et plonge vers le bas lors de sa chute, en interpolant son angle de rotation via `Mathf.LerpAngle` selon sa vitesse verticale.
* **Contraintes strictes** : Bloque le joueur au sommet de l'écran pour éviter la triche (clamping à `Y = 5.5f`) et détecte la collision avec le sable (sol à `Y = -3.2f`) pour provoquer le Game Over sans nécessiter de colliders lourds.

### 2. `GameManager.cs` (Le Cœur du Système)
* **Machine d'états simplifiée** : Gère l'Accueil, le Gameplay et le Game Over.
* **Day/Night Cycle** : Calcule la couleur ambiante du décor en fonction du score. Le ciel passe de chaud (jour) à bleu crépuscule (soir), puis bleu nuit sombre, pour se lever à nouveau en aube pêche.
* **Audio double canal** : Gère une source dédiée à la musique d'ambiance et une autre pour les effets sonores (saut, point marqué, crash) afin de pouvoir moduler les volumes indépendamment.
* **Correction du bug d'interface** : Utilise une coroutine à trame différée (`RestoreUIWithDelay`) pour réactiver les boutons du Game Over. Cela évite que le clic sur le bouton "RETOUR" des paramètres ne clique par transparence sur le bouton "ACCUEIL" en arrière-plan.

### 3. `Pipes.cs` & `Spawner.cs` (Obstacles Progressifs)
* **Difficulté adaptative** : Le gestionnaire ajuste la vitesse des tuyaux (`Pipes.cs`) et le taux d'apparition (`Spawner.cs`) au fur et à mesure que le score augmente. Plus vous marquez de points, plus les obstacles avancent vite (augmentation progressive jusqu'à +4.0f) et plus ils apparaissent rapidement (descend jusqu'à un intervalle minimal de 0.8s).

### 4. `Parallax.cs` (Immersion)
* Décale en continu l'offset de la texture du décor en fonction du temps (`Time.deltaTime`) pour créer une illusion de mouvement vers l'avant à l'infini.

---

## 4. Fonctionnalités Phares pour la Présentation

Voici les points clés à mettre en avant lors de votre démo :

### 🌟 1. L'adaptation culturelle (Le Thème)
* Contrairement au Flappy Bird vert d'origine, le jeu arbore un style sablonneux inspiré de Tombouctou. Le faucon remplace le petit oiseau jaune et doit naviguer à travers des vestiges et des manuscrits anciens.

### 🌓 2. Le Cycle Temporel selon le Score
* C'est une mécanique de progression visuelle forte. Le jeu félicite le joueur pour ses performances non seulement par un chiffre, mais par une évolution esthétique de son environnement (le ciel s'assombrit puis se lève au fil du score).

### 🎛️ 3. Le Panneau de Paramètres Avancé
* **Gestion séparée** : Permet au joueur de couper la musique tout en gardant les effets de saut, ou inversement, en cyclant les volumes (`0% -> 25% -> 50% -> 75% -> 100%`).
* **Ergonomie** : Ajout d'une sourdine globale rapide sur le jeu (bouton 🔊/🔇) et d'un bouton de réinitialisation du record.
* **Support Standalone** : Ajout d'un bouton "Quitter" pour fermer proprement le jeu s'il est exécuté hors de l'éditeur en plein écran.

### 💥 4. Le Camera Shake (Secousse d'Impact)
* Lors d'une collision, l'appareil photo subit une secousse rapide calculée dynamiquement par rapport au temps réel du système. Cela procure un retour visuel puissant au joueur lors du crash.

---

## 5. Structure Suggérée pour vos Diapositives (Présentation)

1. **Introduction** (Titre, Auteur, Thème du jeu).
2. **Le But du Jeu** (Gameplay classique revisité dans le désert malien).
3. **Défis Techniques surmontés** :
   - Gestion des conflits d'interface sous Unity (le bug de clic par transparence résolu par coroutine).
   - Séparation des flux audio (Musique vs SFX).
4. **Mécaniques de Progression** :
   - Courbe de difficulté adaptative (accélération des obstacles).
   - Cycle Jour/Nuit lié au score.
5. **Démonstration en Direct** (Lancer le jeu, montrer les paramètres, le mute, le record et le Game Over).
6. **Conclusion & Perspectives** (Ajout de skins de faucons, nouveaux types d'obstacles, leaderboard en ligne).
