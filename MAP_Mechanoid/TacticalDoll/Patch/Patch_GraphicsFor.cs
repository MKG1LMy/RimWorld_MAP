using HarmonyLib;
using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Reflection;

namespace MAP.TacticalDoll.Patch
{
    [HarmonyPatch(typeof(PawnRenderNode_Apparel), "GraphicsFor")]
    public static class GraphicsFor_Patch
    {
        static bool Prefix(ref IEnumerable<Graphic> __result, Pawn pawn, PawnRenderNode_Apparel __instance)
        {
            if (pawn.def.defName == "MAP_Mech_AssaultTacticalDoll"&& __instance.apparel!=null)
            {
                __result = ModifiedMethod(pawn, __instance);
                return false;
            }
            else if (__instance.apparel == null)
            { return false; }
            return true;
        }

        private static IEnumerable<Graphic> ModifiedMethod(Pawn pawn, PawnRenderNode_Apparel __instance)
        {
            if (ApparelGraphicRecordGetter.TryGetGraphicApparel(__instance.apparel, BodyTypeDefOf.Female, out var rec))
            {
                yield return rec.graphic;
            }
        }
    }
}
