using UnityEngine;
using Verse;

namespace MAP.Commander.RangeControl
{
    class CompCommanderControRanger : ThingComp
    {
		public override void PostDraw()
		{
			base.PostDraw();
			Pawn pawn = parent as Pawn;
			if (pawn.Drafted)
			{
				GenDraw.DrawRadiusRing(parent.Position, 49.9f, Color.white);
			}
		}
	}
}
