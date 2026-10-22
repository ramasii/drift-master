---
name: urp-renderer-feature
description: Use when creating URP custom render passes with ScriptableRendererFeature Render Graph, ConfigureInput depth normal, double-pass blit, Volume settings.
---

# URP Renderer Feature

Custom URP render passes in Unity 6 with ScriptableRendererFeature plus Render Graph API (not the legacy CommandBuffer).

## Concepts
- `ScriptableRendererFeature` = entry point, registered in the URP Renderer asset. `ScriptableRenderPass` = logic, overriding `RecordRenderGraph()`.
- Flow: `Create()` (create Material and Pass) to `AddRenderPasses()` (register with renderer) to `RecordRenderGraph()` (run per frame).

## Key Points
1. **ConfigureInput:** request buffers in the constructor: `ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal);` — without this, `SampleSceneDepth/Normals` fail.
2. **Mandatory Unity 6 Render Graph:**
```csharp
using (var builder = renderGraph.AddRasterRenderPass<PassData>("Pass Name", out var passData)) {
  passData.source = activeColor; builder.UseTexture(activeColor, AccessFlags.Read);
  builder.SetRenderAttachment(tempTexture, 0, AccessFlags.Write);
  builder.SetRenderFunc((PassData data, RasterGraphContext ctx) => { Blitter.BlitTexture(ctx.cmd, data.source, new Vector4(1,1,0,0), data.material, 0); });
}
```
3. **Double-pass blit:** the same texture cannot be read and written at once — Pass 1: activeColor to temp (apply shader), Pass 2: temp to activeColor.
4. **Volume settings:** `VolumeManager.instance.stack.GetComponent<OutlineVolume>()`; early-out when `!IsActive()`. Skip SceneView preview cameras where needed.

## See Also
- `hlsl-outline-shader`, `volume-component`

## Vault Source
- `04-Graphics-and-Shaders/URP Renderer Feature.md`
