# Still to check in Unity

Everything since "Fix Pip being invisible in the village" was written where Unity could not be installed.
What was done instead:

- The C# compiles against the UnityEngine 2021.3 reference assemblies, with hand-written stubs for UI,
  Input System and URP. It has **not** been compiled by Unity 6000.6.
- The game ran in a simple stand-in engine, where the test player finished it with both endings.
  Pictures came from a software renderer that copies the shaders by hand, so colours, bloom and shadows
  will differ in Unity.

## Compile
- [ ] Open the project: no errors in the Console. New scripts: Voxel, Figures, Poses, King, Hazards, Story, Village.
- [ ] `Warn.shader` (new) and `Sky.shader` (stars added) compile. No HLSL here has been through a real compiler.
- [ ] `Setup.Prepare`, then `Setup.Build`: the shader "Gnomon/Warn" is in the build (it lives in Resources).
- [ ] `Setup.BuildTest` with `-shots <folder>`: plays to an ending. Add `-noon` for the other ending.

## Speed
- [ ] Frame rate in the village and at the dial. Block figures have many more triangles than the old ones.
- [ ] Start-up time: models, textures and three new songs are all made at launch.

## Look
- [ ] Figures in motion: run, dash, strike, being hit, dying. Feet stay on the ground, capes do not cut through legs.
- [ ] The King in sunlight: gold is bright but not burnt out. If it is, lower his lamp in `Enemy.Spawn`.
- [ ] Orange marks lie flat on the dial and do not flicker.
- [ ] Textures do not shimmer when the camera moves.
- [ ] Night sky in the sunset ending: square stars, not smeared.

## Play
- [ ] Opening, three memories, the King's entrance and both endings. Also skip each one with ESC.
- [ ] Boss difficulty with a real player. The test player wins in roughly 35 to 60 seconds with upgrades; a person will be slower.
- [ ] Each attack can be dodged fairly: combo, slam and wave, rings, charge, clock hands, spears.
- [ ] Fall to the King and stand up again: full health, King at full health, ward closed, music restarts.
- [ ] The camera is not blocked near the south edge of the dial.
- [ ] Forge: buy with keyboard and gamepad, leave with ESC. Prices feel right (a full run gives about 38 shards with everything found).
- [ ] All five lost shadows can be seen and picked up: grove, pond, ruins, east of the crossroads, behind the east houses.
- [ ] Sound: boss music, the drums joining in phase two, the memory tune. Nobody has heard any of it yet.
