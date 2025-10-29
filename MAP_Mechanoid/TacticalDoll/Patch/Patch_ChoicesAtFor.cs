using HarmonyLib;
using RimWorld;
using System.Reflection;
using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using UnityEngine;


namespace MAP.TacticalDoll.Patch
{
    [HarmonyPatch(typeof(FloatMenuMakerMap))]
    [HarmonyPatch("ChoicesAtFor")]
    public static class FloatMenuMakerMap_ChoicesAtFor_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Vector3 clickPos, Pawn pawn, bool suppressAutoTakeableGoto, ref List<FloatMenuOption> __result)
        {
            if (MAP.TacticalDoll.List_Defname.DefNames.Contains(pawn.def.defName))
            {
                IntVec3 intVec = IntVec3.FromVector3(clickPos);
                List<FloatMenuOption> newOptions = new List<FloatMenuOption>();
                MethodInfo addHumanlikeOrdersMethod = typeof(FloatMenuMakerMap).GetMethod("AddHumanlikeOrders", BindingFlags.NonPublic | BindingFlags.Static);
                if (addHumanlikeOrdersMethod != null)
                {
                    object[] parameters = new object[] { clickPos, pawn, newOptions };
                    addHumanlikeOrdersMethod.Invoke(null, parameters);
                }
                __result.AddRange(newOptions);
            }
        }
    }
    









}
