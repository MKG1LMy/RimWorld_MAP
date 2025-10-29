using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using RimWorld;
using Unity;
using UnityEngine;

namespace MAP.Infiniteimplant.LogicalCalculator
{
    public class HediffComp_LogicalCalculator : HediffComp
    {
        private HediffCompProperties_LogicalCalculator Props => (HediffCompProperties_LogicalCalculator)props;
        public Pawn Pawn => parent.pawn;

        float ResearchTimes = 1;




        public override void CompPostTick(ref float severityAdjustment)//统计层数
        {
            base.CompPostTick(ref severityAdjustment);

            if (Find.ResearchManager.GetProject() != null)
            {
                ResearchTimes = 1 * ((Hediff_Level)parent).level;
                Pawn actor = Pawn;
                float statValue = actor.GetStatValue(StatDefOf.ResearchSpeed);
                statValue *= 0.1f;
                Find.ResearchManager.ResearchPerformed(statValue, actor);
                actor.skills.Learn(SkillDefOf.Intellectual, 0.1f);
                actor.GainComfortFromCellIfPossible(true);

            }

        }




        public override void Notify_PawnKilled()
        {
            base.Notify_PawnKilled();

            // 创建一个新的Thing
            Thing thing = ThingMaker.MakeThing(Props.thingDef);
            thing.stackCount = ((Hediff_Level)parent).level;  // 设置数量

            // 在角色的位置生成这个Thing
            GenPlace.TryPlaceThing(thing, parent.pawn.Position, parent.pawn.Map, ThingPlaceMode.Near);

        }
       

    }
}
