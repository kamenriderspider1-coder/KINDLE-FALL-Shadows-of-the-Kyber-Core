# VR controls and scene wiring

## Intended control map
Use an XR Interaction Toolkit Action-based XR Origin. Keep Meta's system button unbound to gameplay.

| Input | Default action |
|---|---|
| Right A | Interact / confirm |
| Right B | Jump |
| Right trigger | Select / grab |
| Right grip | Hold / manipulate |
| Right stick | Turn / rotate selected build piece |
| Right stick press | Comfort toggle |
| Left X | Character and inventory |
| Left Y | Planet map |
| Left trigger | Select |
| Left grip | Grab |
| Left stick | Locomotion |
| Left stick press | Sprint toggle |

## Hand tracking
Enable the OpenXR hand tracking feature and XR Hands subsystem. Add XR Hand Tracking Events and an XR Poke Interactor / XR Direct Interactor to each hand. Map pinch/select to the same UI select and grab actions as controller trigger/grip. Add an open-palm gesture recognizer before enabling the quick menu. Two-hand manipulation should use a two-hand grab transformer. Configure controller/hand interaction groups so controller interactors take priority when tracked controllers are present, then hand interactors when they are not. This scene-level wiring and automatic hand/controller handoff still needs implementation and headset testing.

## Workbench setup
1. Create a home workshop room and place a large table mesh.
2. Place a shelf/tablet mesh on the rear edge of the table.
3. Add a world-space Canvas to the tablet display. Set its event camera to the XR camera.
4. Add a ScrollRect with a vertical layout group to the catalog content.
5. Add Text elements for details and progress, plus a category Dropdown and material buttons.
6. Add FabricationWorkbench to the table. Assign catalog asset, manufacturing surface, finished-item anchor and table lights.
7. Add FabricationTabletUI to the tablet Canvas and wire its references.
8. Add BuildingPlacementController to the XR Origin. Set trackedRay to the active controller/hand ray and configure surface/obstruction layers.
9. Connect the finished-item pickup action to XR Grab Interactable. Connect the place action to ConfirmPlacement.
10. Add HomeSaveSystem to the home root and call SaveHome after each confirmed placement and LoadHome when the home loads.

## Catalog and asset pipeline
The 1,000 entries are generated definitions, not 1,000 unique art assets. Each item needs a prefab, thumbnail, dimensions, category placement rules, and tested interaction setup. Stream prefab/thumbnail assets by category using Addressables or an equivalent asynchronous asset provider. Never instantiate every prefab just to populate the catalog UI.

## Material behavior
Eternal Core Composite is represented by positive-infinity durability and an indestructible flag. All damage must route through PlaceableBuildingPart.ApplyDamage; direct destruction calls elsewhere would bypass the rule. This protects the object from game-authored damage, not editor deletion or external save-file tampering.
