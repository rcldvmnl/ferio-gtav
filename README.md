# Honda Civic Ferio (EK) Custom Build (GTA V Add-On)

Custom GTA V Legacy Add-On build of the **Honda Civic Ferio** (`ferio`) featuring 17" Bronze Almite 6-spoke Volk-style wheels with black lug nuts, lower-profile tires and lowered stance, red Brembo calipers with drilled rotors, a glossy jet-black carbon fiber hood, custom aftermarket exhaust, and a ScriptHookVDotNet B16A hard-start / loud idle script.

![Left 3/4 Preview](previews/preview_ferio_left34.png)
![Carbon Hood Preview](previews/preview_ferio_carbon_hood.png)
![Wheel & Brake Closeup](previews/preview_ferio_wheel_closeup.png)
![Rear 3/4 Exhaust Preview](previews/preview_ferio_rear34_exhaust.png)

## Build Highlights
- **Wheels & Brakes**: 17" Bronze Almite 6-spoke wheels paired with black lug nuts, low-profile tires, slightly lowered stance, red Brembo calipers, and drilled brake rotors.
- **Exterior & Aero**: Glossy jet-black 3D carbon fiber weave hood shader (matte/low-sky-reflection clearcoat tuning with `BumpSampler` + `SpecSampler`) and custom aftermarket titanium/stainless exhaust muffler & piping.
- **Custom Tuning Parts (`ferio_mods.rpf`)**: Includes add-on bumper, doors, engine bay, spoiler, mudflaps, and misc parts.
- **Hard-Start & Audio Script (`scripts/FerioHardStart.cs`)**: ScriptHookVDotNet v3 script adding Honda B16A cold/hard-start cranking feel with loud idle character.

## Included Files
- `ferio/dlc.rpf` — Ready-to-install, defragmented GTA V Add-On DLC pack (`40.9 MB`)
- `scripts/FerioHardStart.cs` — Optional SHVDN3 hard-start & idle script
- `source/ferio_edit.blend` — Compressed Blender 4.2 + Sollumz source project (`36.1 MB`)
- `previews/` — Blender render previews

## Installation (GTA V Legacy)
1. Copy the `ferio` folder into:
   ```text
   Grand Theft Auto V\mods\update\x64\dlcpacks\ferio\
   ```
2. Open `mods\update\update.rpf\common\data\dlclist.xml` in OpenIV (Edit Mode) and add before `</Paths>`:
   ```xml
   <Item>dlcpacks:/ferio/</Item>
   ```
3. *(Optional)* Copy `scripts/FerioHardStart.cs` into `Grand Theft Auto V\scripts\` (requires `ScriptHookVDotNet` v3).
4. *(Optional Sound)* This build is configured in `vehicles.meta` for the `aq21honb16a` (Honda B16A I4 v3.0) engine sound pack. If you don't have that sound pack installed, change `<audioNameHash>` in `ferio\dlc.rpf\data\vehicles.meta` to another sound hash (for example `BLISTA`).
5. Launch GTA V and spawn with Menyoo / trainer using model name:
   ```text
   ferio
   ```
