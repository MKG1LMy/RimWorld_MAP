using HarmonyLib;
using Verse;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using System.Reflection.Emit;

namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(CaravanUtility), nameof(CaravanUtility.IsOwner))]
    internal static class Patch_CaravanUtility_IsOwner
    {
        private static void Postfix(ref bool __result, Pawn pawn, Faction caravanFaction)
        {
            if (!__result && pawn.def.defName == "MAP_Mech_Commander")
            {
                //Log.Message($"IsOwner method called with parameters: pawn={pawn}, caravanFaction={caravanFaction}, result={__result}");
                __result = true;
            }
        }
    }
}


