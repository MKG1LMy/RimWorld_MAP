using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;

namespace MAP.TacticalDoll.PawnRenderTreeDoll
{
	public class PawnRenderNode_Doll_HeadMask : PawnRenderNode
	{
		public PawnRenderNode_Doll_HeadMask(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
			: base(pawn, props, tree)
		{
		}

		public override GraphicMeshSet MeshSetFor(Pawn pawn)
		{
			if (pawn.IsColonyMechPlayerControlled!=true)
			{
				return null;
			}
			return HumanlikeMeshPoolUtility.GetHumanlikeHeadSetForPawn(pawn);
		}

		public override Graphic GraphicFor(Pawn pawn)
		{
			return GraphicDatabase.Get<Graphic_Multi>(pawn.def.graphicData.maskPath, ShaderDatabase.Cutout);
		}

	}
}
