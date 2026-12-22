# Table Orchestra

Turn your real table into an instrument on PICO. Pinch to plant a seed; a ring of light sweeps across
the table and each seed sings when the ring touches it. Distance sets the beat, angle sets the note.

## Built so far
- Core sequencer: maps a seed's table position to a beat and a pentatonic note
- Unity component that sweeps the ring and plays tones for planted seeds
- Pinch and fingertip tracking through XR Hands on the PICO Unity SDK
- Console tests for the core logic (`dotnet run --project tests`)

## Not built yet
Scene setup, passthrough table placement, art, and an emulator run.

Track: Unity. Licence: MIT.
