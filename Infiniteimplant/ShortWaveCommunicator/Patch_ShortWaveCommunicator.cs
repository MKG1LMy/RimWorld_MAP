using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorld.Planet;
using Verse;

namespace MAP.Infiniteimplant.ShortWaveCommunicator
{
	[HarmonyPatch(typeof(MechanitorUtility), "InMechanitorCommandRange")]
	internal class Patch_ShortWaveCommunicator
	{
		private static void Postfix(Pawn mech, LocalTargetInfo target, ref bool __result)
		{
			if (__result)
			{
				return;
			}
			if (__result == false)
			{
				Pawn overseer = mech.GetOverseer();
				string defname = "ShortWaveCommunicator";
				Hediff existingHediff = overseer.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named(defname));
				Map mapHeld = overseer.MapHeld;
				GlobalTargetInfo globalTargetInfo = target.ToGlobalTargetInfo(Find.CurrentMap);

				if (overseer != null && existingHediff != null && globalTargetInfo.Map == mapHeld)
				{
					__result = true;					
				}				
			}
			
		}
	}
}
