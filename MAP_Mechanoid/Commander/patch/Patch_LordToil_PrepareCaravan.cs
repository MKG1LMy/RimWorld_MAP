using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace MAP.Commander.patch
{
    //拿东西
    [HarmonyPatch(typeof(LordToil_PrepareCaravan_GatherItems), "UpdateAllDuties")]
    public static class UpdateAllDuties_Patch
    {
        static void Postfix(LordToil_PrepareCaravan_GatherItems __instance)
        {
            // 循环所有pawn
            for (int i = 0; i < __instance.lord.ownedPawns.Count; i++)
            {
                Pawn pawn = __instance.lord.ownedPawns[i];
                // 如果有commander则将其mindstate改成iscolonist需要执行的
                if (pawn.def.defName == "MAP_Mech_Commander")
                {
                    pawn.mindState.duty = new PawnDuty(DutyDefOf.PrepareCaravan_GatherItems);
                    Log.Message($"have give GatherItems job to commnader");
                }
            }
        }
    }

    //带人
    [HarmonyPatch(typeof(LordToil_PrepareCaravan_GatherDownedPawns), "UpdateAllDuties")]
    public static class UpdateAllDuties_GatherDownedPawns_Patch
    {
        static void Postfix(LordToil_PrepareCaravan_GatherDownedPawns __instance)
        {
            // 使用AccessTools获取保护字段的值
            var meetingPointField = AccessTools.Field(typeof(LordToil_PrepareCaravan_GatherDownedPawns), "meetingPoint");
            IntVec3 meetingPoint = (IntVec3)meetingPointField.GetValue(__instance);

            var exitSpotField = AccessTools.Field(typeof(LordToil_PrepareCaravan_GatherDownedPawns), "exitSpot");
            IntVec3 exitSpot = (IntVec3)exitSpotField.GetValue(__instance);
            // 循环所有pawn
            for (int i = 0; i < __instance.lord.ownedPawns.Count; i++)
            {
                Pawn pawn = __instance.lord.ownedPawns[i];
                // 如果有commander则将其mindstate改成iscolonist需要执行的
                if (pawn.def.defName == "MAP_Mech_Commander")
                {
                    pawn.mindState.duty = new PawnDuty(DutyDefOf.PrepareCaravan_GatherDownedPawns, meetingPoint,exitSpot);
                    Log.Message($"have give GatherDownedPawns job to commnader");
                }
            }
        }
    }

    //带动物
    [HarmonyPatch(typeof(LordToil_PrepareCaravan_RopeAnimals), "UpdateAllDuties")]
    public static class UpdateAllDuties_RopeAnimals_Patch
    {
        static void Postfix(LordToil_PrepareCaravan_RopeAnimals __instance)
        {
            // 使用AccessTools获取受保护字段的值
            var ropeeLimitField = AccessTools.Field(typeof(LordToil_PrepareCaravan_RopeAnimals), "ropeeLimit");
            int? ropeeLimit = (int?)ropeeLimitField.GetValue(__instance);

            // 使用AccessTools获取受保护方法的值
            var makeRopeDutyMethod = AccessTools.Method(typeof(LordToil_PrepareCaravan_RopeAnimals), "MakeRopeDuty");
            PawnDuty makeRopeDuty = (PawnDuty)makeRopeDutyMethod.Invoke(__instance, null);

            // 循环所有pawn
            for (int i = 0; i < __instance.lord.ownedPawns.Count; i++)
            {
                Pawn pawn = __instance.lord.ownedPawns[i];
                // 如果有commander则将其mindstate改成iscolonist需要执行的
                if (pawn.def.defName == "MAP_Mech_Commander")
                {
                    pawn.mindState.duty = makeRopeDuty;
                    pawn.mindState.duty.ropeeLimit = ropeeLimit;
                    Log.Message($"have give RopeAnimals job to commnader");
                }
            }
        }

        //计时器
        [HarmonyPatch(typeof(LordToil_PrepareCaravan_GatherItems), "LordToilTick")]
        public static class LordToilTick_Patch
        {
            static bool Prefix(LordToil_PrepareCaravan_GatherItems __instance)
            {
               
                //查找是否有commander
                for (int i = 0; i < __instance.lord.ownedPawns.Count; i++)
                {
                    Pawn pawn = __instance.lord.ownedPawns[i];
                    if (pawn.def.defName == "MAP_Mech_Commander" && pawn.mindState.lastJobTag != JobTag.WaitingForOthersToFinishGatheringItems)
                    {
                        return false;
                    }
                }



                return true; // 否则，继续执行原方法
            }
        }
    }
}
