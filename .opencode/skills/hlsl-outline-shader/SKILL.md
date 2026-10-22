---
name: hlsl-outline-shader
description: Use when writing HLSL fullscreen outline post-process with depth normal Roberts Cross edge detection, distance falloff, grazing-angle fix.
---

# HLSL Outline Shader

Fullscreen URP post-process detecting edges via depth plus normal comparison between neighboring pixels. Result: cel/toon outline.

## Mandatory Includes and Tags
```hlsl
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"
Tags { "RenderPipeline" = "UniversalPipeline" }
Cull Off ZWrite Off ZTest Always
```

## Roberts Cross (4 diagonal taps at 45 degrees)
```hlsl
float2 uv0 = uv - texelSize*halfScale; // bottom-left
float2 uv1 = uv + texelSize*halfScale; // top-right
float2 uv2 = uv + float2(texelSize.x*halfScale, -texelSize.y*halfScale);
float2 uv3 = uv + float2(-texelSize.x*halfScale, texelSize.y*halfScale);
float edgeDepth = sqrt(pow(depth1-depth0,2)+pow(depth3-depth2,2))*100.0;
float3 d0 = normal1-normal0; float3 d1 = normal3-normal2;
float edgeNormal = sqrt(dot(d0,d0)+dot(d1,d1));
float edge = max(edgeDepth, edgeNormal);
```

## Dynamic Scale and Grazing Fix
```hlsl
float distanceScale = 1.0/(1.0+linearEyeDepth*_DistanceFalloff*0.01);
float dynamicScale = max(_MinOutlineScale, _OutlineScale*distanceScale);
// Fix slant artifacts: raise threshold at grazing angles
float3 normalVS = TransformWorldToViewDir(normal0, true);
float grazing = 1.0 - saturate(abs(normalVS.z));
float depthThreshold = _DepthThreshold*depth0*(1.0+grazing*_GrazingTolerance);
```

## Output
```hlsl
float4 outlineResult = float4(_OutlineColor.rgb, _OutlineColor.a*edge);
return float4(lerp(color.rgb, outlineResult.rgb, outlineResult.a), color.a);
```

## See Also
- `urp-renderer-feature`, `volume-component`

## Vault Source
- `04-Graphics-and-Shaders/HLSL Outline Shader.md`
