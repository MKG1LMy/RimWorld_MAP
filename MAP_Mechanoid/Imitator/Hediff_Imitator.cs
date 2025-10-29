using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.MAP_Mechanoid.Imitator
{
    class Hediff_Imitator : HediffWithComps
    {
		public Pawn originalPawn;

        public override void PostAdd(DamageInfo? dinfo)
        {
            base.PostAdd(dinfo);
            Pawn pawn = this.pawn;

            // 确保 pawn 不为空
            if (pawn == null)
            {
                Log.Error("Hediff_Imitator: pawn is null in CompPostMake.");
                return;
            }

            // 确保 pawn 拥有 AbilityComp
            if (pawn.abilities == null)
            {
                Log.Error("Hediff_Imitator: pawn abilities are null.");
                return;
            }

            // 获取 AbilityDef
            AbilityDef abilityDef = MAP_ModDefof.MAP_ProceduralDischarge;
            if (abilityDef == null)
            {
                Log.Error("Hediff_Imitator: AbilityDef 'MAP_ProceduralDischarge' not found.");
                return;
            }

            // 添加能力
            if (!pawn.abilities.abilities.Any(a => a.def == abilityDef))
            {
                pawn.abilities.GainAbility(abilityDef);
                Log.Message($"Hediff_Imitator: Ability 'MAP_ProceduralDischarge' added to pawn {pawn.Name}.");

                // 设置 ability 的 originalPawn
                Ability ability = pawn.abilities.GetAbility(abilityDef);
                if (ability != null && ability.comps != null)
                {
                    foreach (var comp in ability.comps)
                    {
                        if (comp is CompAbilityEffect_ProceduralDischarge dischargeComp)
                        {
                            dischargeComp.originalPawn = originalPawn;
                            Log.Message($"Hediff_Imitator: Set originalPawn for ability 'MAP_ProceduralDischarge' on pawn {pawn.Name}.");
                        }
                    }
                }
            }
            else
            {
                Log.Message($"Hediff_Imitator: Pawn {pawn.Name} already has the ability 'MAP_ProceduralDischarge'.");
            }
        }

        public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
        {
            base.Notify_PawnDied(dinfo, culprit);

            // 确保 originalPawn 不为空
            if (originalPawn == null)
            {
                Log.Error("Hediff_Imitator: originalPawn is null.");
                return;
            }

            // 将新生成的 pawn 放置在原 pawn 的位置
            if (pawn.Corpse != null)
            {
                GenSpawn.Spawn(originalPawn, pawn.Corpse.Position, pawn.Corpse.Map);
            }
            else
            {
                Log.Error("Hediff_Imitator: pawn.Corpse is null.");
            }

            // 移除当前 pawn（即死去的角色）
            if (pawn != null && pawn.Corpse != null)
            {
                pawn.Corpse.Destroy();
            }

            originalPawn.Kill(dinfo);

            // 输出日志确认操作
            Log.Message($"Hediff_Imitator: Pawn {pawn.Name} was destroyed and a copy of {originalPawn.Name} was generated and killed.");
        }

    }
}
