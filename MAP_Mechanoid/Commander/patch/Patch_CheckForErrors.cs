using HarmonyLib;
using Verse;
using RimWorld;
using System.Collections.Generic;
using RimWorld.Planet;
using Verse.AI;
using System.Reflection;

namespace MAP.Commander.patch
{
    [HarmonyPatch(typeof(Dialog_FormCaravan), "CheckForErrors")]
    public static class CheckForErrors_Patch
    {
        static bool Prefix(List<Pawn> pawns, ref bool __result,ref Dialog_FormCaravan __instance)
        {
            // 使用AccessTools获取私有字段的值
            var reformField = AccessTools.Field(typeof(Dialog_FormCaravan), "reform");
            bool reform = (bool)reformField.GetValue(__instance);

            var destinationTileField = AccessTools.Field(typeof(Dialog_FormCaravan), "destinationTile");
            int destinationTile = (int)destinationTileField.GetValue(__instance);

            var startingTileField = AccessTools.Field(typeof(Dialog_FormCaravan), "startingTile");
            int startingTile = (int)startingTileField.GetValue(__instance);

            var transferablesField = AccessTools.Field(typeof(Dialog_FormCaravan), "transferables");
            List<TransferableOneWay> transferables = (List<TransferableOneWay>)transferablesField.GetValue(__instance);

			var mustChooseRouteProperty = AccessTools.Property(typeof(Dialog_FormCaravan), "MustChooseRoute");
			bool mustChooseRoute = (bool)mustChooseRouteProperty.GetValue(__instance);

			var massUsageProperty = AccessTools.Property(typeof(Dialog_FormCaravan), "MassUsage");
			float massUsage = (float)massUsageProperty.GetValue(__instance);

			var massCapacityProperty = AccessTools.Property(typeof(Dialog_FormCaravan), "MassCapacity");
			float massCapacity = (float)massCapacityProperty.GetValue(__instance);

			var flashMassMethod = AccessTools.Method(typeof(Dialog_FormCaravan), "FlashMass");


			//判断是否有commander
			if (pawns.Any(pawn => pawn.def.defName == "MAP_Mech_Commander"))
			{
				if (mustChooseRoute && destinationTile < 0)
				{
					return true;
				}
				if (!reform && startingTile < 0)
				{
					return true;
				}
				if (!pawns.Any((Pawn x) => CaravanUtility.IsOwner(x, Faction.OfPlayer) && !x.Downed))
				{
					return true;
				}
				if (!reform && massUsage > massCapacity)
				{
					return true;
				}
				for (int i = 0; i < transferables.Count; i++)
				{
					if (transferables[i].ThingDef.category != ThingCategory.Item)
					{
						continue;
					}
					int countToTransfer = transferables[i].CountToTransfer;
					int num = 0;
					if (countToTransfer <= 0)
					{
						continue;
					}
					for (int j = 0; j < transferables[i].things.Count; j++)
					{
						Thing t = transferables[i].things[j];
						if (!t.Spawned || pawns.Any((Pawn x) => (x.IsColonist || x.def.defName == "MAP_Mech_Commander") && x.CanReach(t, PathEndMode.Touch, Danger.Deadly)))
						{
							num += t.stackCount;
							if (num >= countToTransfer)
							{
								break;
							}
						}
					}
					if (num < countToTransfer)
					{						
						return true;
					}
				}
				__result = true;
				Log.Message($"CheckForError have change by commnader");
				return false;				
			}

			else
			{
				return true;
			}
        }
    }
}
