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

## Not built yet
Scene setup, art, and an emulator or headset run.

Track: Unity. Licence: MIT.
