using HarmonyLib;
using RimWorld;
using Verse;

namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(Pawn), "IsColonist", MethodType.Getter)]
    public static class IsColonist_Patch
    {
        static void Postfix(Pawn __instance, ref bool __result)
        {
            // 如果结果是false，判断对象pawn是否是commander且属于玩家派系
            if (!__result && __instance.def.defName == "MAP_Mech_Commander" && __instance.Faction != null && __instance.Faction.IsPlayer)
            {
                // 如果是，则将结果改写为true
                __result = true;
            }
        }
    }
}
