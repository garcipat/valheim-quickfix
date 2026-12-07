# Changelog

All notable changes to this project are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Boat zoom aboard (`BoatZoomAboard`, on by default): anywhere aboard a boat, sitting or standing on deck, the
  camera zooms out as far as at the helm, instead of only while steering.

- Random sleep text (`RandomSleepText`, on by default): the sleep screen shows a random snore or sleepy mumble, such as
  "...five more minutes, Odin..." or "Not the Bonemass... please...", instead of always "zzzZZZzzz".

- Low health warning (`LowHealthWarning`, off by default): below 10% health, a thin red border pulses slowly around
  the edges of the screen.

- Favorites first (`FavoritesFirst`, on by default): the build menu's "By usage" and "By material" tabs show
  the pieces you marked as favorites first, so you no longer need the Favorites tab to find them.

- Cooking XP by time (`CookingXpByTime`, on by default): food that takes longer gives more Cooking XP. Lox meat gives
  more than boar meat and bread more than either, and cauldron recipes that need a higher cauldron level give more.

- The crafting bonus from your skill now gives one more batch of what the recipe makes (20 more arrows, 1 more dish)
  instead of always 1 more item, and crafting several at once no longer piles extra bonuses on top of each other. Turn
  it off with `ProportionalCraftBonus`.

## [0.6.0] - 2026-11-15

### Added

- Chests can be opened and caves, crypts and other dungeons entered from 7.5 m instead of 5 m, and crafting stations
  open wherever you can point at them instead of only right next to them. Turn it off with `EnhancedInteractionReach`.

- Walking up a built ladder lifts you smoothly onto each rung instead of jumping you onto it, so you no longer fall
  off halfway. Turn it off with `SmoothLadders`.

- Your arrow on the minimap and the large map is easier to find: it is larger and has a dark outline, and on the large
  map a thin yellow ring keeps pulsing out from it. Turn it off with `VisiblePlayerMarker`.

- Fuling villages can slowly refill while a totem stands: every 30 minutes, up to two Fulings within 50 m of a totem
  come back at their spots. Smash the totem to clear the camp for good. The minutes and the radius can be set. Only
  works in singleplayer or when you host. Off by default; turn it on with `FulingCampsRespawn`.

- Every tagged portal shows a sign with its tag in white inside its ring, so you can see where it leads without
  hovering it. Only you see it; it isn't built or saved. Turn it off with `PortalTagSign`.

- A wrong server password asks for the password again, with a "Wrong password" title, instead of dropping you back to
  the menu, so you no longer have to find the server again. Press Escape (B on a gamepad) in the password box to give up. Turn it off with
  `RetryWrongPassword`.

- The map pauses the game: while the large map is open, a singleplayer game is paused like it is in the Esc menu, so
  nothing attacks you and no time passes while you read it. Also when hosting with nobody connected. Turn it off with
  `PauseOnMap`.

### Changed

- New mod icon: a leather tool pouch with a hammer, a knife and a needle.
- More Writhans is toned down: several Writhans could show up within minutes while crossing a Swamp. Only one lives
  in an area at a time again, as in the base game, and the spawn roll comes every 33 minutes instead of every 25. The
  15% chance stays, so a Swamp area holds a Writhan a bit more often than without the mod.
- Bow zoom works whenever a bow or crossbow is in your hands, not only while drawing, and stays on across shots for as
  long as you hold the block button, so you can fire several arrows or bolts without losing it. With a bow or crossbow
  in hand, the block button now only zooms and no longer blocks.

## [0.5.0] - 2026-11-12

### Added

- Deleted pins stay deleted: a pin you delete from your map no longer comes back when you read a map table, even if
  another player's copy is still on it. Each world keeps its own list, saved with your character. Turn it off with
  `ForgetDeletedPins`.
- Bow zoom (off by default): while drawing a bow, hold the block button (right mouse button by default) to zoom in a
  little instead of cancelling the draw. The magnification can be set from 1.1x to 3x with `BowZoomMagnification`.
  Turn it on with `BowZoom`.
- Ping where you look: press `H` to ping the spot under your crosshair, up to 500 m away, without opening the map.
  It is the game's own ping, so everyone nearby sees it in the world and on their map, even without the mod. Rebind
  it in the game's Settings → Controls, where it is listed as "Ping".
- Build without a workbench (off by default): build and deconstruct workbench pieces without a workbench nearby. Pieces
  that need a stonecutter, forge or other station still need it, and materials are still needed. Only works in a
  singleplayer game. Turn it on with `IgnoreWorkbench`.
- More Writhans (off by default): Writhans were tuned so rarely that whole Swamps could hold none. They now get a spawn
  roll every 25 minutes instead of every 67 with a 15% chance instead of 10%, and up to two can live in an area. Needs
  the machine running the spawning (singleplayer or host). Turn it on with `MoreWrithans`.

### Fixed

- Push boat no longer launches a floating boat meters away: holding E kept adding speed. The push now stops at a gentle
  walking pace.

## [0.4.1] - 2026-10-23

### Changed

- The mod description now lists every fix, including Meaningful tool upgrades, Fair resource rounding and More bears.

## [0.4.0] - 2026-10-23

### Added

- Fill smelters at once: hold E on the ore or fuel slot of a smelter, kiln, blast furnace, spinning wheel or other
  processing station to fill it as full as it goes from what you carry. A tap still adds one. Turn it off with
  `SmelterFillOnHold`.
- Faster stamina while sitting (off by default): sitting on the ground or in a chair regenerates stamina 1.5 times as
  fast. Turn it on with `SittingStaminaRegen`; `SittingStaminaMultiplier` sets the speed-up (1 to 2, in steps of 0.1).

### Changed

- New config section `Crafting` for the station settings: `RepairAllOnHold` moved there from `Inventory`. If you had
  turned it off, turn it off again in its new place.

### Fixed

- Portals no longer get blocked when several players use them one after another: a player standing in the opening is
  invisible and walk-through on your screen until they are gone. Only affects your own view, so each player needs the
  mod. Configurable via `GhostPortalPlayers`.
- With `PortalPressOrHold` on, every portal that loaded wrote an `InvalidCastException` to the log. Nothing was broken
  in-game, but the log was filled with errors.

## [0.3.1] - 2026-10-18

### Changed

- The settings are now grouped into five sections instead of nine: `Inventory`, `Gear`, `Building & Travel`,
  `Enemies & Drops` and `General`. A setting that moved starts at its default value; if you had changed it, set it again
  or delete the config file to start fresh.

### Fixed

- Axes, pickaxes and other tools did no damage to trees, rocks and spawners on the current game version, even with
  `MeaningfulToolUpgrades` off.

## [0.3.0] - 2026-10-17

### Added

- Portals on a button (off by default): tap E on a portal to go through it, hold E to rename it (the dialog opens at once, and typing starts when you let go of E). The opening can be
  aimed at, not only the frame, and the hover text shows "Go through (Hold to set tag)". Walking in still works. Turn it on with
  `PortalPressOrHold`.
- Repair everything at once: hold E on a workbench, forge or any other station that can repair, and every damaged item
  you carry is repaired without opening the crafting window, instead of one per click of the Repair button. A tap opens
  the window as before, when you let go of E. The station's hover text shows
  "(Hold to repair all)". Configurable via `RepairAllOnHold`.
- Meaningful tool upgrades (off by default): a better tool material now counts for more than a higher upgrade level.
  Axes and pickaxes deal extra chop or mining damage to trees, logs, stumps and rocks, growing with the tool's tier, so
  a level-1 iron axe out-chops a level-3 bronze one. Combat damage is unchanged. Turn it on with
  `MeaningfulToolUpgrades`; `ChopTierBonus` (5 per tier by default) and `PickaxeTierBonus` (8 per tier) set the size.
- More bears: bears were tuned so rarely that whole Black Forests could hold none. They now get a spawn roll every
  17 minutes instead of every 33, up to two can live in an area, and they drop their trophy 20% of the time instead of
  10%. Needs the machine running the spawning (singleplayer or host). Configurable via `MoreBears`.
- Beehive snaps to the middle of a pole: while placing a beehive, press Q (or E) to pick its snap point and aim at a
  pole; the pole now offers a snap point halfway along it, besides its ends. Configurable via `HiveSnapsToPoleMiddle`.
- Bees leave a full hive: the bees around a beehive disappear while it holds its maximum honey, so you can see from a
  distance which hives are ready, and return once you take the honey. Configurable via `HideBeesWhenFull`.

## [0.2.0] - 2026-10-17

### Added

- Place stacks keeps your gear: "Place stacks" and holding E on a container no longer move weapons and tools into a
  container that already holds one with the same name, such as a spare hoe into a chest with a hoe, and no longer move
  cooked or brewed food and potions either. Raw food such as berries and mushrooms, ammo, materials and other items are
  moved as before. Configurable separately via
  `PlaceStacksKeepEquipment` and `PlaceStacksKeepConsumables`.
- Floors count as a roof: standing under a floor, such as a second storey or a deck, now counts as being under a roof,
  so it keeps the rain off you. Sheltered and the Rested bonus still need walls, as with any roof. Configurable via
  `FloorsNotLeaky`.
- Skip startup logos: the Coffee Stain and Iron Gate logos shown on launch are skipped. The Unity splash screen stays.
  Configurable via `SkipStartupLogos`.
- Fair resource rounding: with a fractional resource rate in the world settings (such as 1.5x), the number of dropped
  resources is rounded up or down at random instead of always up, so 1.5x averages 1.5 and 4.5 gives 4 or 5.
  Configurable via `FairResourceRounding`.
- Stack on take all: after "Take all" on any container, such as a chest or your tombstone, partial stacks of the same
  item in your inventory are merged instead of taking two slots. Configurable via `StackOnTakeAll`.
- Ignore torches: enemies no longer stop to attack torches as structures. Only affects monsters simulated on your
  machine, so singleplayer. Configurable via `IgnoreTorches`.

### Changed

- Config sections: `RestoreShield` moved from `Weapon switching` to `Combat`, and `IgnoreTorches` from `Combat` to the new
  `Enemies` section. A moved setting goes back to its default once, so check it after updating.
- "Stack on tombstone pickup" is now part of "Stack on take all", which covers tombstones too. The `StackOnTombstonePickup`
  setting is replaced by `StackOnTakeAll`; a leftover `StackOnTombstonePickup` line in your config file is ignored.

## [0.1.0] - 2026-10-15

### Added

- Restore shield: switching from a bow or two-handed weapon back to a one-handed weapon
  re-equips the shield that was dropped. Configurable via `RestoreShield`.
- Push boat: `[E] Push boat` interaction when standing next to a boat, to push it away from you.
  Not available while swimming or standing on the boat. Configurable via `PushBoat`.
- Stack on tombstone pickup: after taking everything from your tombstone, partial stacks of the same item in your
  inventory are merged instead of taking two slots. Configurable via `StackOnTombstonePickup`.
- Restore tombstone slots: taking everything from a tombstone puts each item back in its original slot, moving whatever
  you picked up there since to a free slot. Configurable via `RestoreTombstoneSlots`.
