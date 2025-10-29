// Assembly-CSharp, Version=1.5.8874.2866, Culture=neutral, PublicKeyToken=null
// RimWorld.WorkGiver_Warden_Convert
using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {


	public class WorkGiver_ConvertPrisonerByMech : WorkGiver_Warden
	{
		public override bool ShouldSkip(Pawn pawn, bool forced = false)
		{
			if (!pawn.RaceProps.IsMechanoid)
			{
				return true;
			}
			return false;
		}
		public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			if (!ModLister.CheckIdeology("WorkGiver_ConvertPrisonerByMech"))
			{
				return false;
			}
			if (!ShouldTakeCareOfPrisoner(pawn, t))
			{
				return false;
			}
			Pawn pawn2 = (Pawn)t;
			if (pawn2.InMentalState)
			{
				JobFailReason.Is("PawnIsInMentalState".Translate(pawn2));
				return false;
			}
			if (pawn2.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.Convert) && !pawn2.guest.ScheduledForInteraction)
			{
				JobFailReason.Is("PrisonerInteractedTooRecently".Translate());
				return false;
			}
			return base.HasJobOnThing(pawn, t, forced);
		}

		public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			if (!ModLister.CheckIdeology("WorkGiver_ConvertPrisonerByMech"))
			{
				return null;
			}
			if (!ShouldTakeCareOfPrisoner(pawn, t))
			{
				return null;
			}
			Pawn pawn2 = (Pawn)t;
			if (pawn2.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.Convert) && pawn2.guest.ScheduledForInteraction && pawn2.guest.IsPrisoner && (!pawn2.Downed || pawn2.InBed()) && pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking) && pawn.CanReserve(t) && pawn2.Awake())
			{
				return JobMaker.MakeJob(JobDefOfWBM_Modified.ConvertPrisonerByMech, t);
			}
			return null;
		}
	}

}

