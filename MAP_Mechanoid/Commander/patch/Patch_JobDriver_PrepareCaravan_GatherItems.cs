using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace MAP.Commander.patch
{
	[HarmonyPatch(typeof(JobDriver_PrepareCaravan_GatherItems), "IsUsableCarrier")]
	public static class IsUsableCarrier_Patch
	{
		static bool Prefix(Pawn p, Pawn forPawn, bool allowColonists, ref bool __result)
		{
			// 如果p是commander
			if (p.def.defName == "MAP_Mech_Commander")
			{
				__result = true;
				if (!p.IsFormingCaravan())
				{
					__result = false;

				}
				if (p == forPawn)
				{
					__result = true;
				}
				if (p.DestroyedOrNull() || !p.Spawned || p.inventory.UnloadEverything || !forPawn.CanReach(p, PathEndMode.Touch, Danger.Deadly))
				{
					__result = false;
				}
				Log.Message($"IsUsableCarrier have change by commnader");
				return false;
			}

			else
			{
				// 执行原方法
				return true;
			}
		}
	}
}
