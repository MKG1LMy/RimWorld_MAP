using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace ChildCareByMech
{
	public class WorkGiver_ChildCareTechByMech : WorkGiver_Scanner
	{


		public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn teacher)
		{
			return teacher.Map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
		}

		public override bool ShouldSkip(Pawn pawn, bool forced = false)
		{
			Pawn overseer = pawn.GetOverseer();//监管者获取
			if (!pawn.RaceProps.IsMechanoid)
			{
				return true;
			}
			if (ModsConfig.BiotechActive)
			{
				return !SchoolUtility.CanTeachNow(overseer);
			}
			return true;
		}

		public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			Pawn overseer = pawn.GetOverseer();//监管者获取
			if (!(t is Pawn pawn2) || overseer.skills == null || pawn2.skills == null)
			{
				return false;
			}
			if (SchoolUtility.NeedsTeacher(pawn2))
			{
				Thing thing = pawn2.CurJob.GetTarget(TargetIndex.A).Thing;
				if (thing != null && pawn.CanReserveSittableOrSpot(SchoolUtility.DeskSpotTeacher(thing)))
				{
					return true;
				}
			}
			return false;
		}

		public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			if (!(t is Pawn pawn2))
			{
				return null;
			}
			pawn2.CurJob.SetTarget(TargetIndex.B, pawn);
			return JobMaker.MakeJob(JobDefOfCCB_Modified.ChildCareTechByMech, pawn2.CurJob.GetTarget(TargetIndex.A), pawn2);
		}
	}
}
