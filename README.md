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
4. Wait for scripts to compile, then choose **Kayip Ada > Build Gizemli Sahil Scene** from the Unity menu.
5. Open `Assets/Scenes/GizemliSahil.unity` and press Play to test the greybox prototype.
6. Follow `Docs/BUILD_AND_TEST.md` for input settings and mobile build preparation.

**Important:** Unity Editor does not run natively on iPhone. You can manage this repository from your iPhone, but compiling and testing the Unity game requires a supported computer or a configured cloud-build workflow.

## Structure
- `Assets/Scripts/Player`: movement and camera
- `Assets/Scripts/Input`: mobile joystick
- `Assets/Scripts/Quest`: first objective and save data
- `Docs`: level design and setup notes

This repository contains the project plan, player movement, follow camera, touch joystick, clue/treasure quest logic, local save and an Editor tool that generates the first greybox scene. Polished art, animations, audio, final prefabs, device QA and store packaging remain future milestones.
