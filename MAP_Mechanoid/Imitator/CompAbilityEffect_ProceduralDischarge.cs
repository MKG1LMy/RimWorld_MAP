using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;
using Verse.Sound;


namespace MAP.MAP_Mechanoid.Imitator
{
    public class CompAbilityEffect_ProceduralDischarge : CompAbilityEffect
    {
		public Pawn originalPawn;
		public new CompProperties_ProceduralDischarge Props => (CompProperties_ProceduralDischarge)props;

		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
            // 获取施法者
            Pawn caster = parent.pawn;
            if (caster == null)
            {
                Log.Error("CompAbilityEffect_ProceduralDischarge: caster is null.");
                return;
            }

            // 确保 originalPawn 不为空
            if (originalPawn == null)
            {
                Log.Error("CompAbilityEffect_ProceduralDischarge: originalPawn is null.");
                return;
            }

            // 获取施法者的当前位置和地图
            IntVec3 position = caster.Position;
            Map map = caster.Map;

            if (position == null || map == null)
            {
                Log.Error("CompAbilityEffect_ProceduralDischarge: caster position or map is null.");
                return;
            }

            // 设置 originalPawn 的位置和地图
            GenSpawn.Spawn(originalPawn, position, map);
            caster.Destroy();
        }

		public override bool AICanTargetNow(LocalTargetInfo target)
		{
			return false;
		}
	}
}
