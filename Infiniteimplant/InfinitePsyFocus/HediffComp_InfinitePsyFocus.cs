using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;
using MAP.InfiniteBandWidth;
using Verse.AI;
using Verse.Sound;

namespace MAP.InfinitePsyFocus
{
    public class HediffComp_InfinitePsyFocus : HediffComp
    {
        private HediffCompProperties_InfinitePsyFocus Props => (HediffCompProperties_InfinitePsyFocus)props;
        private Pawn Pawn => parent.pawn;
		private Mote psyfocusMote;
		protected Sustainer sustainer;
		protected const TargetIndex FocusInd = TargetIndex.C;
		private Thing Focus;
		private int level;
		private static float AnimaTreeSubplantProgressPerTick = 6.666667E-05f;
		private int ticktocomp = 0;

		public override void CompPostTick(ref float severityAdjustment)//统计层数
        {
            base.CompPostTick(ref severityAdjustment);
			if (ticktocomp < 600) { ticktocomp += 1; }
            else 
			{
				ticktocomp = 0;
				level = ((Hediff_Level)parent).level;
				Pawn_PsychicEntropyTracker psychicEntropy = parent.pawn.psychicEntropy;
				if (psychicEntropy != null && psychicEntropy.CurrentPsyfocus < psychicEntropy.TargetPsyfocus)
				{
					for (int i = 0; i < 60; i += 1)
					{ MeditationTick(); }
				}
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
			Scribe_Values.Look(ref ticktocomp, "ticktocomp");
		}

		protected void MeditationTick()
		{
			parent.pawn.skills.Learn(SkillDefOf.Intellectual, 0.018000001f);
			parent.pawn.GainComfortFromCellIfPossible();					
			if (!ModsConfig.RoyaltyActive || parent.pawn.psychicEntropy == null)
			{
				return;
			}
			parent.pawn.psychicEntropy.Notify_Meditated();
			if (parent.pawn.HasPsylink && parent.pawn.psychicEntropy.PsychicSensitivity > float.Epsilon)
			{								
				for (int i = 0; i < level; i++)
				{ parent.pawn.psychicEntropy.GainPsyfocus(Focus); }
			}

			if (ModsConfig.RoyaltyActive && MeditationFocusDefOf.Natural.CanPawnUse(parent.pawn))
			{
				int num = GenRadial.NumCellsInRadius(MeditationUtility.FocusObjectSearchRadius);
				for (int i = 0; i < num; i++)
				{
					IntVec3 c = parent.pawn.Position + GenRadial.RadialPattern[i];
					if (c.InBounds(parent.pawn.Map))
					{
						Plant plant = c.GetPlant(parent.pawn.Map);
						if (plant != null && plant.def == ThingDefOf.Plant_TreeAnima)
						{
							plant.TryGetComp<CompSpawnSubplant>()?.AddProgress(AnimaTreeSubplantProgressPerTick);
						}
					}
				}
			}
		}






	}

}
