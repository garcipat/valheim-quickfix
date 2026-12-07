using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace ValheimQuickFix
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "dev.pgarcia.valheim.quickfix";
        public const string PluginName = "Valheim QuickFix";
        // Comes from the release tag via the build (see Directory.Build.props); 0.0.0-dev for local builds.
        public const string PluginVersion = BuildInfo.Version;

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> RestoreShieldEnabled;
        internal static ConfigEntry<bool> PushBoatEnabled;
        internal static ConfigEntry<bool> BoatZoomAboardEnabled;
        internal static ConfigEntry<bool> StackOnTakeAllEnabled;
        internal static ConfigEntry<bool> RestoreTombstoneSlotsEnabled;
        internal static ConfigEntry<bool> FloorsNotLeakyEnabled;
        internal static ConfigEntry<bool> SkipStartupLogosEnabled;
        internal static ConfigEntry<bool> FairResourceRoundingEnabled;
        internal static ConfigEntry<bool> IgnoreTorchesEnabled;
        internal static ConfigEntry<bool> PlaceStacksKeepEquipmentEnabled;
        internal static ConfigEntry<bool> PlaceStacksKeepConsumablesEnabled;
        internal static ConfigEntry<bool> HideBeesWhenFullEnabled;
        internal static ConfigEntry<bool> HiveOnPoleSnapEnabled;
        internal static ConfigEntry<bool> MoreBearsEnabled;
        internal static ConfigEntry<bool> MoreWrithansEnabled;
        internal static ConfigEntry<bool> FulingCampsRespawnEnabled;
        internal static ConfigEntry<float> FulingCampsRespawnMinutes;
        internal static ConfigEntry<float> FulingCampsTotemRadius;
        internal static ConfigEntry<bool> MeaningfulToolUpgradesEnabled;
        internal static ConfigEntry<bool> RepairAllOnHoldEnabled;
        internal static ConfigEntry<bool> PortalPressOrHoldEnabled;
        internal static ConfigEntry<bool> PortalTagSignEnabled;
        internal static ConfigEntry<bool> SmelterFillOnHoldEnabled;
        internal static ConfigEntry<bool> CookingXpByTimeEnabled;
        internal static ConfigEntry<bool> ProportionalCraftBonusEnabled;
        internal static ConfigEntry<bool> GhostPortalPlayersEnabled;
        internal static ConfigEntry<bool> EnhancedInteractionReachEnabled;
        internal static ConfigEntry<bool> SmoothLaddersEnabled;
        internal static ConfigEntry<bool> SittingStaminaRegenEnabled;
        internal static ConfigEntry<bool> IgnoreWorkbenchEnabled;
        internal static ConfigEntry<bool> FavoritesFirstEnabled;
        internal static ConfigEntry<bool> BowZoomEnabled;
        internal static ConfigEntry<bool> ForgetDeletedPinsEnabled;
        internal static ConfigEntry<bool> PauseOnMapEnabled;
        internal static ConfigEntry<bool> VisiblePlayerMarkerEnabled;
        internal static ConfigEntry<bool> LowHealthWarningEnabled;
        internal static ConfigEntry<bool> RetryWrongPasswordEnabled;
        internal static ConfigEntry<bool> RandomSleepTextEnabled;
        internal static ConfigEntry<float> BowZoomMagnification;
        internal static ConfigEntry<float> SittingStaminaMultiplier;
        internal static ConfigEntry<float> ChopTierBonus;
        internal static ConfigEntry<float> PickaxeTierBonus;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            RestoreShieldEnabled = Config.Bind(
                "Gear",
                "RestoreShield",
                true,
                "Re-equip the shield automatically when switching from a bow or two-handed weapon back to a one-handed weapon.");

            PushBoatEnabled = Config.Bind(
                "Building & Travel",
                "PushBoat",
                true,
                "Show a \"Push boat\" interaction when standing next to a boat, to push it away from you (e.g. off a beach).");

            BoatZoomAboardEnabled = Config.Bind(
                "Building & Travel",
                "BoatZoomAboard",
                true,
                "Zoom the camera out as far as at the helm whenever you are aboard a boat, for example sitting or standing on deck, instead of only while steering.");

            StackOnTakeAllEnabled = Config.Bind(
                "Inventory",
                "StackOnTakeAll",
                true,
                "After using \"Take all\" on any container (chests, tombstones, ...), merge partial stacks of the same item in your inventory so they don't take two slots.");

            RestoreTombstoneSlotsEnabled = Config.Bind(
                "Inventory",
                "RestoreTombstoneSlots",
                true,
                "When taking everything from a tombstone, put each item back in its original slot, moving whatever you picked up there since to a free slot.");

            FloorsNotLeakyEnabled = Config.Bind(
                "Building & Travel",
                "FloorsNotLeaky",
                true,
                "Count floors (wooden floors, stone floors, ...) as a roof for whoever stands under them, so a second storey keeps the rain off you.");

            SkipStartupLogosEnabled = Config.Bind(
                "General",
                "SkipStartupLogos",
                true,
                "Skip the Coffee Stain and Iron Gate logos shown when the game starts. The Unity splash screen cannot be skipped.");

            FairResourceRoundingEnabled = Config.Bind(
                "Enemies & Drops",
                "FairResourceRounding",
                true,
                "With a fractional resource rate in the world settings (for example 1.5x), round the number of dropped resources up or down at random instead of always up, so 1.5x averages 1.5 and 4.5 gives 4 or 5.");

            IgnoreTorchesEnabled = Config.Bind(
                "Enemies & Drops",
                "IgnoreTorches",
                true,
                "Enemies ignore torches instead of stopping to attack them as structures. Only affects monsters simulated on your machine (always the case in singleplayer).");

            PlaceStacksKeepEquipmentEnabled = Config.Bind(
                "Inventory",
                "PlaceStacksKeepEquipment",
                true,
                "\"Place stacks\" (and holding E on a container) no longer moves weapons and tools into a container that already holds one with the same name. Ammo, materials and other items are moved as before.");

            PlaceStacksKeepConsumablesEnabled = Config.Bind(
                "Inventory",
                "PlaceStacksKeepConsumables",
                true,
                "\"Place stacks\" (and holding E on a container) no longer moves cooked and brewed food and potions into a container that already holds some. Raw food such as berries and mushrooms is still moved. Turn this off to keep restocking chests with all of them.");

            HideBeesWhenFullEnabled = Config.Bind(
                "Building & Travel",
                "HideBeesWhenFull",
                true,
                "Hide the bees around a beehive while it is full, so you can tell from a distance that there is honey to take. They come back once you take it.");

            HiveOnPoleSnapEnabled = Config.Bind(
                "Building & Travel",
                "HiveSnapsToPoleMiddle",
                true,
                "While placing a beehive, pressing Q (or E) to pick its snap point also offers a snap point halfway along nearby poles, so the hive can sit in the middle of a pole.");

            MoreBearsEnabled = Config.Bind(
                "Enemies & Drops",
                "MoreBears",
                false,
                "Make bears easier to find: they get a spawn roll every 17 minutes instead of every 33, up to two can live in an area, and drop their trophy 20% of the time instead of 10%. Takes effect on the next game start, and only when your machine runs the spawning (singleplayer or hosting).");

            MoreWrithansEnabled = Config.Bind(
                "Enemies & Drops",
                "MoreWrithans",
                false,
                "Make Writhans easier to find: they get a spawn roll every 33 minutes instead of every 67 with a 15% chance instead of 10%, and still only one lives in an area at a time. Takes effect on the next game start, and only when your machine runs the spawning (singleplayer or hosting).");

            FulingCampsRespawnEnabled = Config.Bind(
                "Enemies & Drops",
                "FulingCampsRespawn",
                false,
                "Fuling camps slowly refill while a totem stands: every half hour (FulingCampsRespawnMinutes), up to two cleared Fulings near a totem come back, like Growths at a tar pit. Smash the totem to clear the camp for good. Only works when your machine runs the spawning (singleplayer or hosting); on a server, everyone sees the respawned Fulings.");

            FulingCampsRespawnMinutes = Config.Bind(
                "Enemies & Drops",
                "FulingCampsRespawnMinutes",
                30f,
                new ConfigDescription(
                    "FulingCampsRespawn: minutes between two waves at the same totem, from 10 to 120. Each wave brings back up to two Fulings.",
                    new AcceptableValueRange<float>(10f, 120f)));

            FulingCampsTotemRadius = Config.Bind(
                "Enemies & Drops",
                "FulingCampsTotemRadius",
                50f,
                new ConfigDescription(
                    "FulingCampsRespawn: how far from a totem, in metres, Fulings come back, from 10 to 100.",
                    new AcceptableValueRange<float>(10f, 100f)));

            MeaningfulToolUpgradesEnabled = Config.Bind(
                "Gear",
                "MeaningfulToolUpgrades",
                false,
                "Make a better tool material count for more than a higher upgrade level: axes and pickaxes deal extra chop / mining damage to trees, logs, stumps and rocks, growing with the tool's tier (stone 0, flint 1, bronze 2, iron 3 for axes). Combat damage is not affected.");

            BowZoomEnabled = Config.Bind(
                "Gear",
                "BowZoom",
                false,
                "With a bow or crossbow in hand, hold the block button (right mouse button by default) to zoom in a little, whether or not you are drawing. The zoom stays on across shots until you let go. With a bow or crossbow in hand, the block button only zooms; it no longer blocks.");

            BowZoomMagnification = Config.Bind(
                "Gear",
                "BowZoomMagnification",
                1.5f,
                new ConfigDescription(
                    "BowZoom: how much the view is magnified while zooming, from 1.1 (barely) to 3 (strong).",
                    new AcceptableValueRange<float>(1.1f, 3f)));

            RepairAllOnHoldEnabled = Config.Bind(
                "Crafting",
                "RepairAllOnHold",
                true,
                "Holding E on a workbench, forge or any other station that can repair repairs every damaged item you carry at once, instead of one per click of the Repair button. The station's hover text says so.");

            PortalPressOrHoldEnabled = Config.Bind(
                "Building & Travel",
                "PortalPressOrHold",
                false,
                "Pressing E on a portal sends you through it, and holding E opens the tag dialog to rename it. The opening of the portal can be aimed at, not only its frame.");

            PortalTagSignEnabled = Config.Bind(
                "Building & Travel",
                "PortalTagSign",
                true,
                "Show a sign with the portal's tag in white inside the ring of every tagged portal, so you can see where it leads without hovering it. The sign is only on your screen: it is not built, saved or seen by other players.");

            SmelterFillOnHoldEnabled = Config.Bind(
                "Crafting",
                "SmelterFillOnHold",
                true,
                "Holding E on the ore or fuel slot of a smelter, kiln, blast furnace, spinning wheel or other processing station fills it as full as it goes from what you carry, instead of one piece per press. A tap still adds one.");

            CookingXpByTimeEnabled = Config.Bind(
                "Crafting",
                "CookingXpByTime",
                true,
                "Food that takes longer to make gives more Cooking XP: taking food off a cooking station or oven gives XP by how long it cooked (lox meat more than boar meat, bread more than either), and cauldron recipes that need a higher cauldron level give more. Putting food on, and burnt food, give the usual amount.");

            ProportionalCraftBonusEnabled = Config.Bind(
                "Crafting",
                "ProportionalCraftBonus",
                true,
                "When a craft gives a bonus from your crafting skill, you get one more batch of what the recipe makes (20 more arrows, 1 more dish) instead of always 1 more item. When crafting several at once, every craft that gets the bonus adds one batch. The chance stays the game's. Cooking stations keep their +1.");

            GhostPortalPlayersEnabled = Config.Bind(
                "Building & Travel",
                "GhostPortalPlayers",
                true,
                "Another player walking into a portal stays solid in its opening for a couple of seconds and blocks you from following. While they stand in the opening they are made see-through and walk-through on your screen. Only affects what you see; each player needs the mod for themselves.");

            EnhancedInteractionReachEnabled = Config.Bind(
                "Building & Travel",
                "EnhancedInteractionReach",
                true,
                "Open chests and enter caves, crypts and other dungeons from 7.5 m instead of 5 m. Crafting stations open wherever you can point at them, instead of only when you stand right next to them. Everything else keeps the game's reach.");

            SmoothLaddersEnabled = Config.Bind(
                "Building & Travel",
                "SmoothLadders",
                true,
                "Walk smoothly up the ladders you build, instead of the game jumping you onto each rung, which can throw you off the ladder. Walking down, stairs and every other obstacle are not affected.");

            IgnoreWorkbenchEnabled = Config.Bind(
                "Building & Travel",
                "IgnoreWorkbench",
                false,
                "Build and deconstruct workbench pieces without a workbench nearby. Pieces that need another station (stonecutter, forge, ...) still need it. Materials are still needed, and you must have seen a workbench once to unlock its pieces. Only works in a singleplayer game (\"Start server\" unchecked); does nothing on a multiplayer server.");

            FavoritesFirstEnabled = Config.Bind(
                "Building & Travel",
                "FavoritesFirst",
                true,
                "In the build menu's \"By usage\" and \"By material\" tabs, show the pieces you marked as favorites first, so you don't have to switch to the Favorites tab to find them. A piece you mark moves up the next time the list is shown.");

            ForgetDeletedPinsEnabled = Config.Bind(
                "General",
                "ForgetDeletedPins",
                true,
                "Pins you delete from your map stay deleted when you read a map table, even if another player's copy is still on the table. Each world keeps its own list, saved with your character. To get a deleted pin back, turn this off, read the table, then turn it back on.");

            PauseOnMapEnabled = Config.Bind(
                "General",
                "PauseOnMap",
                true,
                "Pause the game while the large map is open, like the Esc menu does. Only when the game can pause at all: in a singleplayer game, or while hosting with nobody connected.");

            VisiblePlayerMarkerEnabled = Config.Bind(
                "General",
                "VisiblePlayerMarker",
                true,
                "Make your own arrow on the minimap and the large map easier to spot: it is drawn larger with a dark outline, and on the large map a thin ring keeps pulsing out from it.");

            LowHealthWarningEnabled = Config.Bind(
                "General",
                "LowHealthWarning",
                false,
                "Below 10% health, a red border pulses slowly around the edges of the screen. It fades out once you heal above 10%.");

            RetryWrongPasswordEnabled = Config.Bind(
                "General",
                "RetryWrongPassword",
                true,
                "After a wrong server password, ask for the password again instead of going back to the menu. Press Escape (B on a gamepad) in the password box to give up and return to the menu.");

            RandomSleepTextEnabled = Config.Bind(
                "General",
                "RandomSleepText",
                true,
                "When you go to bed, the sleep screen shows a random snore or sleepy mumble instead of always \"zzzZZZzzz\". The dream text afterwards is the game's own.");

            SittingStaminaRegenEnabled = Config.Bind(
                "General",
                "SittingStaminaRegen",
                false,
                "Stamina regenerates faster while you sit, on the ground or in a chair. How much faster is set by SittingStaminaMultiplier.");

            SittingStaminaMultiplier = Config.Bind(
                "General",
                "SittingStaminaMultiplier",
                1.5f,
                new ConfigDescription(
                    "SittingStaminaRegen: how much faster stamina regenerates while sitting, from 1 (no change) to 2 (twice as fast), in steps of 0.1. Stacks with the regen bonuses of status effects and food.",
                    new AcceptableValueRange<float>(1f, 2f)));
            SittingStaminaMultiplier.SettingChanged += (_, __) =>
            {
                var snapped = Patches.SittingStaminaRegenPatch.Multiplier();
                if (SittingStaminaMultiplier.Value != snapped)
                {
                    SittingStaminaMultiplier.Value = snapped;
                }
            };

            ChopTierBonus = Config.Bind(
                "Gear",
                "ChopTierBonus",
                5f,
                new ConfigDescription(
                    "MeaningfulToolUpgrades: chop damage added per tool tier. A tier-3 iron axe gets 3 times this. Axes gain 3 per upgrade level for comparison.",
                    new AcceptableValueRange<float>(0f, 50f)));

            PickaxeTierBonus = Config.Bind(
                "Gear",
                "PickaxeTierBonus",
                8f,
                new ConfigDescription(
                    "MeaningfulToolUpgrades: mining damage added per tool tier. A tier-2 iron pickaxe gets 2 times this. Pickaxes gain 4 to 5 per upgrade level for comparison. Higher than the axe value because pickaxe tiers start at 1.",
                    new AcceptableValueRange<float>(0f, 50f)));

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll();
            Patches.CrosshairPingPatch.RegisterWithRunningInput();
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
