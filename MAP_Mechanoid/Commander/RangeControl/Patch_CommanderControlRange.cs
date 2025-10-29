using System.Collections.Generic;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace MAP.Commander.RangeControl
{
	[HarmonyPatch(typeof(MechanitorUtility), "InMechanitorCommandRange")]
	internal class Patch_CommanderControlRange
	{
		private static void Postfix(Pawn mech, LocalTargetInfo target, ref bool __result)
		{
			if (__result)
			{
				return;
			}
			if (mech.def.defName == "MAP_Mech_Commander")
			{
				__result = true;
			}
			Pawn overseer = mech.GetOverseer();
			List<Pawn> overseenPawns = overseer.mechanitor.OverseenPawns;
			for (int i = 0; i < overseenPawns.Count; i++)
			{
				if (overseenPawns[i].def.defName == "MAP_Mech_Commander"&& overseenPawns[i].IsColonyMech) //&& overseenPawns[i].Drafted)
				{
					Map mapHeld = overseenPawns[i].MapHeld;
					GlobalTargetInfo globalTargetInfo = target.ToGlobalTargetInfo(Find.CurrentMap);
					if ((float)overseenPawns[i].Position.DistanceToSquared(target.Cell) < 2490.01f && globalTargetInfo.Map == mapHeld)
					{
						__result = true;
						break;
					}
				}
			}
		}
	}
}
