# Udon Player Pickup
Scripts and prefab to allow players to pickup each others, with a few extra options and features!

Current state of the repository is under development, early releases are available, but a few quirks and bugs are to be expected!

**I do not vibecode, this project is hand made.**

You can try most of my systems by visiting [this world](https://vrchat.com/home/world/wrld_9948e85d-6a70-4449-9058-4839076c7f1f).

# Planned features

## Done
- [X] Hand grab
- [X] Feet grab
- [X] Grabbed player can break free by moving
- [X] Steal players from another's grab
- [X] Consent to be grabbed
- [X] Consent to grab
- [X] Throw players when releasing them
- [X] Editor option to restrict grab relative to size
- [X] Info UI presenting controls and settings
- [X] Increase follow velocity depending on distance between player and the bone to follow

## To Do
- [ ] Adapt the offset to the grabber's limb rotation
- [ ] Make picked up players rotate based on the grabber's limb rotation
- [ ] Allow world creator to chose between grab and use input to avoid collision with other features
- [ ] Make throwing players easier
- [ ] Attach grabbed player to a bone
- [ ] 日本語訳

# Installation
## Requirements
- Unity 2022.3.22f1.
- VRChat world SDK 3.10.6.

## Steps
1. Add the [package](https://azelrack.github.io/VRChat-AzelVPMListing/) to VRChat Creator Companion.
   - Alternatively you can download the latest release and import the .unitypackage in your project, before jumping to step 3.
2. In the "Manage Project" button on your world project, add the Udon Player Pickup package.
3. Load your project and wait for the new packages to be installed.
3. In Runtime -> Prefabs -> Drag N Drop Install -> drag and drop in your scene the Full Install or the no feet pickup variant.

And that's all, your pickup system is ready to use!

# How to use ?
<img width="1571" height="662" alt="image" src="https://github.com/user-attachments/assets/8f86f87a-3c29-4226-930f-3f0947e548dd" />

## In VR
Use the grab gesture of your controllers to pickup a player, double grab to pick them up with your feet instead, if feet grabbers are installed on world.

## In desktop
Desktop players can use left and right mouse clicks, but since the pickup works based on your avatar's hand position, it won't work well, except maybe if you use webcam tracking with one hand and click on your mouse with the other hand (sorry but desktop pickup is not really a priority at the moment!).

# Debug
As only the local player can move himself, the pickup system relies on network events, **you cannot properly test it in the editor**, even with VRC's ClientSim.

That means testing it will require using the Build & Test/Reload and VRC Quick launcher to have full clients with a local context.
