# Development roadmap

## Milestone 1 — Greybox prototype (repository foundation)
- [x] Third-person CharacterController movement
- [x] Camera follow
- [x] Touch joystick
- [x] Clue and treasure triggers
- [x] Local progress save
- [x] Procedural first-scene builder
- [x] Mobile safe-area support
- [x] Basic mobile frame-rate defaults

## Milestone 2 — Playable vertical slice
- [ ] Import a licensed or original animated child explorer model
- [ ] Add idle, walk and run animation states
- [ ] Add island ambience and friendly interaction sounds
- [ ] Replace primitive meshes with optimized low-poly environment assets
- [ ] Add a start screen, pause menu and restart option
- [ ] Add a clear level-complete screen
- [ ] Test on real Android and iPhone devices

## Milestone 3 — Release preparation
- [ ] Accessibility: adjustable text size, volume and sensitivity
- [ ] Parent-facing privacy and safety review
- [ ] Performance and battery profiling
- [ ] Store icons, screenshots and age-rating declarations
- [ ] Android and iOS release builds and signing

## Current limitations
The repository currently contains source code and an Editor scene-generation tool, not a compiled game. Unity Editor is required to generate and test the scene. Device builds require the relevant Unity platform modules; iOS signing/export requires macOS and Xcode.
