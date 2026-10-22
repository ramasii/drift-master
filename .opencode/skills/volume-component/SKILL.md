---
name: volume-component
description: Use when creating custom URP VolumeComponent post-process controls with ColorParameter ClampedFloatParameter IsActive blending.
---

# Volume Component

Custom URP Volume Component so effects are controllable from scene Post-Process Volumes, including blending between volumes.

## Base Structure
```csharp
[Serializable, VolumeComponentMenu("Custom/Effect Name")]
public class MyVolume : VolumeComponent, IPostProcessComponent {
  public ColorParameter myColor = new ColorParameter(Color.white);
  public ClampedFloatParameter myFloat = new ClampedFloatParameter(1f, 0f, 10f);
  public bool IsActive() => myFloat.value > 0f && active;
  public bool IsTileCompatible() => false;
}
```

## Parameter Types
| Type | Use | Example |
|---|---|---|
| `ColorParameter` | RGBA | Outline color |
| `ClampedFloatParameter(v,min,max)` | Clamped float | Thickness, threshold |
| `FloatParameter` | Free float | Unbounded value |
| `BoolParameter` | Toggle | Feature switch |
| `IntParameter` | Integer | Sample count |

## Rules
- `VolumeComponentMenu("Custom/...")` defines the Add Override menu path.
- `IsActive()` decides when the effect runs; `active` is the built-in inspector toggle. Early-out in the Renderer Feature when `!IsActive()`.
- Fetch in the pass: `VolumeManager.instance.stack.GetComponent<MyVolume>()`.

## See Also
- `urp-renderer-feature`, `hlsl-outline-shader`, `toon-shader-graph-urp`

## Vault Source
- `04-Graphics-and-Shaders/Volume Component.md`
