using RimWorld;
using Verse;

namespace TrainByMech
{
	public class WorkGiver_MilkByMech : WorkGiver_GatherAnimalBodyResourcesByMech
	{
		protected override JobDef JobDef => JobDefOfTBM_Modified.MilkByMech;

		protected override CompHasGatherableBodyResource GetComp(Pawn animal)
		{
			return animal.TryGetComp<CompMilkable>();
		}
	}
}
