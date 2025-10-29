using RimWorld;
using Verse;


namespace TrainByMech
{
	public class JobDriver_ShearByMech : JobDriver_GatherAnimalBodyResourcesByMech
	{
		protected override float WorkTotal => 1700f;

		protected override CompHasGatherableBodyResource GetComp(Pawn animal)
		{
			return animal.TryGetComp<CompShearable>();
		}
	}

}
