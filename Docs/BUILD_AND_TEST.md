# Unity prototype: build and test

## Generate the first scene
1. Open the Unity 6 URP project.
2. Copy this repository's `Assets` folder into the Unity project.
3. Wait for scripts to compile.
4. From the Unity menu choose **Kayip Ada > Build Gizemli Sahil Scene**.
5. Open `Assets/Scenes/GizemliSahil.unity` if it is not already open.
6. Press Play to test movement, clue trigger and treasure trigger.

## Important setup notes
- The editor tool creates a greybox prototype using Unity primitive meshes and built-in UI. Replace these with polished models, materials, animations and sound later.
- The scene builder uses Unity's legacy `UnityEngine.UI.Text` and `StandaloneInputModule`. If the project is configured exclusively for the new Input System, set **Active Input Handling** to **Both** in Player Settings, or replace the event input module with the Input System UI module.
- Add `GizemliSahil.unity` to Build Profiles / Build Settings before making a device build.
- For Android, install Android Build Support (SDK, NDK and OpenJDK) through Unity Hub.
- For iOS, Unity generates an Xcode project; final signing and App Store deployment require macOS with Xcode and an Apple developer setup.

## Current prototype scope
Implemented: player movement, follow camera, touch joystick, clue and treasure trigger zones, local completion save, procedural greybox scene generator.

Not yet implemented: character animation, polished 3D art, sound, menus, accessibility settings, localization options, QA and store packaging.
