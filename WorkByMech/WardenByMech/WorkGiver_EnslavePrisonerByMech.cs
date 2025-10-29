using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class WorkGiver_EnslavePrisonerByMech : WorkGiver_Warden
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
			if (!ModLister.CheckIdeology("WorkGiver_Warden_Enslave"))
			{
				return null;
			}
			if (!ShouldTakeCareOfPrisoner(pawn, t))
			{
				return null;
			}
			Pawn pawn2 = (Pawn)t;
			if (pawn2.InMentalState)
			{
				JobFailReason.Is("PawnIsInMentalState".Translate(pawn2));
				return null;
			}
			bool flag = pawn2.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.Enslave);
			bool flag2 = pawn2.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.ReduceWill);
			if ((flag || flag2) && pawn2.guest.ScheduledForInteraction && pawn2.guest.IsPrisoner && (!flag2 || pawn2.guest.will > 0f) && (!pawn2.Downed || pawn2.InBed()) && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking) && pawn.CanReserve(t) && pawn2.Awake() && new HistoryEvent(HistoryEventDefOf.EnslavedPrisoner, pawn.Named(HistoryEventArgsNames.Doer)).Notify_PawnAboutToDo_Job())
			{
				if (flag)
				{
					return JobMaker.MakeJob(JobDefOfWBM_Modified.EnslavePrisonerByMech, t);
				}
				return JobMaker.MakeJob(JobDefOfWBM_Modified.EnslavePrisonerByMech, t);
			}
			return null;
		}
	}
}

