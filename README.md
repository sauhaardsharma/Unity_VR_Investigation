# VR Accident Investigation
Unity Version: 6000.3.9f1

## Scenario
A worker has been injured at a hydraulic press station.
Investigate the scene, find all 5 evidence points, and identify the root cause.

## Controls (XR Device Simulator)
| Action | Key |
|---|---|
| Look around | Mouse |
| Move | W, A, S, D |
| Move Up/Down | Q, E |
| Toggle HMD/Controller | U / T / Y |
| Trigger (Interact) | Left Mouse Click |
| Grip (Inspect object) | G + Mouse Move |
| Cursor Lock | \ |

## Investigation Flow
1. Scene starts with an Intro panel explaining the scenario
2. Press Start to begin
3. Explore the warehouse and find 5 evidence points:
   - Missing Safety Guard (Hydraulic Press)
   - Oil Spill on Floor (Tipped Barrel)
   - Damaged PPE (Work Glove on shelf)
   - Overdue Maintenance Log (Clipboard on workbench)
   - Tampered Electrical Panel (Wall panel)
4. Interact with each using the ray pointer + trigger
5. Clipboard and Glove can be picked up and inspected (G + mouse)
6. Once all 5 found, Conclude panel appears
7. Select the correct root cause from 4 options
8. Incorrect = retry after 3 seconds
9. Correct = Investigation Complete + Restart option

## Packages Used
- XR Interaction Toolkit
- OpenXR Plugin
- XR Plugin Management
- TextMeshPro