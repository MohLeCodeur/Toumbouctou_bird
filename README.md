# 🦅 Tombouctou Bird - Unity 6.5

Un clone personnalisé de Flappy Bird développé sous Unity 6.5, arborant un thème désertique inspiré de Tombouctou avec des mécaniques de jeu avancées et un système audio dynamique.

![Aperçu de Tombouctou Bird](readme.png)

## 🎮 Fonctionnalités

- **Thème Tombouctou & Désert** : Décor avec mosquée du désert, couleurs dorées/orangées et éléments d'interface style briques de terre.
- **Cycle Jour/Nuit Dynamique** : Teinte progressive du ciel en temps réel selon votre score (Jour $\rightarrow$ Crépuscule $\rightarrow$ Nuit $\rightarrow$ Aube).
- **Physique de Vol & Sensations** :
  - Inclinaison dynamique du faucon basée sur sa vitesse verticale.
  - Limites de hauteur minimale (sol) et maximale pour empêcher la triche.
  - Secousse de caméra (Camera Shake) immersive en cas de défaite.
- **Difficulté Progressive** : Les tuyaux accélèrent et apparaissent plus rapidement au fur et à mesure que le score augmente.
- **Interface Complète (UI)** :
  - Bouton **Accueil** en fin de partie pour revenir proprement au menu de départ.
  - Bouton de **Sourdine rapide** (Mute) dans le coin supérieur de l'écran.
  - Panneau de **Paramètres** avec gestion des volumes, effacement du record et bouton de fermeture.
- **Gestion Audio Avancée** :
  - Musique de fond d'ambiance qui ne démarre qu'au clic sur Play et s'arrête lors de la défaite ou du retour au menu.
  - Contrôle séparé du volume de la Musique et des Bruits (SFX) par tranches de 25% (0% $\rightarrow$ 100%).
- **Bouton Quitter Standalone** : Option dans les paramètres pour fermer proprement le jeu (utile pour les builds Windows plein écran).

## 🛠️ Outils utilisés
- Unity 6.5
- Langage C#

## 🚀 Comment jouer
- Appuyez sur la **Touche Espace** ou **Cliquez** (ou touchez l'écran sur mobile) pour faire sauter le faucon.
- Évitez les obstacles dans le désert.
- Tentez de battre votre meilleur score (sauvegardé automatiquement) !
