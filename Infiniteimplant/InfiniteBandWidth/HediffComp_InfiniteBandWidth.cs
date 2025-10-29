using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;

namespace MAP.InfiniteBandWidth
{
    public class HediffComp_InfiniteBandWidth : HediffComp
    {
        private HediffCompProperties_InfiniteBandWidth Props => (HediffCompProperties_InfiniteBandWidth)props;
        public Pawn Pawn => parent.pawn;

        float extraMechBandwidth =5;
        Map map;
        string defName;
        private HediffDef HediffDef;
        Hediff hediff;
        WorldComponent_MAP_BandWidth myWorldComponent = Current.Game.World.GetComponent<WorldComponent_MAP_BandWidth>();

        //新建Hediff名字
        public override void CompPostMake()
        {
            base.CompPostMake();
            //新建Hediff名字
            defName = parent.pawn.thingIDNumber + "_MechBandwidthBoost";
            if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
            {
                HediffDef = new HediffDef();
                HediffDef.defName = defName;
                HediffDef.isBad = false;
                HediffDef.description = "Add mechanitor'bandwidth";
                HediffDef.priceImpact = false;
                HediffDef.label = "MechBandwidthBoost";
                HediffDef.initialSeverity = 1;
                HediffDef.minSeverity = 0;
                HediffDef.maxSeverity = 2;
                HediffDef.keepOnBodyPartRestoration = true;
                HediffDef.levelIsQuantity = true;
                HediffDef.hediffClass = typeof(Hediff_Level);
                HediffDef.stages = HediffDef.stages ?? new List<HediffStage>();
                HediffStage stage = new HediffStage();
                stage.statOffsets = stage.statOffsets ?? new List<StatModifier>();
                StatModifier statModifier = new StatModifier { stat = StatDefOf.MechBandwidth, value = extraMechBandwidth };
                stage.statOffsets.Add(statModifier);
                stage.minSeverity = 1;
                // 添加HediffStage到HediffDef的stages中
                HediffDef.stages.Add(stage);
                HediffDef.duplicationAllowed = true;
                HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                myWorldComponent.AddHediffDef(defName, extraMechBandwidth);
                DefDatabase<HediffDef>.Add(HediffDef);
            }

        }

        //每秒执行
        public override void CompPostTick(ref float severityAdjustment)//统计层数
        {
            base.CompPostTick(ref severityAdjustment);

            // 根据Hediff的等级增加MechBandwidth的值
            extraMechBandwidth = 10 * ((Hediff_Level)parent).level * ((float)parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level / 20);
            map = parent.pawn.Map;
            defName = parent.pawn.thingIDNumber + "_MechBandwidthBoost";
            if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
            {
                HediffDef = new HediffDef();
                HediffDef.defName = defName;
                HediffDef.isBad = false;
                HediffDef.description = "Add mechanitor'bandwidth";
                HediffDef.priceImpact = false;
                HediffDef.label = "MechBandwidthBoost";
                HediffDef.initialSeverity = 1;
                HediffDef.minSeverity = 0;
                HediffDef.maxSeverity = 2;
                HediffDef.keepOnBodyPartRestoration = true;
                HediffDef.levelIsQuantity = true;
                HediffDef.hediffClass = typeof(Hediff_Level);
                HediffDef.stages = HediffDef.stages ?? new List<HediffStage>();
                HediffStage stage = new HediffStage();             
                stage.statOffsets = stage.statOffsets ?? new List<StatModifier>();
                StatModifier statModifier = new StatModifier { stat = StatDefOf.MechBandwidth, value = extraMechBandwidth };
                stage.statOffsets.Add(statModifier);
                stage.minSeverity = 1;
                // 添加HediffStage到HediffDef的stages中
                HediffDef.stages.Add(stage);
                HediffDef.duplicationAllowed = true;
                HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                myWorldComponent.AddHediffDef(defName,extraMechBandwidth);
                DefDatabase<HediffDef>.Add(HediffDef);
            }
            else 
            {
                HediffDef = DefDatabase<HediffDef>.GetNamedSilentFail(defName);
            }

            Hediff existingHediff = parent.pawn.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named(defName));

            if (existingHediff == null)
            {
                hediff = HediffMaker.MakeHediff(HediffDef, Pawn);
                // 如果角色没有就为他创建一个
                BodyPartRecord bodyPartRecord = parent.pawn.RaceProps.body.GetPartsWithDef(Props.bodyPart).FirstOrFallback();
                parent.pawn.health.AddHediff(HediffDef, bodyPartRecord);
            }
            //调整数值
            else
            {
                // 获取当前HediffStage
                HediffStage currentStage = existingHediff.CurStage;

                if (currentStage != null)
                {
                    // 获取MechBandwidth的StatModifier
                    StatModifier statModifier = currentStage.statOffsets.FirstOrDefault(s => s.stat == StatDefOf.MechBandwidth);

                    if (statModifier != null)
                    {
                        // 增加MechBandwidth的值
                        statModifier.value = extraMechBandwidth;
                    }
                    else
                    {
                        // 如果MechBandwidth的StatModifier不存在，创建一个新的StatModifier
                        statModifier = new StatModifier { stat = StatDefOf.MechBandwidth, value = extraMechBandwidth };
                        currentStage.statOffsets.Add(statModifier);
                    }
                    
                }

            }
            myWorldComponent.AddHediffDef(defName, extraMechBandwidth);
        }

        

        
        public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
        {
            base.Notify_PawnDied(dinfo,culprit = null);

            // 创建一个新的Thing
            Thing thing = ThingMaker.MakeThing(Props.thingDef);
            thing.stackCount = ((Hediff_Level)parent).level;  // 设置数量
            
            // 在角色的位置生成这个Thing
            GenPlace.TryPlaceThing(thing, parent.pawn.Position, map, ThingPlaceMode.Near);
            myWorldComponent.RemoveHediffDef(defName);
        }

    }

}
