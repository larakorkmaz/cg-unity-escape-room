# The Locked Room · v1.0 submission checklist

## Deliverables

- [x] [Source on main](https://github.com/larakorkmaz/cg-unity-escape-room) with [README](../README.md), controls, formulas, package and asset credits, AI disclosure and topic mapping.
- [x] [Play online](https://the-locked-room-larakorkmaz.vercel.app/) in desktop Chrome. Fresh browser sessions passed the one-minute and 30 FPS targets on the test PC. The live export predates the panoramic sky conversion. Vercel hosts it outside the three examples listed in the course handout.
- [x] [Windows x64 ZIP](https://github.com/larakorkmaz/cg-unity-escape-room/releases/download/v1.0/The-Locked-Room-v1.0-Windows-x64.zip) from [v1.0](https://github.com/larakorkmaz/cg-unity-escape-room/releases/tag/v1.0). SHA-256 `e1696075fd71517f79c8627bdddef0ac46fc350fb2f80de482a7e1ff32b6ec28`.
- [x] [Unlisted gameplay demo](https://youtu.be/crgrwqurdFw) and [MP4 backup](https://github.com/larakorkmaz/cg-unity-escape-room/releases/download/v1.0/The-Locked-Room-Demo.mp4). Runtime 2 minutes at 1920 × 1080 and 60 FPS. Includes the solution.
- [x] [Presentation](The-Locked-Room.pdf) with eight slides, one for each of the six lecture topics plus introduction and walkthrough.
- [x] [Gameplay screenshots and GIF](Gameplay/) including the starting view, projection comparison, pedestal, open chest and victory.
- [x] [Blender source](../SourceArt/Chest/Chest.blend) and [FBX](../Assets/Models/Chest/Chest.fbx) match the artist's originals by SHA-256. Git LFS tracks both. Use a Git clone with LFS for source assets.

## Verification on 17 December 2026

Unity 6000.3.21f1 reported a successful Windows x64 build with zero errors. The ZIP passed CRC verification and all 183 extracted files matched the build by SHA-256. Debug-only output was excluded. The extracted player ran at 1440 × 900. The automated run selected Play, toggled projection, walked and looked around, activated Moon → Sun → Star, opened the lid, took the key, opened the door, reached [victory](Gameplay/Win.png), restarted and paused. The player log contained no exceptions or errors.

The final WebGL demo uses a manual recording with synchronized sounds from the game. Watch the projection change at 0:28, pedestal and orb at 0:35, animated figure and physics at 0:54, clue and symbols at 1:13, lid at 1:25, door at 1:34 and victory near 1:49. The recording shows the effects in play. Demonstrate the live Animator blend, brass ball landing, hidden sky, shader code, probe data and mesh generation in Unity using the README.

## Audit and remaining review

- **History.** The original 18 commits included two initialization commits. Sixteen further commits covered controls, scene setup, performance, art, gameplay, rendering, animation, menus and deployment. Four more changes added the panorama, build automation, gameplay gallery and presentation. That gives 20 substantive commits even before the final documentation and excluding initialization. Inspect with `git log --no-merges --format="%h %as %s" v1.0`. Dates span December 14–17, 2026. The separate several-week distribution requirement is unmet.
- **Modeling.** Blender found 530 vertices and 410 faces on the lid and 112 vertices and 106 faces on the base. Each mesh has a UV layer. No non-manifold edges or inconsistent adjacent winding were detected. One lid face has near-zero area. Blender Select Overlap per object flagged 287 lid faces and 51 base faces, including 16 and 9 wood faces respectively. Shared UVs across materials can flag even when textures differ. Visible overlap and stretch still require artist inspection. The source was preserved.
- **Scope.** One sequence puzzle replaces the three proposed puzzles. The key and exit are follow-up interactions. No further puzzle was added.
- **Individual work.** Review the AI disclosure with the lecturer against the helper-only policy. Be ready to explain each script and shader. Repository authorship alone cannot establish independent implementation.
- [ ] Add the student ID only to the private submission. Confirm the descriptive repository suffix and Vercel host are accepted if naming or hosting rules are enforced.
- [ ] Check the live link and demo on the presentation computer. Rehearse the 10-minute walkthrough and Q&A. Earlier milestone submissions were not verified.
- [ ] Submit the repository and live URL through the course page by **25 December 2026 at 23:59 CET**. Keep the graded version on main.
