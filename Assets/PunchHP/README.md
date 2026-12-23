# Punch HP

A health bar that takes the punch: it freezes, flashes, shakes, and pieces break off.

## Looks

Bars: **Slanted, Chunky, Plain, Cells, Hearts**. Demo looks: Fighter, Cartoon, Grim, Mech, Hearts.

## Use it

1. Add **UI > Effects > Punch Bar**, set `Max` and choose a `Style`.
2. Call `Hit(20)` and `Heal(10)`. Bigger hits feel bigger on their own.
3. Optional: add **Hit Numbers** and call `Show(-20, 0.6f, position)`.

**Try changing:** `Punch` and `Linger`.

## Which part does what

| File | Job |
|---|---|
| `Runtime/PunchBar.cs` | Motion and mesh: hit-stop, shake, springs, flying pieces |
| `Runtime/PunchHP.shader` | Shader: all five bars, flash, heal shine, cracks |
| `Runtime/HitNumbers.cs` | Damage numbers |

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
