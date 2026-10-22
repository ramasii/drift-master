---
name: unity-ui-architecture
description: Use when building Unity UI with MVP Model-View-Presenter manual events and MVVM Unity 6 UI Toolkit data binding converters.
---

# Unity UI Architecture

Split UI into 3 layers for large teams and testability: manual MVP, automatic MVVM binding (Unity 6).

## 1. MVP (manual via events)
- Model: SO data plus events (`HealthChanged`), no display logic. One asset per entity (never share enemy HP).
- View: UXML plus USS in UI Builder.
- Presenter: broker `MonoBehaviour`. `OnEnable` queries `root.Q<Button/ProgressBar/Label>`, subscribes, and calls `UpdateUI`; `OnDisable` unsubscribes. All outside interaction must go through the Presenter.
- Flow: View input to event to Presenter to Model.Decrement to event to Presenter.UpdateUI to View.
- Fits large UI needing tests without Play Mode. Single-screen UI should skip it.

## 2. MVVM (automatic Unity 6 binding)
- Same layers, but Model-to-View sync is automatic via data binding plus converters, saving giant `UpdateUI()` methods.
- Register converters once (`int to color/text`); in Builder: Add binding, Data Source = asset, Path = `CurrentHealth`, Mode = `ToTarget`, pick the converter group.
- Code path for sub-elements/fills/runtime instances:
```csharp
fill.dataSource = model;
var b = new DataBinding { dataSourcePath = new PropertyPath(nameof(HealthModel.CurrentHealth)), bindingMode = BindingMode.ToTarget };
b.sourceToUiConverters.AddConverter((ref int v) => new StyleColor(Color.Lerp(Color.red, Color.green, (float)v / model.MaxHealth)));
fill.SetBinding("style.backgroundColor", b);
```
- Asset = global, code instance = per-enemy. Upfront overhead pays off only for wide UI with many formats; 1-2 elements should stay with MVP.

## See Also
- `unity-decoupling-events`, `unity-arch-foundations`

## Vault Source
- `MVP Pattern (Unity UI).md`, `MVVM Pattern (Unity 6 Binding).md`
