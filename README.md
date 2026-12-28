# Granny3

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Granny3/)**

A 3D horror-style escape game built in Unity for mobile. Explore the house with on-screen joystick controls, complete the level objective, and avoid the enemy patrolling the rooms.

## Gameplay / Features

- Main menu, level selection and gameplay scenes
- Virtual joystick and touch-field controls for movement and camera (`Joystick`, `FixedTouchField`, `CameraControls`)
- Enemy AI that patrols/chases with rotation and speed settings (`Enemy`)
- Objective-based level flow with pause, restart, level-complete and level-fail dialogs (`GameManager`)
- Quality settings (high/medium/low) and sound options in the menu
- Large 3D environment: house meshes, materials, animations, terrain and water

## Tech Stack

- Unity 2018.3.1f1 (older Unity version — expect upgrade prompts in newer editors)
- C#
- TextMesh Pro, Unity Ads, Unity Purchasing, Analytics

## Project Structure

- `Assets/Scripts — GameManager, Enemy, joystick controls, menus`
- `Assets/Scenes — MainMenu, LevelSelection and GamePlay`
- `Assets/Meshs, Assets/Materials, Assets/Images — environment art`
- `Assets/Sounds, Assets/AnimatorController — audio and animation`

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/ahsan-rana007/Granny3.git
   ```
2. Open the project folder in Unity Hub with the editor version listed above.
3. Open `Assets/Scenes/MainMenu.unity` (the first scene in Build Settings) and press Play.
4. For an Android build, switch the platform in Build Settings and configure your own signing keystore (keystores are not included in this repo).

## Notes

- Built on an older Unity version, so newer editors may show package/dependency resolution errors until the project is updated.
- No ad IDs or signing keystore are included; configure your own ads and signing before publishing.
