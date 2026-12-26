# Kayıp Ada Kaşifleri

3D cartoon adventure and exploration game for children aged 7–9.

## Project targets
- Unity 6 + Universal Render Pipeline (URP)
- Android and iOS
- Turkish language; single-player and offline
- Third-person camera and touch joystick
- Local save progress

## First level: Gizemli Sahil
The young explorer wakes up on a sunny island beach, follows a jungle path, discovers clues and opens a treasure chest. The first objective introduces movement, exploration and interaction in a friendly, non-violent setting.

## Unity setup
1. On a supported computer, install Unity Hub and Unity 6.
2. Create a **3D (URP)** project.
3. Copy the repository's `Assets` folder into the Unity project.
4. Follow `Docs/FIRST_LEVEL.md` for scene setup.
5. Add a CharacterController to the player, assign the camera target and connect the UI joystick.
6. Build and test on Android/iOS.

**Important:** Unity Editor does not run natively on iPhone. You can manage this repository from your iPhone, but compiling and testing the Unity game requires a supported computer or a configured cloud-build workflow.

## Structure
- `Assets/Scripts/Player`: movement and camera
- `Assets/Scripts/Input`: mobile joystick
- `Assets/Scripts/Quest`: first objective and save data
- `Docs`: level design and setup notes

This repository starts with the project plan and initial code foundation. Art, animations, audio, prefabs and final scene assembly are subsequent milestones.
