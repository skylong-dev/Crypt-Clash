# Crypt Clash Pixel Knight

40 separate named animation sheets. 8 frames each, 320 frames total.

## Contents

- AnimationSheets/: 40 transparent PNGs, one animation per file. Each sheet is one horizontal row of eight 128 x 128 cells: 1024 x 128 total.
- Native64/: the same set with native 64 x 64 cells: 512 x 64 per sheet. Choose one resolution and use it consistently.
- AnimationManifest.csv / .json: names, suggested FPS, frame counts and loop flags.
- Preview.html: hover over any animation to play it; use Play all to animate the gallery. Download any sheet individually from its card.
- Previews/Overview.gif: six sample animations. Its preview background is not in the transparent PNG sheets.
- QualityChecks.json: validation for every frame.
- GenerationPrompts.json: the prompts used to generate the art.

## Unity: use the 128 x 128 set

1. Extract the ZIP and copy AnimationSheets to Assets.
2. Texture Type: Sprite (2D and UI). Sprite Mode: Multiple. Filter Mode: Point (no filter). Compression: None. Mipmaps: Off. Mesh Type: Full Rect.
3. Keep the same Pixels Per Unit on all sheets; 128 is a useful starting value.
4. Sprite Editor > Slice > Grid By Cell Size: 128 x 128. Offset 0,0. Padding 0,0. Apply. Do not use tight automatic cropping.
5. Use the same fixed pivot for all frames. Custom X=0.5, Y=0.125 is a starting point; adjust your visual-child offset to align boots with the existing collider.
6. Create each clip with frames ordered left to right. Use the manifest FPS and Loop Time setting.
7. For Native64, slice 64 x 64 and use PPU 64 for equivalent world size.

## Character hookup

All 40 names match the earlier knight pack. The nine LightGround... / LightAir... names match the directional trigger pattern used by the earlier Combat script. Heavy attack trigger hookup still depends on your gameplay code.

The knight faces right. Mirror the SpriteRenderer for left. Keep physics, hitboxes and attack movement on the parent and animate only the visual child. SpecialProjectile includes the casting/release pose; gameplay code spawns and moves the actual projectile.

## Frame checks

A shared 24-color palette plus transparent pixels. The 128 version consists entirely of exact 2 x 2 pixel blocks. Every animation uses the same export scale and padded canvas, with no per-frame trimming.

All 320 frames have at least 6 transparent pixels between their visible content and every cell edge. Assets were checked as exported PNGs; they have not been run in your Unity project. Check animation timing and hitbox alignment in game.

Original conversation: https://chatgpt.com/c/6aeb9303-1e54-83e9-9f0b-cf92e7bb78f1
