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
	public class PawnRenderNode_Doll : PawnRenderNode
	{
		public PawnRenderNode_Doll(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
			: base(pawn, props, tree)
		{
		}

		public override GraphicMeshSet MeshSetFor(Pawn pawn)
		{
			if (props.overrideMeshSize.HasValue)
			{
				return MeshPool.GetMeshSetForSize(props.overrideMeshSize.Value.x, props.overrideMeshSize.Value.y);
			}
			return HumanlikeMeshPoolUtility.GetHumanlikeHeadSetForPawn(pawn);
		}

		public override Graphic GraphicFor(Pawn pawn)
		{
			return GraphicDatabase.Get<Graphic_Multi>(pawn.def.graphicData.texPath, ShaderDatabase.Cutout, pawn.def.graphicData.maskPath);
		}

	}
}
