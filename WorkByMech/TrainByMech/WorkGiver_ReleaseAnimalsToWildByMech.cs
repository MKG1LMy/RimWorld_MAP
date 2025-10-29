using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace TrainByMech
{
	public class WorkGiver_ReleaseAnimalsToWildByMech : WorkGiver_Scanner
	{
		public override PathEndMode PathEndMode => PathEndMode.OnCell;

		public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
		{
			foreach (Designation item in pawn.Map.designationManager.SpawnedDesignationsOfDef(DesignationDefOf.ReleaseAnimalToWild))
			{
				yield return item.target.Thing;
			}
		}

		public override bool ShouldSkip(Pawn pawn, bool forced = false)
		{
			if (pawn.RaceProps.IsMechanoid)
			{
				return !pawn.Map.designationManager.AnySpawnedDesignationOfDef(DesignationDefOf.ReleaseAnimalToWild); 
			}
			return true;
		}

		public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			if (!(t is Pawn pawn2) || !pawn2.IsNonMutantAnimal)
			{
				return false;
			}
			if (pawn.Map.designationManager.DesignationOn(t, DesignationDefOf.ReleaseAnimalToWild) == null)
			{
				return false;
			}
			if (pawn.Faction != t.Faction)
			{
				return false;
			}
			if (pawn2.InAggroMentalState || pawn2.Dead)
			{
				return false;
			}
			if (!pawn.CanReserve(t, 1, -1, null, forced))
			{
				return false;
			}
			if (!JobDriver_ReleaseAnimalToWild.TryFindClosestOutsideCell(t.Position, t.Map, TraverseParms.For(pawn), out var _))
			{
				JobFailReason.Is("NoReachableOutsideCell".Translate());
				return false;
			}
			return true;
		}

		public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
		{
			Job job = JobMaker.MakeJob(JobDefOfTBM_Modified.ReleaseAnimalToWildByMech, t);
			job.count = 1;
			return job;
		}
	}
}
