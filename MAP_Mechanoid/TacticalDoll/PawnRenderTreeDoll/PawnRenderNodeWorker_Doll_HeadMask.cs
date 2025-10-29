using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace MAP.TacticalDoll.PawnRenderTreeDoll
{
    class PawnRenderNodeWorker_Doll_HeadMask : PawnRenderNodeWorker_FlipWhenCrawling
	{
		public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
		{
			if (parms.pawn.IsColonyMechPlayerControlled != true)
			{
				return false;
			}
			return true;
		}
	}
}
