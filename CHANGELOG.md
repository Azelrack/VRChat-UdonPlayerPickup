# Changelog

## 0.4.5
### Change
- Cleaned prefab config
- Updated naming conventions in CommonTools.

## 0.4.4 - Important fix for Allow Steal From Grab
### New
- Automated release pipeline.
### Fix
- Disabling "Allow Steal From Grab" would break all grab.
- Steal from grab tutorial was not properly toggled.

## 0.4.3 - Max Grab Scaling an grab fix
### New
- Added a "Max Grab Scaling" option to define a maximum size a which the grabbing point stops following the player height, to avoid creating titanic players grabbing the whole map issues, that can cause a lot of confusion to normal sized players.
### Fix
- When grabbing player from one of your own grabbing points, releasing the previous point would release the player from the new one.

## 0.4.2 - Fix for get free in VR
### New
- Added a simple debug scene.
### Change
- Using SizeUdonSharpBehaviour as the base of pickup scripts.
### Fix
- Get free threshold was always 1, meaning VR users would often not manage to get free from a grab.

## 0.4.1 - Fix for position offset
### Fix
- Grabbing someone would shift them up.

## 0.4.0 - Dynamic tutorial and adaptive follow speed
### New
- Dynamic tutorial that changes its features and description on start depending on pickup system config.
- Auto adapt follow velocity depending on distance between grabbed player and the bone to follow.
- If Allow Move To Get Free is enabled, GetFreeThreshold will always work even if world creator enters a wrong value.
### Change
- Disabling the system will set player free of any grabber.
### Fix
- Disabling the system with someone in hand could let them stuck.

## 0.3.0 - Grab size difference restriction and important fixes
### New
- Restrict pickup to a minimum size difference (default: grabber needs to be 40% bigger than their target to grab them).
### Change
- Common config stored in one behavior.
### Fix
- Grab contacts would resize to the size of the last player that changed size.
- Updating physics in FixedUpdate as it should.
- Double press and Foot pickup were not working.

## 0.2.1
### Fix
- Updated dependency to Common Tools to fix a missing assembly.

## 0.2.0 - UI Toggles & fixes
### New
- UI to control pickup system activation and consent to its various features.
- Added a dependency to a small package of tools I will use with most of my projects.
### Change
- Grabber now sends one network even by player being grabbed, to communicate the offset calculated on grabber's side.
### Fix
- When having different players in different grabbers, releasing one grabber would release all players.
- Latency could implact player offset calculation.

## 0.1.0 - Pickup basics
This is an early release with a few bugs and quirks, but pickup is functional!
### New
- Hand grab.
- Feet grab.
- Move to break grab.
- Keep grab offset.
- Steal players from grab.
- Throw players when releasing them.