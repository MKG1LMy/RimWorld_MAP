using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace TrainByMech
{
	public class WorkGiver_TrainByMech : WorkGiver_InteractAnimal
	{
		public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
		{
			return pawn.Map.mapPawns.SpawnedPawnsInFaction(pawn.Faction);
		}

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
			Pawn Overseer = pawn.GetOverseer();
			if (!(t is Pawn pawn2) || !pawn2.IsNonMutantAnimal)
			{
				return null;
			}
			if (pawn2.RaceProps.animalType == AnimalType.Dryad)
			{
				return null;
			}
			if (pawn2.Faction != Overseer.Faction)
			{
				return null;
			}
			if (pawn2.training == null)
			{
				return null;
			}
			if (pawn2.training.NextTrainableToTrain() == null)
			{
				return null;
			}
			if (!CanInteractWithAnimal(Overseer, pawn2, forced))
			{
				return null;
			}
			if (pawn2.RaceProps.EatsFood && pawn2.needs?.food != null && !HasFoodToInteractAnimal(pawn, pawn2))
			{
				Job job = TakeFoodForAnimalInteractJob(pawn, pawn2);
				if (job == null)
				{
					JobFailReason.Is(WorkGiver_InteractAnimal.NoUsableFoodTrans);
				}
				return job;
			}
			if (TrainableUtility.TrainedTooRecently(pawn2))
			{
				JobFailReason.Is(WorkGiver_InteractAnimal.AnimalInteractedTooRecentlyTrans);
				return null;
			}
			return JobMaker.MakeJob(JobDefOfTBM_Modified.TrainByMech, t);
		}
	}
}
