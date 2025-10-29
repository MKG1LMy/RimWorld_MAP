using RimWorld;
using Verse;

namespace TrainByMech
{
	public class WorkGiver_ShearByMech : WorkGiver_GatherAnimalBodyResourcesByMech
	{
		protected override JobDef JobDef => JobDefOfTBM_Modified.ShearByMech;

		protected override CompHasGatherableBodyResource GetComp(Pawn animal)
		{
			return animal.TryGetComp<CompShearable>();
		}
	}
}
