---
name: unity-spawn-performance
description: Use when spawning variants and optimizing performance with Factory IProduct, Object Pool UnityEngine.Pool, Flyweight ScriptableObject, Dirty Flag, Singleton generic.
---

# Unity Spawn Performance

Clean spawning plus GC/CPU/memory savings: Factory, Pool, Flyweight, Dirty Flag, sparing Singleton.

## 1. Factory
```csharp
public interface IProduct { string ProductName { get; set; } void Initialize(); }
public abstract class Factory : MonoBehaviour { public abstract IProduct GetProduct(Vector3 position); }
```
- One factory per prefab (SRP). Callers use `factory.GetProduct(pos)`, not `Instantiate` plus `if/switch`.
- New variant = new class plus new factory; old code untouched (OCP). Upgrade: ID-to-product dictionary, combine with Pool for mass spawning.

## 2. Object Pool (UnityEngine.Pool)
```csharp
using UnityEngine.Pool;
objectPool = new ObjectPool<T>(Create, OnGet, OnRelease, OnDestroy, collectionCheck:true, defaultCapacity:20, maxSize:100);
// Get = SetActive(true), Release = SetActive(false), never Destroy
```
- Use for mass birth-death objects (bullets/particles/grunts). `collectionCheck:true` during development, `maxSize` prevents bloat.
- `defaultCapacity` = normal combat need. Multiple prefabs map to `Dictionary<key,Pool>`. A pool trades GC spikes for idle memory.

## 3. Flyweight (Shared Data)
```csharp
[CreateAssetMenu] public class FactionData : ScriptableObject { public string factionName; public int baseHealth, baseAttack; }
public class UnitInstance : MonoBehaviour { public FactionData factionData; public int health; public Vector3 position; }
```
- Split intrinsic (shared, immutable, in SO) vs extrinsic (unique per instance). The factory injects the same SO at spawn.
- Prefab shares GO structure; flyweight shares fields. Verify with Memory Profiler. Thousands of entities plus multithreading map to DOTS instead.

## 4. Dirty Flag
```csharp
if (close != s.IsLoaded) s.MarkDirty();
if (s.IsDirty) { if(close) s.LoadContent(); else s.UnloadContent(); s.Clean(); }
```
- Dirty boolean so expensive work (sector load, pathfinding, regen, complex UI layout) runs only on change. Cheap check per frame, expensive execution only when dirty. Skip this pattern for strict real-time needs.

## 5. Generic Singleton (use sparingly!)
```csharp
public class Singleton<T> : MonoBehaviour where T : Component {
  static T instance; public static T Instance { get { if(instance==null){ instance=FindFirstObjectByType<T>(); if(instance==null){ var go=new GameObject(typeof(T).Name); instance=go.AddComponent<T>(); DontDestroyOnLoad(go);} } return instance; } }
  public virtual void Awake(){ if(instance==null){instance=this as T; DontDestroyOnLoad(gameObject);} else Destroy(gameObject); }
}
```
- Only 2-3 central managers (Game, Audio, File). A 4th manager signals refactor toward Events/DI. Violates SOLID (global state, hard tests) — fine for small games, avoid for long-lived live services.

## See Also
- `unity-arch-foundations`, `unity-gameplay-modifiers`

## Vault Source
- `Factory Pattern (Unity).md`, `Object Pool Pattern (Unity).md`, `Flyweight Pattern (Unity Shared Data).md`, `Dirty Flag Pattern (Unity).md`, `Singleton Pattern (Unity Generic).md`
