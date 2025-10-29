using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;


namespace MAP.InfiniteMechWork
{
    public class HediffComp_InfiniteMechWork : HediffComp
    {
        private HediffCompProperties_InfiniteMechWork Props => (HediffCompProperties_InfiniteMechWork)props;
        public Pawn Pawn => parent.pawn;

        float extraMechWork = 0.10f;
        string defName;
        private HediffDef HediffDef;
        Hediff hediff;
        WorldComponent_MAP_MechWork myWorldComponent = Current.Game.World.GetComponent<WorldComponent_MAP_MechWork>();

        //新建Hediff名字
        public override void CompPostMake()
        {
            base.CompPostMake();
            //新建Hediff名字
            defName = parent.pawn.thingIDNumber + "_MechWorkBoost";
            if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
            {
                HediffDef = new HediffDef();
                HediffDef.defName = defName;
                HediffDef.isBad = false;
                HediffDef.description = "Add mechanoid's workspeed";
                HediffDef.priceImpact = false;
                HediffDef.label = "MechWorkBoost";
                HediffDef.initialSeverity = 1;
                HediffDef.minSeverity = 0;
                HediffDef.maxSeverity = 2;
                HediffDef.keepOnBodyPartRestoration = true;
                HediffDef.levelIsQuantity = true;
                HediffDef.hediffClass = typeof(Hediff_Level);
                HediffDef.stages = HediffDef.stages ?? new List<HediffStage>();
                HediffStage stage = new HediffStage();
                stage.statOffsets = stage.statOffsets ?? new List<StatModifier>();
                stage.minSeverity = 1;
                // 添加HediffStage到HediffDef的stages中
                HediffDef.stages.Add(stage);
                HediffDef.duplicationAllowed = true;
                HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                myWorldComponent.AddHediffDefName(defName);
                DefDatabase<HediffDef>.Add(HediffDef);
            }

        }


        public override void CompPostTick(ref float severityAdjustment)//统计层数
        {
            base.CompPostTick(ref severityAdjustment);

            
            // 获取殖民地中的所有Pawn
           

            // 根据Hediff的等级增加MechBandwidth的值
            extraMechWork = 0.10f * ((Hediff_Level)parent).level * ((float)parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level/20);

            //如果在机械师所在地图存在，不在远行队等情况则
            List<Pawn> allPawns = new List<Pawn>();
            if (parent.pawn.Map != null)
            { allPawns = (List<Pawn>)parent.pawn.Map.mapPawns.AllPawnsSpawned; }

            defName = parent.pawn.thingIDNumber + "_MechWorkBoost";
            if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
            {
                HediffDef = new HediffDef();
                HediffDef.defName = defName;
                HediffDef.isBad = false;
                HediffDef.description = "Add mechanoid's workspeed";
                HediffDef.priceImpact = false;
                HediffDef.label = "MechWorkBoost";
                HediffDef.initialSeverity = 1;
                HediffDef.minSeverity = 0;
                HediffDef.maxSeverity = 2;
                HediffDef.keepOnBodyPartRestoration = true;
                HediffDef.levelIsQuantity = true;
                HediffDef.hediffClass = typeof(Hediff_Level);
                HediffDef.stages = HediffDef.stages ?? new List<HediffStage>();
                HediffStage stage = new HediffStage();
                stage.statOffsets = stage.statOffsets ?? new List<StatModifier>();
                stage.minSeverity = 1;
                // 添加HediffStage到HediffDef的stages中
                HediffDef.stages.Add(stage);
                HediffDef.duplicationAllowed = true;
                HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                myWorldComponent.AddHediffDefName(defName);
                DefDatabase<HediffDef>.Add(HediffDef);
            }
            else 
            {
                HediffDef = DefDatabase<HediffDef>.GetNamedSilentFail(defName);
            }

            //遍历所有对象，如果是我的监管机械族则添加
            foreach (Pawn mech in allPawns)
            {
                if (mech.IsColonyMechPlayerControlled && mech.GetOverseer()==parent.pawn)
                {
                    Hediff existingHediff = mech.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named(defName));

                    if (existingHediff == null)
                    {
                        hediff = HediffMaker.MakeHediff(HediffDef, mech);
                        // 如果角色没有就为他创建一个
                        BodyPartRecord bodyPartRecord = mech.RaceProps.body.GetPartsWithDef(Props.bodyPart).FirstOrFallback();
                       mech.health.AddHediff(HediffDef, bodyPartRecord);
                       
                    }
                    //调整数值
                    else
                    {
                        // 获取当前HediffStage
                        HediffStage currentStage = existingHediff.CurStage;

                        if (currentStage != null)
                        {
                            // 获取MechBandwidth的StatModifier
                            StatModifier statModifier2 = currentStage.statOffsets.FirstOrDefault(s => s.stat == StatDefOf.WorkSpeedGlobal);

                            if (statModifier2 != null)
                            {
                                // 增加MechBandwidth的值
                                statModifier2.value = extraMechWork;
                            }
                            else
                            {
                                // 如果MechBandwidth的StatModifier不存在，创建一个新的StatModifier
                                statModifier2 = new StatModifier { stat = StatDefOf.WorkSpeedGlobal, value = extraMechWork };
                                currentStage.statOffsets.Add(statModifier2);
                            }
                        }
                    }

                }
            
            }


        }

        

        
        public override void Notify_PawnKilled()
        {
            base.Notify_PawnKilled();

            // 创建一个新的Thing
            Thing thing = ThingMaker.MakeThing(Props.thingDef);
            thing.stackCount = ((Hediff_Level)parent).level;  // 设置数量

            //如果在机械师所在地图存在，不在远行队等情况则
            List<Pawn> allPawns = new List<Pawn>();
            if (parent.pawn.Map != null)
            { allPawns = (List<Pawn>)parent.pawn.Map.mapPawns.AllPawnsSpawned; }
            List<Pawn> morePawns = PawnsFinder.AllMapsCaravansAndTravelingTransportPods_Alive;
            morePawns.AddRange(allPawns);

            // 在角色的位置生成这个Thing
            GenPlace.TryPlaceThing(thing, parent.pawn.Position, parent.pawn.Map, ThingPlaceMode.Near);
            myWorldComponent.RemoveHediffDefName(defName);
            foreach (Pawn mech in morePawns)
            {
                if (mech.IsColonyMechPlayerControlled && mech.GetOverseer() == parent.pawn)
                {
                    Hediff existingHediff = mech.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named(defName));
                    if (existingHediff != null)
                    {
                        mech.health.RemoveHediff(existingHediff);
                    }

                    
                }
            }
        }

    }

}
