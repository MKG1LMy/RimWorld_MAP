using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;
using System.Reflection;
using UnityEngine;


namespace MAP.TacticalDoll.Patch
{
    [HarmonyPatch(typeof(ITab_Pawn_Gear), "CanControlColonist", MethodType.Getter)]
    public static class CanControlColonist_Patch
    {

        static void Postfix(ref bool __result, ITab_Pawn_Gear __instance)
        {
            PropertyInfo propertyInfo = typeof(ITab_Pawn_Gear).GetProperty("SelPawnForGear", BindingFlags.NonPublic | BindingFlags.Instance);
            // 获取属性值
            Pawn selPawnForGear = (Pawn)propertyInfo.GetValue(__instance);
            if (!__result && MAP.TacticalDoll.List_Defname.DefNames.Contains(selPawnForGear.def.defName))
            {
                __result = true;
            }
        }
    }
}
