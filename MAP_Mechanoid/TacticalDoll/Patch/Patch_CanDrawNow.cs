using HarmonyLib;
using Verse;
using UnityEngine;

namespace MAP.TacticalDoll.Patch
{
    [HarmonyPatch(typeof(PawnRenderNodeWorker_Apparel_Body))]
    [HarmonyPatch("CanDrawNow")]
    public static class Patch_PawnRenderNodeWorker_Apparel_Body_CanDrawNow
    {
        public static bool Prefix(PawnRenderNode node, PawnDrawParms parms, ref bool __result)
        {
            if (MAP.TacticalDoll.List_Defname.DefNames.Contains(parms.pawn.def.defName))
            {
                __result = true;
                return false; // Skip the original method
            }
            return true; // Continue to the original method
        }
    }

    [HarmonyPatch(typeof(PawnRenderNodeWorker_Apparel_Head))]
    [HarmonyPatch("CanDrawNow")]
    public static class Patch_PawnRenderNodeWorke_Apparel_Head_CanDrawNow
    {
        public static bool Prefix(PawnRenderNode n, PawnDrawParms parms, ref bool __result)
        {
            if (MAP.TacticalDoll.List_Defname.DefNames.Contains(parms.pawn.def.defName))
            {
                __result = true;
                return false; // Skip the original method
            }
            return true; // Continue to the original method
        }
    }

    [HarmonyPatch(typeof(PawnRenderTree))]
    [HarmonyPatch("ShouldAddNodeToTree")]
    public class PawnRenderTree_ShouldAddNodeToTree_Patch
    {
        static void Postfix(ref bool __result, PawnRenderNodeProperties props,ref PawnRenderTree __instance)
        {
            if (!__result && (props.workerClass == typeof(PawnRenderNodeWorker_Apparel_Body)|| props.workerClass == typeof(PawnRenderNodeWorker_Apparel_Head)) && MAP.TacticalDoll.List_Defname.DefNames.Contains(__instance.pawn.def.defName))
            {
                __result = true;
                Log.Message($"[PawnRenderTree_ShouldAddNodeToTree_Patch] Patch applied for pawn {__instance.pawn.LabelShort}, workerClass: {props.workerClass}, defName: {__instance.pawn.def.defName}");
            }
        }
    }

    [HarmonyPatch(typeof(PawnRenderTree))]
    [HarmonyPatch("SetupDynamicNodes")]
    public class PawnRenderTree_SetupDynamicNodes_Patch
    {
        static void Postfix(PawnRenderTree __instance)
        {
            Pawn pawn = __instance.pawn;
            if (MAP.TacticalDoll.List_Defname.DefNames.Contains(pawn.def.defName))
            {
                Traverse.Create(__instance).Method("SetupApparelNodes").GetValue();
                // 添加调试日志
                Log.Message("SetupApparelNodes() invoked for MAP_Mech_AssaultTacticalDoll.");
            }
        }
    }
}
