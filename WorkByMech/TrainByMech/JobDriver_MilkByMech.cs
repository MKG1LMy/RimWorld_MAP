using RimWorld;
using Verse;


namespace TrainByMech

{
	public class JobDriver_MilkByMech : JobDriver_GatherAnimalBodyResourcesByMech
	{
		protected override float WorkTotal => 400f;

		protected override CompHasGatherableBodyResource GetComp(Pawn animal)
		{
			return animal.TryGetComp<CompMilkable>();
		}
	}

}
