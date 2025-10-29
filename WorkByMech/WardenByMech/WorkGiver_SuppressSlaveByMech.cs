using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class WorkGiver_SuppressSlaveByMech : WorkGiver_Warden
	{
		public override bool ShouldSkip(Pawn pawn, bool forced = false)
		{
			if (!pawn.RaceProps.IsMechanoid)
			{
				return true;
			}
			return false;
		}
		public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			if (!ModLister.CheckIdeology("Slave suppression"))
			{
				return null;
			}
			Pawn pawn2 = t as Pawn;
			if (!ShouldTakeCareOfSlave(pawn, pawn2))
			{
				return null;
			}
			if (pawn2.guest.slaveInteractionMode != SlaveInteractionModeDefOf.Suppress || pawn2.Downed || !pawn2.Awake() || !pawn.CanReserve(t))
			{
				return null;
			}
			Need_Suppression need_Suppression = pawn2?.needs.TryGetNeed<Need_Suppression>();
			if (need_Suppression == null || !need_Suppression.CanBeSuppressedNow || !pawn2.guest.ScheduledForSlaveSuppression)
			{
				return null;
			}
			return JobMaker.MakeJob(JobDefOfWBM_Modified.SuppressSlaveByMech, t);
		}
	}
}

