using Verse;
using RimWorld;
using HarmonyLib;

namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(Pawn_SkillTracker), "SkillsTick")]
    public static class Patch_Pawn_SkillTracker_SkillsTick
    {
        static bool Prefix(Pawn_SkillTracker __instance)
        {
            Pawn pawn = Traverse.Create(__instance).Field("pawn").GetValue<Pawn>();
            if (pawn != null && pawn.def.defName == "MAP_Mech_Commander")
            {
                // 如果满足条件，那么就取消原始方法的执行
                return false;
            }

            // 如果不满足条件，那么就继续执行原始方法
            return true;
        }
    }
}
