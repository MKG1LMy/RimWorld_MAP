using HarmonyLib;
using Verse;
using RimWorld;

namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(StatExtension), nameof(StatExtension.GetStatValue))]
    public static class GetStatValue_Patch
    {
        public static void Postfix(this Thing thing, StatDef stat, ref float __result, bool applyPostProcess = true, int cacheStaleAfterTicks = -1)
        {
            Pawn pawn = thing as Pawn;
            if (pawn != null && pawn.IsColonyMechPlayerControlled && stat== StatDefOf.TradePriceImprovement && pawn.def.defName == "MAP_Mech_Commander")
            {
                if (pawn.GetOverseer()!=null)
                {                    
                    Thing overseer = pawn.GetOverseer();
                    __result = stat.Worker.GetValue(overseer, applyPostProcess, cacheStaleAfterTicks);
                    //Log.Message($"Get pawn skiis from its overseer: pawn={pawn}, overseer={pawn.GetOverseer()}");
                }
            }
        }
    }
}
