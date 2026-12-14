# Escape Room — Phase 1

Open the project in Unity 6000.3.21f1 and load `Assets/Scenes/EscapeRoom.unity`. The original SampleScene is still available. EscapeRoom is the only scene enabled in the shared build settings.

## Play test

1. Press Play and click inside the Game view to capture the mouse. Press Esc to release it and click to resume.
2. Walk with WASD and look around with the mouse. Check that the walls, door, table and shelves block movement.
3. Approach the table on the left. Aim the white dot at the coral cube and press E. Its description should replace the prompt for two seconds. Repeat for the jade orb and the brass cylinder on the right shelf.
4. Look away or walk more than 2.5 meters from the surface. The prompt should disappear. Aim at the exit and press E to see the locked message. No objects change state and there is no puzzle logic yet.

## How it works

- FirstPersonController reads the Input System keyboard and mouse. The player rotates horizontally and the child camera tilts vertically. Normalizing movement keeps diagonal speed constant. CharacterController.SimpleMove handles gravity and collisions.
- CameraInteraction casts a ray along the camera's forward axis after movement. Only the first hit counts. Inspectable stores the text for that object, including when a child collider such as the handle is hit.
- The URP scene uses a directional fill, warm point lights over the table and door, and a spotlight aimed at the shelves. The materials use URP Lit. The project uses Linear color, Force Text and Visible Meta Files.

For a browser test, install Web Build Support for this Editor version in Unity Hub. Select Web in File > Build Profiles, switch platform and use Build And Run. Click inside the game before testing mouse look.
