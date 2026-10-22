---
name: toon-shader-graph-urp
description: Use when implementing cel-shading toon in URP Shader Graph with stepped shadows, GetMainLight custom function, rim specular noise.
---

# Toon Shader Graph URP

Cel-shading in URP Shader Graph: stepped shadows, hard specular, rim light, boundary noise — no hand-written HLSL. Target: URP Opaque, `BaseColor` output (manual lighting).

## Properties
| Property | Reference | Use |
|---|---|---|
| Base Color | `_Base_Color` | Object base color |
| Shadow Color | `_Shadow_Color` | Shadow area color |
| Rim Color/Power | `_Rim_Color/_Rim_Power` | Rim light |
| Texture plus Tiling/Offset | `_Texture2D` | Albedo |
| Macro Tiling/Offset | Vec2 | Macro noise |
| Specular Size | `_Specular_Size` | Highlight size |
| Glossiness | `_Glossiness` | Edge hardness |
| Noise plus Multiplier | `_Noise` | Organic boundary variation |

## Node Groups
```
Steps 1-3: Custom Lighting (GetMainLight plus stepped shadow)
Step 4: Rim Light (Fresnel)
Step 5: Specular Highlight
```

## Key Nodes
- **GetMainLight (Custom Function .hlsl):** outputs Direction, Color, DistanceAttenuation, ShadowAtten — Shader Graph has no built-in node.
- **Stepped shadow:** World Normal to Dot with Light Dir (=NdotL) to Noise plus Remap to Step (hard 0/1 edge) to Lerp(Shadow, Base, mask). Step is the toon key; noise before Step keeps edges from looking stiff.
- **Rim:** Fresnel (Normal vs View) to Power to rim color. **Specular:** Blinn-Phong to Step plus Glossiness to hard highlight.

## See Also
- `hlsl-outline-shader`, `urp-renderer-feature`, `volume-component`

## Vault Source
- `04-Graphics-and-Shaders/Toon Shader Graph (URP).md`
