# The Locked Room

**Ece Lara Korkmaz** · Individual project · International Balkan University · Computer Graphics · Winter 2026–27

Student ID — [add in the private university submission]

[Play WebGL](https://the-locked-room-larakorkmaz.vercel.app/) · [Windows x64 release](https://github.com/larakorkmaz/cg-unity-escape-room/releases/tag/v1.0) · [Watch the demo](https://youtu.be/crgrwqurdFw) · [Download MP4](https://github.com/larakorkmaz/cg-unity-escape-room/releases/download/v1.0/The-Locked-Room-Demo.mp4) · [Presentation](Docs/The-Locked-Room.pdf) · [Submission checklist](Docs/Submission.md)

The Locked Room is a first-person escape game built in Unity 6000.3.21f1 with URP. A clue beside the door gives the order of three symbols. A mistake resets the sequence. Solving it unlocks a chest modeled and UV-unwrapped in Blender. The player takes the key and walks through the exit. The final design has one sequence puzzle followed by two interactions. The original proposal described three separate puzzles.

![Room from the starting position](Docs/Gameplay/Hall.png)

| Procedural pedestal and orb | Open chest and exit key |
| --- | --- |
| ![Orb](Docs/Gameplay/Magic.png) | ![Key](Docs/Gameplay/Gold.png) |

<details><summary>Watch the lid open</summary>

![Eased hinge movement](Docs/Gameplay/Hinge.gif)

</details>

## Quick start

Extract the entire [Windows ZIP](https://github.com/larakorkmaz/cg-unity-escape-room/releases/download/v1.0/The-Locked-Room-v1.0-Windows-x64.zip) and launch **The Locked Room.exe** beside its data directory. Choose Play. Walk with **WASD**, turn with the **mouse**, interact with **E**, switch projection with **P**, pause with **Esc** and restart with **R** after escaping. Quit exits Windows. Close the tab to leave WebGL.

## Contributions and AI disclosure

Ece Lara Korkmaz directed the project, created and revised the original Blender chest and UVs, and manually tested gameplay. OpenAI ChatGPT and Codex provided substantial assistance, including generating and revising C# and HLSL, integrating assets, configuring the room, synthesizing sounds, debugging, running automated tests, deploying WebGL and preparing the documentation, slides and captioned recording. The implementation includes AI-generated code. The technical notes below describe what runs in the project.

Poly Haven and Kenney asset credits and licenses appear in the relevant sections below. The [package inventory](Docs/Packages.md) identifies Unity dependencies. Ece Lara Korkmaz recorded the WebGL playthrough manually. The 1080p60 edit adds short technique labels. The capture was silent, so the soundtrack was reconstructed from the game’s own ambience and effects.

## Rebuild on Windows

Install Git LFS, clone the repository and run `git lfs pull`. Check out v1.0 and run `git lfs pull` again for that revision. Install Unity 6000.3.21f1 with Windows support. With the Editor closed, run this from the repository root in PowerShell using an empty output directory.

```powershell
$env:LOCKED_ROOM_OUTPUT = Join-Path $env:TEMP 'LockedRoom-v1'
& "$env:ProgramFiles\Unity\Hub\Editor\6000.3.21f1\Editor\Unity.exe" -batchmode -quit -buildTarget Win64 -projectPath "$PWD" -executeMethod WindowsRelease.Build -logFile "$env:TEMP\LockedRoom-build.log"
```

[WindowsRelease.cs](Assets/Editor/WindowsRelease.cs) builds EscapeRoom alone and restores the product settings afterward. For WebGL, install Web Build Support, switch Build Profiles to Web, build the same scene with Brotli and serve the output over HTTP with the headers below.

Use a desktop browser with WebGL 2, a keyboard and a mouse. No sign-in is required. Choose **Play** and click inside the room if the mouse is still visible. Use **WASD** to walk, the **mouse** to look around, **E** to interact and **Esc** to pause.

## Phase 7A — Public WebGL deployment

The site serves the existing Unity 6000.3.21f1 build. [Vercel header configuration](Deployment/vercel.json) belongs alongside the exported index.html. It sets Brotli encoding on the compressed files and serves WebAssembly as `application/wasm`, JavaScript as `application/javascript` and game data as `application/octet-stream`. All 17 deployed files matched the local export by size and SHA-1.

In two fresh Chrome sessions, the Play button appeared **8.63 s** and **8.36 s** after navigation, including the Unity splash. Three walking and turning samples measured **198–200 FPS** at 960 × 600 in headless Chrome 158 on an RTX 4070 Ti. These are browser frames with WebGL draw calls. Results depend on hardware and network conditions.

The public test covered Controls, pause and resume, both projections, the symbol sequence, chest, key, door, victory and restart. Web Audio measurements confirmed the ambience slider and interaction sounds.

## Open in Unity

Open the project in Unity 6000.3.21f1 and load `Assets/Scenes/EscapeRoom.unity`. The original SampleScene is still available. EscapeRoom is the only scene enabled in the shared build settings.

## Environment artwork

The original Blender chest anchors the room's palette. Weathered wood, dark metal and rubbed brass recur on the hinged door, shelf, worktable and clockwork cabinet. The geometry, UVs, materials and animations in Assets/Models/Chest are unchanged.

| Before | After |
| --- | --- |
| ![Original room](Docs/BeforeRoom.png) | ![Stone floor, plaster and timber](Docs/AfterRoom.png) |
| ![Original chest corner](Docs/BeforeChest.png) | ![The same chest beside the new shelves](Docs/AfterChest.png) |
| ![Original doorway](Docs/BeforeExit.png) | ![Panelled door with straps and hardware](Docs/AfterExit.png) |
| ![Original orb](Docs/BeforeOrb.png) | ![Pedestal under subdued teal light](Docs/AfterOrb.png) |

![Cabinet lantern and pedestal](Docs/AfterBack.png)

### Materials and performance

- URP Lit uses the color map for albedo. Its alpha channel stores smoothness as 1 − roughness, scaled by each material's Smoothness slider. Normal maps use the OpenGL convention and import as Normal Map. The color and normal maps have mipmaps and repeat at the edges.
- Stone, plaster and timber use 1024 × 1024 maps. The aged metal maps import at 512 × 512. Several surfaces share each texture pair, with different color, metallic and smoothness settings.
- The bevelled meshes and combined trim are stored in Assets/Environment/Millwork.asset. Door fittings move with the original hinge. Decorative mesh groups have no colliders. The original room boundaries and interaction targets remain in place. The checkerboard inlay renderers are disabled.
- The wall lantern uses one short-range, shadow-free point light. Only the two existing spotlights cast real-time shadows. The baked probes were regenerated after furnishing the room. No new runtime scripts or post-processing passes are needed.

### Texture sources

Poly Haven publishes these maps under [CC0](https://polyhaven.com/license). The room uses color-adjusted copies with packed smoothness and the supplied normal maps.

| Texture | Artist | Use |
| --- | --- | --- |
| [Monastery Stone Floor](https://polyhaven.com/a/monastery_stone_floor) | Amal Kumar | Flagstones and passage |
| [Grey Plaster 02](https://polyhaven.com/a/grey_plaster_02) | Rob Tuytel | Walls, book covers and coral cube |
| [Dark Wood](https://polyhaven.com/a/dark_wood) | Dimitrios Savva, Rico Cilliers and Dario Barresi | Ceiling, panelling, cabinetry and door |
| [Rusty Metal 02](https://polyhaven.com/a/rusty_metal_02) | Rob Tuytel | Aged metal, pedestal finish and fittings |
| [Weathered Brown Planks](https://polyhaven.com/a/weathered_brown_planks) | Dimitrios Savva and Rico Cilliers | Original chest and worktable top |

Screenshots in the phase-by-phase development notes below show earlier versions of the room.


## Phase 5 — Menus and audio

| Main menu | Controls |
| --- | --- |
| ![Main menu](Docs/MainMenu.png) | ![Controls](Docs/Controls.png) |

Choose **Play** to enter the room or **Controls** to review the keys. The pause menu offers Resume, Restart and Main Menu. Restart begins a fresh attempt immediately. Main Menu discards the current attempt and returns to the title screen.

| Input | Action |
| --- | --- |
| WASD | Walk |
| Mouse | Look around |
| E | Interact with the object under the crosshair |
| P | Toggle perspective and orthographic projection |
| Esc | Pause, resume or close Controls |
| R | Restart after escaping |

[GameMenu.cs](Assets/Scripts/GameMenu.cs) controls the cursor, player input and time scale. Menus release the pointer and freeze game time. Play and Resume request pointer lock. Click the game view if the browser or Editor needs another click to capture the mouse. [MenuPanel.cs](Assets/Scripts/MenuPanel.cs) draws the controls using Unity's OnGUI. Quit exits a desktop build and stops Play Mode in the Editor. The WebGL menu tells the player to close the tab.

### Audio credits

All six [WAV files](Assets/Audio) were synthesized for The Locked Room from sine waves and filtered noise. No third-party recordings or music were used.

- Room is a 16-second loop with a low drone and soft air noise. The Ambience slider starts at 25% and saves its setting with PlayerPrefs.
- Symbol plays a short chime for a selection. Chest and Door combine latch sounds with creaks. Key plays a bright metallic chime, and Victory plays an ascending chord when the player crosses the exit.
- A separate AudioSource plays the effects, so lowering ambience leaves the cues audible.


## Play test

1. Enter Play Mode. Check Controls, then Back. Adjust Ambience and select Play. Press P twice. Press Esc and verify the orb pauses, then select Resume.
2. Walk with WASD and look around with the mouse. Check that the walls, door, table and shelves block movement.
3. Approach the table on the left. Aim the white dot at the coral cube and press E. Its description should replace the prompt for two seconds. Repeat for the jade orb and the brass cylinder on the right shelf.
4. Look away or walk more than 2.5 meters from the surface. The prompt should disappear. Aim at the exit and press E to see the locked message. The door stays locked and the three placeholders do not change state.
5. Turn right from the starting position and inspect the treasure chest. It should stay locked. Read the brass-framed clue above the table.
6. Try the Sun first. It should flash red for 0.7 seconds. Then press E on each wall symbol in order, facing the exit as your reference: Moon on the left, Sun on the right between the chest and shelves, Star on the back wall. Correct symbols stay green. A wrong or repeated choice clears progress and lets you retry immediately.
7. Check that the lid stays closed when the last symbol turns green. Inspect the chest to open it. The gold key appears on the tray when the lid finishes opening.
8. Before collecting the key, try the door again. It should stay locked. Return to the chest, look down at the key and press E. The key disappears and “Exit key collected” appears for two seconds.
9. Aim at the exit door and press E. The door swings outward. Walk through the doorway to see “You Escaped!”.
10. Press R on the victory screen. Check that the symbols, chest, key and door have reset.

## Phase 4B — Animation, physics and particles

From spawn, turn around and look to the left of the Star on the back wall. The walnut display runs automatically. There is no new interaction or puzzle.

| Clockwork display | Orb sparks |
| --- | --- |
| ![Adventurer walking beside the airborne ball](Docs/Clockwork.png) | ![Cyan particles drifting above the pedestal](Docs/OrbSparks.png) |

### Skeletal animation and the Animator

The miniature Adventurer is a skinned mesh. Each vertex follows one or more bones according to its skin weights. Unity's Humanoid Avatar maps the rig to standard bones such as the hips and knees, so the imported animation clips can pose the mesh.

Select **Clockwork display → Clockwork adventurer** in Play Mode and open **Window → Animation → Animator**. The controller is [Adventurer.controller](Assets/Models/Adventurer/Adventurer.controller).

- **Idle** plays the looping idle clip. [ClockworkWalker.cs](Assets/Scripts/ClockworkWalker.cs) switches the target speed between 0 and 1 every three seconds. MoveTowards changes Speed by two units per second, so each ramp lasts half a second.
- **Walk** starts when Speed rises above 0.05. Double-click Walk to see the **March** 1D Blend Tree. At Speed 0 it plays Idle, at 0.5 it mixes the two poses equally, and at 1 it plays Walk. Below 0.05 the controller returns to Idle.
- Root motion is disabled so the figure marches in place on its brass stand.

**Asset credit** — Kenney, [Animated Characters Protagonists](https://kenney.nl/assets/animated-characters-protagonists), version 1.2. The medium character, Adventurer texture and Idle and Walk clips are distributed under [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The [original license](Assets/Models/Adventurer/License.txt) is included. The URP material, controller and display were set up for this room.

### Gravity, impulse and collision

[BrassBall.cs](Assets/Scripts/BrassBall.cs) applies an upward impulse of 2.8 N·s after one second and every three seconds thereafter. For a 1 kg Rigidbody at rest, the initial vertical speed is impulse divided by mass, or 2.8 m/s. Gravity slows the ball, reverses its motion and brings it back to the plate. The ideal rise is v²/(2g), about 0.40 m. Horizontal motion and rotation are locked to keep the demonstration on the cabinet.

The ball glows during flight. When its Sphere Collider hits the plate's Box Collider, Unity calls OnCollisionEnter and the script restores the brass material. This visible change marks the start of contact without polling for the ball's height. Rigidbody interpolation smooths rendering between physics steps.

### Orb particles and lid keyframes

Look above the celestial pedestal. **Orb sparks** emits 16 small cyan mesh particles per second from a spherical region around the moving orb. World space lets the sparks drift away independently. Negative gravity makes them rise, and the Size over Lifetime curve shrinks them over 0.55–1.2 seconds. The system caps the count at 24 and disables particle shadows.

The existing [Open Lid clip](Assets/Models/Chest/Open%20Lid.anim) rotates Lid Hinge around its local Z axis from 0° at 0 seconds to −100° at 1.2 seconds. Both ends have zero slope, so the lid starts slowly, speeds up and slows to a stop. The final animation event reveals the key.

## Phase 4A — Rendering and lighting

![Warm spotlights on the shelves and chest, with cool fill across the room](Docs/RoomLight.png)

### Real-time lights and shadows

Expand **Lighting** in EscapeRoom. The directional light (Cool fill, intensity 0.47) keeps the room readable under the solid ceiling. Five point lights illuminate the pendant, door, window, cabinet lantern and moving orb. These six lights have shadows disabled. A shadowed point light would need six views to cover all directions.

The Chest accent and Shelf accent spotlights cast real-time shadows. Open the chest and watch the lid shadow move. For a comparison in Play Mode, temporarily set Shelf accent to No Shadows and inspect the shelf edges.

| Setting | Value |
| --- | --- |
| Chest / shelf intensity | 9.6 / 10 |
| Chest / shelf range | 4.8 / 6 units |
| Shadow strength and near plane | 0.64 and 0.12 units |
| Per-light depth bias and normal bias | 0.65 and 0.35 |
| Shadow distance | 12 units |
| Additional light shadow atlas | 1024 × 1024, medium tier 512 per spotlight |

Depth bias offsets the depth comparison to reduce speckles from a surface shadowing itself. Normal bias shifts the shadow caster along its surface normal. Too much bias can leave a visible gap between an object and its shadow. PC uses soft shadows. The Mobile profile used by WebGL falls back to hard shadows.

### Baked light and reflections

**Room light probes** contains 36 samples in a 4 × 3 × 3 grid. The Progressive CPU bake includes a warm point light called Baked amber fill (intensity 0.72, range 5.7). Unity stores diffuse lighting at each sample and interpolates nearby samples for renderers using Blend Probes, including the lid. This lets moving objects receive baked light without adding another real-time light. Select the group in Scene view with Gizmos enabled to see the samples.

**Room reflections** captures fixed room surfaces into a baked HDR cubemap with 128 × 128 pixels per face. Box projection uses the room dimensions (8 × 3.4 × 6) to place reflections on nearby glossy surfaces. The intensity is 0.55. Inspect the metal on the [open chest](Docs/LitKey.png) while changing the viewing angle. Moving objects do not update the baked image.

After changing baked lights or fixed scenery, open EscapeRoom and choose **Window → Rendering → Lighting → Generate Lighting**. Save the scene and keep the generated files under Assets/Scenes/EscapeRoom and their metadata together. Use Git LFS when cloning the project.

### Camera and color

Unity uses Linear color space so light contributions add in linear values. Main Camera uses FXAA to smooth visible edges in the final image. MSAA is off. The global Room post-processing volume uses **Assets/Settings/Room Post.asset**.

- Neutral tonemapping compresses bright highlights into the display range.
- Bloom adds a subtle halo around bright surfaces such as the orb. Threshold is 0.90, intensity 0.16 and scatter 0.5.
- Color Adjustments uses +0.29 EV exposure, +10 contrast and −8 saturation to keep the clue and key visible.

### Frustum culling and WebGL

Unity skips renderers whose bounds lie entirely outside the camera's viewing volume. Press P to compare the widening perspective frustum with the rectangular orthographic volume. An object hidden behind a wall can still be inside the frustum. Occlusion culling addresses that separate case. The E interaction still uses a physics ray from the camera against colliders.

PC uses Forward+ at full resolution. WebGL uses Mobile Forward with up to four additional lights per object and a 0.8 render scale (about 64% of the full pixel count before upscaling). Limiting shadow casters, baking the reflection once and using FXAA help control rendering cost.

Windows Editor Play Mode checks covered both URP assets, Linear color, baked probe variation, chest reflection assignment, both camera projections, animated UVs, the pedestal and orb, incorrect and correct symbol input, locks, lid, key, door, escape and restart.

## Phase 3C — Texture mapping and camera projection

**Press P** to switch between perspective and orthographic projection. Press P again to switch back. The room starts in perspective. Stand near the starting position and look toward the exit while toggling. Compare the edges of the tabletop, floor tiles and door frame. WASD, mouse look and E still use the same player and camera. The center ray points forward in both views.

| Perspective | Orthographic |
| --- | --- |
| ![The room in perspective](Docs/PerspectiveRoom.png) | ![The same camera in orthographic mode](Docs/OrthographicRoom.png) |

[FirstPersonController.cs](Assets/Scripts/FirstPersonController.cs) reads `Keyboard.current` and toggles `Camera.orthographic` once per P press. In perspective, the viewing volume widens with distance and distant objects look smaller. Orthographic rays are parallel, so an object's projected size is independent of its depth. Unity's orthographic size is half the visible height. Here 1.55 gives a height of 3.1 world units. The width depends on the screen aspect ratio. In narrow spaces the orthographic near plane can intersect nearby objects at the edges. Switch back to perspective for close-up navigation.

### Texture coordinates, tiling and offset

UV coordinates tell the GPU where to sample a 2D texture on a mesh. Each vertex stores a horizontal coordinate $u$ and a vertical coordinate $v$. The GPU interpolates these across each triangle. One texture tile spans 0 to 1 along each axis. Repeat wrapping lets the same image continue outside this range.

$$u'=uT_u+O_u,\qquad v'=vT_v+O_v$$

On **Worktable → Top**, inspect [Worktable wood](Assets/TextureMapping/Worktable%20wood.mat). It is a separate copy of the existing URP Lit chest wood material. Tiling $(2,1)$ repeats the planks twice along U and once along V. Offset $(0.25,0.125)$ shifts the sampling origin by a quarter tile horizontally and an eighth vertically. The chest mesh, its Blender UVs and the original material are unchanged.

### Procedural texture and UV scrolling

![Gold and turquoise inlay around the pedestal](Docs/Inlay.png)

Look at the band halfway up **Celestial pedestal → Scrolling inlay**. [ScrollingInlay.cs](Assets/Scripts/ScrollingInlay.cs) generates a 64 × 64 texture once in `Start`. For each pixel it adds the distances to the horizontal and vertical center lines.

$$d=|x-31.5|+|y-31.5|$$

A small distance fills the turquoise center. Distances from 20 through 23 form the gold diamond outline. The script also draws gold borders and connectors, then uploads the pixels with `Apply()`. The saved preview is for the editor. Play Mode creates the texture in memory and uses a separate material instance.

The cylindrical band repeats the tile 12 times around its circumference. Each frame, `Mathf.Repeat(offset + Time.deltaTime * scrollSpeed, 1f)` wraps the horizontal offset into $[0,1)$. At 0.2 tiles per second the pattern advances one tile every five seconds. The cylinder itself stays still. Set **Scroll Speed** to zero to pause the pattern or use a negative speed to reverse it.

### Filtering and mipmaps

Point filtering selects one texel, which shows sharp pixel edges. Bilinear filtering blends four nearby texels within a single mip level. Trilinear filtering blends bilinear samples from two adjacent mip levels. The inlay uses trilinear filtering to reduce shimmer as you walk away.

Mipmaps are progressively smaller versions of a texture. The inlay has seven levels with side lengths of 64, 32, 16, 8, 4, 2 and 1 texel. The GPU chooses a level based on how much texture area a screen pixel covers. Smaller levels help preserve a stable appearance when many texels project onto a single pixel.

### Model, view and projection

For a vertex in local object space, the model-view-projection pipeline is

$$p_{clip}=P\,V\,M\,(x,y,z,1)^T$$

1. **Model** $M$ applies the object's scale, rotation and translation to place it in world space.
2. **View** $V$ expresses the world relative to the camera. Walking and looking around change this matrix.
3. **Projection** $P$ maps camera space into clip space. Pressing P changes this matrix while keeping the camera pose.
4. The GPU clips geometry, divides the clip coordinates by $w$ to obtain normalized device coordinates, and maps them onto the viewport. In perspective, $w$ varies with depth. In orthographic projection it stays constant.

In the project's custom shaders, `TransformObjectToWorld` applies the model transform and `TransformWorldToHClip` applies the view and projection transforms.

### Indoor skybox

The v1.0 scene and Windows build use [Evening.mat](Assets/Environment/Evening.mat) with Skybox/Panoramic. Evening.exr is a 1024 × 512 equirectangular HDR capture of the original Unity procedural sky. The existing WebGL deployment and its recording still use the original procedural sky. The Main Camera draws the skybox behind the room. The walls and ceiling normally hide it. To demonstrate it, enter Play Mode, temporarily set the Main Camera's **Culling Mask** to **Nothing**, then restore it or stop Play Mode. This isolates the sky without changing the room.


## Phase 3B — Two custom URP shaders

Both shaders are written in HLSL. The vertex functions transform positions and normals into world space. The fragment functions calculate the color of each pixel. The original Orb core and Jade material assets are still available. Only the two sphere renderers use the new materials.

| Animated Fresnel on the moving orb | Lambert and Blinn–Phong on the jade sphere |
| --- | --- |
| ![A cyan rim around a dark blue core](Docs/Fresnel.png) | ![Diffuse shading and a bright highlight on the jade sphere](Docs/JadeLighting.png) |

### Animated Fresnel rim

[AnimatedFresnel.shader](Assets/Shaders/AnimatedFresnel.shader) runs on **Celestial pedestal → Bezier path → Arcane orb → Pearl**. Turn left from spawn to see the blue core and pulsing cyan outline. The existing moving point light illuminates nearby surfaces. The shader draws the rim directly on the sphere, so it works without bloom.

Let $N$ be the unit surface normal and $V$ the unit vector from the surface toward the camera. The dot product measures how closely they align. The function $\operatorname{saturate}(x)$ clamps its input to the interval $[0,1]$.

$$F=(1-\operatorname{saturate}(N\cdot V))^p$$

At the center of the sphere, $N\cdot V$ is near one, so the rim contribution is small. Near the silhouette it approaches zero and the rim is brightest. This is a stylized Fresnel approximation. Increasing the exponent $p$ narrows the rim.

$$A(s)=1+0.35\sin(\omega s),\qquad C=C_{core}+2.5\,F\,A(s)\,C_{rim}$$

Unity supplies elapsed seconds $s$ through `_Time.y`. The default sharpness is $p=1.6$ and the pulse speed is $\omega=2.5$ radians per second. In the material Inspector, set **Pulse speed** to zero to isolate the viewing-angle effect. Restore 2.5 afterward.

### Lambert diffuse and Blinn–Phong specular

[LambertBlinnPhong.shader](Assets/Shaders/LambertBlinnPhong.shader) runs on **Jade orb** on the worktable. Walk sideways while looking at the sphere. The bright highlight moves with your viewpoint while the broad diffuse shading follows the lamps.

For each light, $L$ points from the surface toward the light. The shader computes Lambert diffuse $D$ from the normal and light direction. The Blinn–Phong halfway vector $H$ lies between the light and view directions.

$$D=\max(0,N\cdot L),\qquad H=\frac{L+V}{\lVert L+V\rVert}$$

$$S=\max(0,N\cdot H)^k,\qquad C_{light}=a\,I\,(C_{base}D+C_{spec}S)$$

The shader skips the direct contribution when the surface faces away from the light. It uses `SafeNormalize` to handle opposite light and view vectors. The light color and intensity are $I$, and $a$ is the attenuation supplied by URP. Increasing **Shininess** $k$ makes the highlight smaller and sharper. Its default is 48.

The final color adds ambient lighting from `SampleSH` to the contributions of the directional light and nearby point and spot lights. URP supplies the light data and selects nearby lights. The custom `ShadeLight` function computes both dot products and the highlight itself.

### Shader verification

Unity compiled the Windows Direct3D and WebGL GLES3 variants. Chrome compiled and linked the generated GLSL ES 3.00 vertex and fragment stages in WebGL 2, including both jade lighting variants. The isolated browser test used the generated code’s standard uniform-block layout option for WebGL. The complete game also passed a Chrome playthrough on the public deployment.

## Phase 3A demonstration

From the starting position, turn left toward the back-left corner between the Moon and Star. The pedestal is decorative. The gold and turquoise rings tilt with the orb as it travels between the two crystals. One trip takes three seconds and a round trip takes six. The original puzzle, inventory and escape conditions are unchanged.

![The glowing orb and its curved path above the pedestal](Docs/Pedestal.png)

### Procedural cylinder

[ProceduralPedestal.cs](Assets/Scripts/ProceduralPedestal.cs) builds the central column with Unity’s Mesh API. The saved mesh is an Edit Mode preview. In Play Mode, `Awake` calls `CreateCylinder` to build a new mesh and assigns it to the MeshFilter. The gold trim, base and top are separate decorations.

For radius $r$, height $h$ and $N$ segments, the first loop samples the circle from $i=0$ through $N$.

$$u=i/N,\qquad \theta=2\pi u,\qquad x=r\cos\theta,\qquad z=r\sin\theta$$

- **Vertices.** Each angle gives a bottom point $(x,0,z)$ and a top point $(x,h,z)$. The caps reuse the same positions with separate vertices so the rim stays sharp.
- **Normals.** The wall faces outward along $(\cos\theta,0,\sin\theta)$. The bottom faces down and the top faces up.
- **UVs.** The wall uses $(u,0)$ and $(u,1)$. The last pair overlaps the first at the seam with $u=1$ instead of $0$. The caps use $((1+\cos\theta)/2,(1+\sin\theta)/2)$ with both centers at $(0.5,0.5)$.
- **Triangle indices.** The second loop connects neighboring angles with two wall triangles and one triangle on each cap. Reversing the cap winding makes both faces point out. With 40 segments the mesh has $4(40+1)+2=166$ vertices and $4(40)=160$ triangles.

For a live demonstration, select **Celestial pedestal → Cylinder** before entering Play Mode. Change Segments from 40 to 8 and press Play to see the flat sides. Restore 40 after leaving Play Mode.

### Cubic Bézier motion

[BezierOrb.cs](Assets/Scripts/BezierOrb.cs) uses four child transforms in the local space of **Celestial pedestal → Bezier path**. $P_0$ and $P_3$ are endpoints. $P_1$ and $P_2$ control the shape and tilt of the arch. Move a handle in Edit Mode and enter Play Mode to redraw the path.

$$B(t)=(1-t)^3P_0+3(1-t)^2tP_1+3(1-t)t^2P_2+t^3P_3$$

`Point(t)` evaluates this equation. `DrawPath` samples it at 65 evenly spaced parameter values to form 64 visible LineRenderer segments. The orb evaluates the curve directly every frame.

| Transform | Calculation |
| --- | --- |
| Position | Add `Time.deltaTime` to elapsed seconds $s$. Use $t=(1-\cos(\pi s/T))/2$ with $T=3$ seconds. This moves $t$ from 0 to 1 and back, easing at both ends. Assign $B(t)$ to the local position. |
| Rotation | Approximate the forward tangent with $B(t+0.001)-B(t-0.001)$. `Quaternion.LookRotation` aligns the orb’s local forward axis with that tangent. The rings keep their alignment when travel reverses. |
| Scale | Multiply the original local scale by $1+0.08\sin(4s)$. The orb and rings pulse between 92% and 108% of their starting size. |

The mesh and line are built once at startup. The orb carries a shadow-free point light. Both scripts use Unity runtime APIs and require no external packages.

## How it works

The Symbol Puzzle scene object stores the three symbol renderers in solution order. SymbolPuzzle compares each selection with the next renderer in that list. A match changes the material to green and advances the index. A mistake resets the index and briefly turns the selected symbol red. The clue uses separate renderers so its colors stay fixed.

- FirstPersonController reads the Input System keyboard and mouse. The player rotates horizontally and the child camera tilts vertically. Normalizing movement keeps diagonal speed constant. CharacterController.SimpleMove handles gravity and collisions.
- CameraInteraction casts a ray along the camera's forward axis after movement. Only the first hit counts. Inspectable stores the text for that object, including when a child collider such as the handle is hit.
- The last frame of Open Lid calls RevealKey. CameraInteraction stores one inventory flag, hasExitKey. Taking the key allows E to trigger the door Animator. Crossing into the exit zone stops movement and displays the restart prompt. R reloads EscapeRoom, which resets the scene and inventory.
- The URP scene uses a directional fill, warm point lights over the table and door, and a spotlight aimed at the shelves. The materials use URP Lit. The project uses Linear color, Force Text and Visible Meta Files.

For a browser test, install Web Build Support for this Editor version in Unity Hub. Select Web in File > Build Profiles, switch platform and use Build And Run. Click inside the game before testing mouse look.

## Course evidence by topic

| Topic | Mandatory implementation and where to verify it |
| --- | --- |
| Transformations | Lid hierarchy and local rotation, player and camera transforms, scaled and rotating orb driven by delta time, P toggle and MVP math. BezierOrb uses LookRotation to build a quaternion from the tangent. This avoids accumulating three Euler rotations whose axes can align and lose a degree of freedom. |
| Modeling | Original Blender source and FBX, ProceduralPedestal mesh vertices, indices, normals and UVs, cubic polynomial and four control points in BezierOrb. See the geometry caveat in the checklist. |
| Textures | Chest UVs and PBR maps, table tiling and offset, generated scrolling inlay, filtering, mip chains and panoramic sky in the final scene. |
| Shaders | Two custom URP passes in Assets/Shaders, manual diffuse and specular lighting, URP Lit normal maps on wood and emissive key material. |
| Rendering | Three light types, tuned spotlight shadows, baked light and reflection probes, Linear color, FXAA, Neutral tonemapping, bloom, camera ray and automatic frustum culling. See the deployment measurements above. |
| Animation and simulation | Two eased hinge clips, Humanoid Animator with Idle and Walk and a 1D blend tree, Rigidbody gravity, impulse, OnCollisionEnter and orb particles. |
| Interaction | Input System, inspection, puzzle state, chest, key, exit trigger, menus, cursor control, restart and audio. |

**Optional work.** PC_Renderer enables screen-space ambient occlusion. No credit is claimed for vertex displacement, a custom follow camera, CSG, sculpting, voxels, LOD, RenderTexture effects, decals, terrain blending, parallax, tessellation, wrap lighting, comparison or debug toggles, IK, cloth, springs, AI navigation or ML agents.

### Chest and door evidence

| Topic | Evidence in the project |
| --- | --- |
| 3D modeling and UV mapping | The project author modeled and UV-unwrapped the chest in Blender. The original [Chest.blend](SourceArt/Chest/Chest.blend) sits outside Assets to avoid a second Unity import. [Chest.fbx](Assets/Models/Chest/Chest.fbx) supplies the two meshes. |
| PBR materials | URP Lit uses the sRGB wood diffuse map and a tangent-space OpenGL normal map. The dark metal uses Blender’s base color, 0.85 metallic and 0.65 smoothness. The keyhole has its own matte black material. |
| Texture channels | The roughness image is linear data. WoodMetallicSmoothness.png stores zero metallic in red and 1 − roughness in alpha. The material smoothness multiplier is 1. The displacement map is included but unused, matching the Blender shader. |
| Hierarchical transformations | The updated FBX has offset origins. The prefab keeps the original object names and maps the exported Chest_Top mesh to Chest_top. In the [prefab](Assets/Models/Chest/Treasure%20Chest.prefab), Chest_top is parented to Lid Hinge at the back seam. Chest_bottom stays fixed. |
| Keyframe animation | [Open Lid](Assets/Models/Chest/Open%20Lid.anim) rotates the hinge around local Z from 0° to −100° over 1.2 seconds. Flat endpoint tangents produce a slow start, faster middle and gentle stop. |
| Camera and interaction | The first-person camera casts a ray up to 2.5 m. Pressing E interacts with the nearest target. The chest sends the Open trigger to its Animator only after the sequence is complete. |
| Exit door | [Open Door](Assets/Exit/Open%20Door.anim) rotates the left hinge from 0° to −96° over 1.25 seconds. The curve eases in and out. The panels, handle and colliders follow the hinge. |
| Lighting and rendering | Directional, point and spot lighting illuminate the enclosed room in linear color space. A warm spotlight highlights the chest. |

To demonstrate the animation, select the chest in the Hierarchy and open Window > Animation > Animation. Choose Open Lid and switch to Curves to show the eased rotation. The Animator window shows the transition from Closed to Open Lid.

## Texture credit

Wood maps from [Weathered Brown Planks by Poly Haven](https://polyhaven.com/a/weathered_brown_planks). The chest model, UV layout and metal material are the project author’s work. Run `git lfs pull` after cloning to retrieve the binary assets.
