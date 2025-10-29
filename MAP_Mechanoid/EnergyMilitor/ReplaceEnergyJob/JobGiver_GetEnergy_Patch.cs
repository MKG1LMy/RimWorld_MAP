
using HarmonyLib;
using RimWorld;
using Verse;
using MAP.MAP_Mechanoid.EnergyMilitor.Comp;

namespace MAP.MAP_Mechanoid.EnergyMilitor.ReplaceEnergyJob
{
    [HarmonyPatch]
    public static class JobGiver_GetEnergy_Patch
    {
        // 标记为使用 Harmony 补丁
        [HarmonyPatch(typeof(JobGiver_GetEnergy), "ShouldAutoRecharge")]
        [HarmonyPostfix]
        public static void ShouldAutoRechargePostfix(Pawn pawn, ref bool __result)
        {
            if (__result)
            {
                return;
            }
            // 检查返回值是否为 false
            if (!__result && pawn.def.defName == "MAP_Mech_EnergyMilitor")
            {
                // 尝试获取 CompReplacePower 组件
                CompReplacePower compReplacePower = pawn.TryGetComp<CompReplacePower>();
                if (compReplacePower != null )
                {
                    int backupEnergyCount = compReplacePower.backupEnergyCount;
                    if (backupEnergyCount != 2 && pawn.CurJob == null)
                    {
                        __result = true;
                    }
                }
            }
        }

        
    }
}
