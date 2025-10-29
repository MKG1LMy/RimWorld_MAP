using HarmonyLib;
using RimWorld;
using System.Linq;
using Verse;
using System.Collections.Generic;
using RimWorld.Planet;


namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(TaleRecorder), "RecordTale")]
    public static class TaleRecorder_Patch
    {
        static bool Prefix(TaleDef def, ref object[] args)
        {
            if (def == TaleDefOf.CaravanAmbushDefeated)
            {
                Map map = args[0] as Map;
                if (map == null || map.mapPawns.FreeColonists == null || !map.mapPawns.FreeColonists.Any())
                {
                    return false; // 如果为null或者空，阻止原方法的执行
                }
                return true;

            }
            else { return true; }
            
        }
    }
}
