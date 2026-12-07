using System;
using HarmonyLib;

namespace ValheimQuickFix.Patches
{
    /// <summary>
    /// The camera may zoom out further on a boat (<c>m_maxDistanceBoat</c>), but <c>GameCamera.UpdateCamera</c> only
    /// uses that limit while the player holds the helm (<c>Player.GetControlledShip</c>); everywhere else it clamps the
    /// distance to <c>m_maxDistance</c>. A Prefix raises <c>m_maxDistance</c> to the boat limit for the duration of
    /// the call while the local player is aboard a ship (inside its volume, or sitting on it), and a Postfix puts the
    /// game's value back, so the game's own zoom handling keeps running.
    /// </summary>
    [HarmonyPatch(typeof(GameCamera), "UpdateCamera")]
    internal static class BoatZoomAboardPatch
    {
        private static void Prefix(GameCamera __instance, out float __state)
        {
            __state = -1f;
            try
            {
                if (!Plugin.BoatZoomAboardEnabled.Value)
                {
                    return;
                }

                var player = Player.m_localPlayer;
                if (player == null || player.IsDead())
                {
                    return;
                }

                if (Ship.GetLocalShip() == null && !player.IsAttachedToShip())
                {
                    return;
                }

                if (__instance.m_maxDistanceBoat <= __instance.m_maxDistance)
                {
                    return;
                }

                __state = __instance.m_maxDistance;
                __instance.m_maxDistance = __instance.m_maxDistanceBoat;
            }
            catch (Exception e)
            {
                Plugin.Log.LogError($"BoatZoomAboard: {e}");
            }
        }

        private static void Postfix(GameCamera __instance, float __state)
        {
            if (__state >= 0f)
            {
                __instance.m_maxDistance = __state;
            }
        }
    }
}
