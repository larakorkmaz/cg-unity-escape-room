# The Locked Room — Phase 2B

Open the project in Unity 6000.3.21f1 and load `Assets/Scenes/EscapeRoom.unity`. The original SampleScene is still available. EscapeRoom is the only scene enabled in the shared build settings.

## Play test

1. Press Play and click inside the Game view to capture the mouse. Press Esc to release it and click to resume.
2. Walk with WASD and look around with the mouse. Check that the walls, door, table and shelves block movement.
3. Approach the table on the left. Aim the white dot at the coral cube and press E. Its description should replace the prompt for two seconds. Repeat for the jade orb and the brass cylinder on the right shelf.
4. Look away or walk more than 2.5 meters from the surface. The prompt should disappear. Aim at the exit and press E to see the locked message. The door stays locked and the three placeholders do not change state.
5. Turn right from the starting position and inspect the treasure chest. It should stay locked. Read the brass-framed clue above the table.
6. Try the Sun first. It should flash red for 0.7 seconds. Then press E on each wall symbol in order, facing the exit as your reference: Moon on the left, Sun on the right between the chest and shelves, Star on the back wall. Correct symbols stay green. A wrong or repeated choice clears progress and lets you retry immediately.
7. Check that the lid stays closed when the last symbol turns green. Inspect the chest to open it. The gold key appears on the tray when the lid finishes opening.
8. Before collecting the key, try the door again. It should stay locked. Return to the chest, look down at the key and press E. The key disappears and “Exit key collected” appears for two seconds.
9. Aim at the exit door and press E. The door swings outward. Walk through the doorway to see “You Escaped!”.
10. Press R on the victory screen. Click inside Game again and check that the symbols, chest, key and door have reset.

## How it works

The Symbol Puzzle scene object stores the three symbol renderers in solution order. SymbolPuzzle compares each selection with the next renderer in that list. A match changes the material to green and advances the index. A mistake resets the index and briefly turns the selected symbol red. The clue uses separate renderers so its colors stay fixed.

- FirstPersonController reads the Input System keyboard and mouse. The player rotates horizontally and the child camera tilts vertically. Normalizing movement keeps diagonal speed constant. CharacterController.SimpleMove handles gravity and collisions.
- CameraInteraction casts a ray along the camera's forward axis after movement. Only the first hit counts. Inspectable stores the text for that object, including when a child collider such as the handle is hit.
- The last frame of Open Lid calls RevealKey. CameraInteraction stores one inventory flag, hasExitKey. Taking the key allows E to trigger the door Animator. Crossing into the exit zone stops movement and displays the restart prompt. R reloads EscapeRoom, which resets the scene and inventory.
- The URP scene uses a directional fill, warm point lights over the table and door, and a spotlight aimed at the shelves. The materials use URP Lit. The project uses Linear color, Force Text and Visible Meta Files.

For a browser test, install Web Build Support for this Editor version in Unity Hub. Select Web in File > Build Profiles, switch platform and use Build And Run. Click inside the game before testing mouse look.

## Computer Graphics requirements demonstrated

| Topic | Evidence in the project |
| --- | --- |
| 3D modeling and UV mapping | The project author modeled and UV-unwrapped the chest in Blender. The original [Chest.blend](SourceArt/Chest/Chest.blend) sits outside Assets to avoid a second Unity import. [Chest.fbx](Assets/Models/Chest/Chest.fbx) supplies the two meshes. |
| PBR materials | URP Lit uses the sRGB wood diffuse map and a tangent-space OpenGL normal map. The dark metal uses Blender’s base color, 0.85 metallic and 0.65 smoothness. The keyhole has its own matte black material. |
| Texture channels | The roughness image is linear data. WoodMetallicSmoothness.png stores zero metallic in red and 1 − roughness in alpha. The material smoothness multiplier is 1. The displacement map is included but unused, matching the Blender shader. |
| Hierarchical transformations | Both exported mesh origins are at floor level. In the [prefab](Assets/Models/Chest/Treasure%20Chest.prefab), Chest_top is parented to Lid Hinge at the back seam. Chest_bottom stays fixed. |
| Keyframe animation | [Open Lid](Assets/Models/Chest/Open%20Lid.anim) rotates the hinge around local Z from 0° to −100° over 1.2 seconds. Flat endpoint tangents produce a slow start, faster middle and gentle stop. |
| Camera and interaction | The first-person camera casts a ray up to 2.5 m. Pressing E interacts with the nearest target. The chest sends the Open trigger to its Animator only after the sequence is complete. |
| Exit door | [Open Door](Assets/Exit/Open%20Door.anim) rotates the left hinge from 0° to −96° over 1.25 seconds. The curve eases in and out. The panels, handle and colliders follow the hinge. |
| Lighting and rendering | Directional, point and spot lighting illuminate the enclosed room in linear color space. A warm spotlight highlights the chest. |

To demonstrate the animation, select the chest in the Hierarchy and open Window > Animation > Animation. Choose Open Lid and switch to Curves to show the eased rotation. The Animator window shows the transition from Closed to Open Lid.

## Texture credit

Wood maps from [Weathered Brown Planks by Poly Haven](https://polyhaven.com/a/weathered_brown_planks). The chest model, UV layout and metal material are the project author’s work. Run `git lfs pull` after cloning to retrieve the binary assets.
