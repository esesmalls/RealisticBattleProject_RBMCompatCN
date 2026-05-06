# RBM FireArchers Ammo Mapping

This patch keeps RBM stat overrides for the original FireArchers and Special
Troops Plus item IDs, and also adds RBM-tiered ammo variants for the STP troops
whose equipment should visibly change in the troop tree. The XML overrides only
change projectile stats and equipment references: weight, missile speed, thrust
damage, damage type, modifier group, and troop ammo slots.

The DLL also **reapplies** these stats at runtime (via backing fields) after all
modules load, because FireArchers can still win the XML merge and leave very low
thrust/missile values. Check the log:

`Documents\Mount and Blade II Bannerlord\RBMFireArchersCompatCN\fire_ammo_runtime.log`

Each run lists whether each ammo id was patched and the thrust/missile/weight
values written.

## Compatibility mode (UI)

In RBM config UI, choose:

- `STP only`: keep FireArchers signal/whistling/smoke behavior only for original STP/FireArchers ammo IDs.
- `Extend to RBM`: allow RBM compat ammo IDs to trigger fire/signal/whistling/smoke paths too.

Related toggles:

- `FireArchers compat debug logging`
- `Runtime ammo backing-field rewrite`

## User ammo stats config (single file)

Runtime stats (weight, thrust, missile speed, etc.) are loaded from:

`Documents\Mount and Blade II Bannerlord\RBMFireArchersCompatCN\RbmFireArchers_ammo_config.xml`

On first launch, if that file is missing, it is copied from the module’s
`ModuleData\RbmFireArchers_ammo_config.xml` (or a minimal embedded default).
Edit the **Documents** copy to tune values without touching the mod install;
each `<Ammo>` row supports optional `name`, `troopsNote`, and `minMagnitude`.

## Source Files

- FireArchers ammo source:
  `C:\Program Files (x86)\Steam\steamapps\workshop\content\261550\3542272439\ModuleData\Item.xml`
- Special Troops Plus smoke bolt and troop source:
  `C:\Program Files (x86)\Steam\steamapps\workshop\content\261550\2875905594\ModuleData\SAU_I.xml`
  `C:\Program Files (x86)\Steam\steamapps\workshop\content\261550\2875905594\ModuleData\SAU_N.xml`
- RBM ranged weapon and ammo source:
  `RBMXML\RBMCombat_ranged.xml`
  `RBMXML\RBMCombat_arrow_visuals.xml`
- Compat override:
  `RBMFireArchersCompatCN\ModuleData\RBMFireArchersCompat_items.xml`
  `RBMFireArchersCompatCN\ModuleData\RBMFireArchersCompat_troops.xml`

## RBM Formula

RBM displays ideal ammo weight from ranged weapon draw weight:

- Composite bow (`item_usage="bow"`): `drawWeight / 1600`
- Longbow (`item_usage="long_bow"`): `drawWeight / 1400`
- Crossbow (`item_usage="crossbow"` or `item_usage="crossbow_fast"`): `drawWeight / 1750`, capped at 150 g

This comes from `RealisticBattleCombatModule\CombatModule\MagnitudeChanges.cs`,
where RBM builds the ranged weapon tooltip.

## RBM Reference Ammo

| RBM ammo ID | Weight | Missile speed | Damage | Damage type |
| --- | ---: | ---: | ---: | --- |
| `GRE_hardened_80_gr_arrows` | 0.08 | 80 | 135 | Cut |
| `GRE_hardened_100_gr_arrows` | 0.10 | 100 | 135 | Cut |
| `GRE_hardened_125_gr_arrows` | 0.125 | 125 | 135 | Cut |
| `GRE_hardened_150_gr_bolts` | 0.15 | 95 | 135 | Cut |

The greased/hardened line is used because FireArchers ammo is treated as a
special prepared projectile rather than a plain wooden/steel projectile.

## Troop Mapping Notes

Special Troops Plus reuses one global `fire_arrows_t` item for several bow
tiers. The patch keeps `fire_arrows_t` as a 100 g fallback, then equips the STP
troops with explicit RBM variants so the troop tree reflects the intended tier.

| Troop | Weapon | Ideal weight | Closest RBM tier | Applied ammo ID |
| --- | --- | ---: | --- | --- |
| `battanian_trained_fire_archer` | `noble_long_bow` | 143 g | 125 g | `rbm_fire_arrows_125g` |
| `khuzait_fire_archer` | `noble_bow` | 104 g | 100 g | `rbm_fire_arrows_100g` |
| `aserai_master_fire_archer` | `composite_steppe_bow` | 69 g | 80 g | `rbm_fire_arrows_80g` |
| `sturgian_veteran_fire_bowman` | `nordic_shortbow` | 75 g | 80 g | `rbm_fire_arrows_80g` |
| `imperial_sergeant_fire_crossbowman` | `crossbow_f` | 189 g capped | 150 g | `rbm_fire_bolt_150g` |
| `vlandian_fire_sharpshooter` | `crossbow_f` | 189 g capped | 150 g | `rbm_fire_bolt_150g` |
| `vlandian_smoke_sharpshooter` | `crossbow_f` | 189 g capped | 150 g | `rbm_smoke_bolt_150g` |

## Applied Overrides

| Original ID | Source mod | Applied RBM tier |
| --- | --- | --- |
| `fire_arrows_t` | FireArchers | 100 g greased arrow |
| `fire_signal_arrows_ahmettan` | FireArchers | 80 g greased arrow |
| `whistling_signal_arrows_ahmettan` | FireArchers | 80 g greased arrow |
| `fire_bolt_t` | FireArchers | 150 g greased bolt |
| `smoke_bolt_t` | Special Troops Plus | 150 g greased bolt |
| `rbm_fire_arrows_80g` | RBMFireArchersCompatCN | 80 g greased arrow |
| `rbm_fire_arrows_100g` | RBMFireArchersCompatCN | 100 g greased arrow |
| `rbm_fire_arrows_125g` | RBMFireArchersCompatCN | 125 g greased arrow |
| `rbm_fire_bolt_150g` | RBMFireArchersCompatCN | 150 g greased bolt |
| `rbm_smoke_bolt_150g` | RBMFireArchersCompatCN | 150 g greased smoke bolt |

## How To Adjust Later

To change a specific STP troop, edit its ammo slot in
`RBMFireArchersCompat_troops.xml`. For example, use the 125 g arrow variant for
a stronger bow:

- `id="Item.rbm_fire_arrows_125g"`

For a lighter bow, use:

- `id="Item.rbm_fire_arrows_80g"`

The original FireArchers IDs are still overridden as fallbacks. The STP variants
are also recognized by this patch's RBM impact floor. If FireArchers changes its
fire-arrow extension system in a future update, verify that the variant IDs still
receive the intended burn/smoke behavior.

## PerfectFireArrows

Do not enable `PerfectFireArrows` together with `FireArchers` if you want stable
visual/effect behavior. They both alter fire-ammo visual/effect pipelines and can
stack on the same agent.
