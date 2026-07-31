# Asset Zero Evaluation

Status: implementation verified for art-direction review  
Date: 2026-07-29  
Scene: `scene/asset_zero/AssetZero.tscn`

## Purpose

Asset Zero is an isolated art-pipeline proof. It tests whether Cart Dash can establish
an ordinary, fictionalized technology-park street using project-owned procedural
geometry before production assets exist. It is not a production gameplay scene and
does not alter `scene/EscapeDemoCopy_01.tscn`.

The governing rule is **recognition before distortion**. The proof must remain readable
as a gate-side working street before its coarse facets, vertex jitter, color reduction,
and dithering become noticeable.

## Implemented Evidence Contract

| ID | Canonical constraint | Runtime evidence | Review gate |
| --- | --- | --- | --- |
| `VIS-AZ-01` | Ordinary fictionalized park morphology | Asphalt, tiled walk, curb, wall, gate, booth, barrier, badge reader, crossing, delivery locker, and low-poly buildings | Gate-side street reads without real brands or literal topology |
| `VIS-AZ-02` | Strong flat facets and controlled PSX-like artifacts | Low-segment primitives plus `coarse_lowpoly.gdshader` | Recognition survives jitter, color reduction, and dithering |
| `VIS-AZ-03` | Cart carries livelihood and wear | Narrow tricycle, battery, wheels, counter, pan, burner, canopy, bulb, ingredient and loose-load props | Cart silhouette and working surfaces read from the inspection camera |
| `VIS-AZ-04` | Close human-scale view | Neutral faceted mannequin posed at the cart and an orbit camera centered on the working pitch | Person, cart, curb, and gate share one composition |
| `VIS-AZ-05` | Hard polluted day and poor public night lighting | Two authored time-of-day states; night activates only the warm cart working light | Day remains material-readable; night does not become neon spectacle |
| `AUD-AZ-01` | Exterior work district remains audible | Temporary procedural cicada, coarse noise, and distant traffic bed | Runtime logs mark the layer `replacement-required`; no FMOD dependency |
| `EVID-AZ-01` | Repeatable visual review | `docs/production/evidence/asset-zero/asset-zero-day.png` | Nonblank image, useful framing, no incoherent overlap |
| `EVID-AZ-02` | Repeatable night review | `docs/production/evidence/asset-zero/asset-zero-night.png` | Cart bulb creates a local work island while the street remains legible |

## Controls

- Hold right mouse and move to orbit.
- Use the mouse wheel to change inspection distance.
- Press `T` to toggle time, or `D` / `N` for a specific state.
- Arrow keys provide a keyboard-only orbit fallback.

## Reproduction

```powershell
dotnet build CartDash.csproj
& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' `
  --path . --editor --quit
& 'C:\Godot_v4.6.1-stable_mono_win64\Godot_v4.6.1-stable_mono_win64.exe' `
  --path . --resolution 1280x720 scene/asset_zero/AssetZero.tscn `
  -- --capture-evidence
```

## Review Record

Verified on 2026-07-29 with Godot 4.6.1 Mono, Forward Plus/D3D12, at 1280x720:

- Both evidence images are nonblank and contain the expected 251-node procedural scene.
- Day framing keeps the mannequin, tricycle body, cookware, curb, gate, booth, barrier,
  badge reader, sidewalk modules, and concrete building field readable together.
- Night framing preserves the same spatial composition. The warm bulb illuminates the
  counter and immediate pitch while public space and buildings remain poorly lit.
- No Kenney model, external texture, photograph, real logo, real sign, or real security
  layout is visible or loaded by the scene.
- The shader's flat facets, color reduction, screen-space dithering, and restrained
  vertex snapping remain subordinate to object recognition in both captures.
- After a 180-frame shader warm-up, the capture harness reported 60 FPS in day and night
  on an RTX 4060 Ti. This is a smoke result only; the GTX 1650 / i7-9700H-class target
  remains unverified and no production performance budget should be inferred from it.

Known environment and integration limitations:

- Runtime logs report that the sandbox cannot create Godot's `user://` shader cache or
  read the Windows root certificate store. Evidence still completes successfully.
- The enabled FMOD autoload initializes even though Asset Zero does not call it. It
  reports that live-update port 9264 is occupied; editor validation separately retains
  the known missing `Master.strings.bank` warning.
- The procedural ambience remains `replacement-required` regardless of the visual
  result and is not evidence of final audio quality or FMOD integration.
