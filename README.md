# Table Orchestra

Turn your real table into an instrument on PICO. Pinch to plant a seed; a ring of light sweeps across
the table and each seed sings when the ring touches it. Distance sets the beat, angle sets the note.

## Built so far
- Core sequencer: maps a seed's table position to a beat and a pentatonic note
- Unity component that sweeps the ring and plays tones for planted seeds
- Pinch and fingertip tracking through XR Hands on the PICO Unity SDK
- Passthrough view and two-pinch table placement (centre, then edge) using the PICO SDK
- A drawn ring that sweeps the table in time with the sequencer
- Console tests for the core logic (`dotnet run --project tests`)

- Startup script that builds the scene at run time, with a synthesized pluck sound and an on-screen hint
- Head tracking for the camera, and a controller-trigger fallback for planting seeds
- One-step Android build script (`BuildApk.Build`)

## Status
The APK builds with Unity 6000.6 and starts in VR on the PICO emulator (6.2.1), up to the
hand-tracking permission prompt. Placing the table and planting seeds have not been tried yet, on the
emulator or a headset. There is no custom art.

## Build
```
Unity -batchmode -quit -projectPath . -executeMethod BuildApk.Build
```
The APK is written to `Build/TableOrchestra.apk`.

Track: Unity. Licence: MIT.
