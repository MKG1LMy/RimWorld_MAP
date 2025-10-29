using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;
using MAP.InfiniteBandWidth;

namespace MAP.InfiniteHemogen
{
    public class HediffComp_InfiniteHemogen : HediffComp
    {
        private HediffCompProperties_InfiniteHemogen Props => (HediffCompProperties_InfiniteHemogen)props;
        public Pawn Pawn => parent.pawn;

        int tickscount = 0;
        float extraHemogen = 1;


    
      
        public override void CompPostTick(ref float severityAdjustment)//统计层数
        {
            base.CompPostTick(ref severityAdjustment);

            // 根据Hediff的等级增加MechBandwidth的值
            extraHemogen = 1 * ((Hediff_Level)parent).level;


            if (tickscount < 0)
            {
                tickscount = 0;
            }
            else if (tickscount >= 2500)
            {
                float offsetnumber = extraHemogen / 2400;
                tickscount = 0;
                GeneUtility.OffsetHemogen(parent.pawn, offsetnumber);
            }
            else 
            {
                tickscount += 1;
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

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref tickscount, "tickscount");
        }

    }

}
