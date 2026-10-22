---
name: unity-audio-architecture
description: Use when building scalable SFX and beat-matched BGM with Decoupled Audio Event Channel pooling and DSP scheduling AudioSettings.dspTime PlayScheduled.
---

# Unity Audio Architecture

Scalable decoupled SFX plus on-beat BGM transitions without FMOD/Wwise.

## 1. Decoupled Audio (Event Channel + Pool)
```csharp
public AudioEventChannel sfxChannel; public AudioCue cueFootstep;
void OnFootstep(){ sfxChannel.RaiseEvent(cueFootstep, transform.position); }
```
- Triggers (Player/Enemy/UI) hold no reference to AudioSystem — one frequency through the same SO asset.
- `AudioSystem` listens on the channel to `emitterPool.Get()` to `AudioEmitter.PlayAudio` (random clip, 2D/3D `spatialBlend`) to `WaitWhile(isPlaying)` to `Release`. Use `isPlaying`, not `WaitForSeconds`, so pausing is safe.
- 2D vs 3D trick: `spatialBlend = (position==Vector3.zero)?0f:1f;` — BGM/UI send `Vector3.zero`.
- Setup: `Create to GameSeed/Audio/Audio Event Channel` (e.g. SFXChannel.asset) to `Audio Cue` per SFX (clips, mixer group, volume, random pitch) to Emitter prefab (AudioSource plus script) to persistent AudioSystem GameObject (drag prefab plus channel).

## 2. Beat-Matching DSP Scheduling
- Problem: `Time.time/Update()` is inaccurate for audio (dynamic frames vs constant sample rate). Fix: `AudioSettings.dspTime` (double, never float!).
- Formulas: `Beat = 60/BPM` (120 BPM gives 0.5s), `Bar = Beat*4` (gives 2.0s in 4/4).
- Next-bar quantization:
```
elapsed = dspNow - songStart; barsPlayed = floor(elapsed/barDuration); nextBar = songStart + ((barsPlayed+1)*barDuration)
```
- Execute: `combatAudio.PlayScheduled(nextBar)` / `SetScheduledStartTime`, `explorationAudio.SetScheduledEndTime(nextBar)`. Connect GameManager `OnStateChanged` to `SwitchToCombat/Exploration`.
- DAW assets: identical BPM, lengths as equal bar multiples, same key, `loop=true` where needed. Skip for short SFX / simple BGM — plain `Play()` is enough.

## See Also
- `unity-decoupling-events`, `unity-state-management`

## Vault Source
- `Decoupled Audio System (Event Channel & Pooling).md`, `Beat-Matching & DSP Scheduling (Unity).md`
