using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;
using Verse.AI;


namespace MAP.InfiniteMechRepair
{
    public class HediffComp_InfiniteMechRepair : HediffComp
    {
        private HediffCompProperties_InfiniteMechRepair Props => (HediffCompProperties_InfiniteMechRepair)props;
        public Pawn Pawn => parent.pawn;

        private int DefaultTicksPerHeal = 100;
        private int tickscount = 0;
        private int tickToRepair;

        private int ticktocomp = 0;
        string defName;
        private HediffDef HediffDef;
        Hediff hediff;
        WorldComponent_MAP_MechRepair myWorldComponent = Current.Game.World.GetComponent<WorldComponent_MAP_MechRepair>();

        //新建Hediff名字
        public override void CompPostMake()
        {
            base.CompPostMake();
            //新建Hediff名字
            defName = parent.pawn.thingIDNumber + "_MechRepairBoost";
            if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
            {
                HediffDef = new HediffDef();
                HediffDef.defName = defName;
                HediffDef.isBad = false;
                HediffDef.description = "Mechanoid is being repaired.";
                HediffDef.priceImpact = false;
                HediffDef.label = "MechRepairBoost";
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

            if (ticktocomp < 600) { ticktocomp += 1; }
            else
            { 
                ticktocomp = 0;

                // 根据Hediff的等级增加MechBandwidth的值 
                if (parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level != null && parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level != 0)
                { tickToRepair = DefaultTicksPerHeal / parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level / ((Hediff_Level)parent).level; }
                else if (parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level == null || parent.pawn.skills.GetSkill(SkillDefOf.Intellectual).Level == 0)
                { tickToRepair = DefaultTicksPerHeal / ((Hediff_Level)parent).level; }

                //如果在机械师所在地图存在，不在远行队等情况则
                List<Pawn> allPawns = new List<Pawn>();
                if (parent.pawn.Map != null)
                { allPawns = (List<Pawn>)parent.pawn.Map.mapPawns.AllPawnsSpawned; }

                defName = parent.pawn.thingIDNumber + "_MechRepairBoost";
                if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
                {
                    HediffDef = new HediffDef();
                    HediffDef.defName = defName;
                    HediffDef.isBad = false;
                    HediffDef.description = "Mechanoid is being repaired.";
                    HediffDef.priceImpact = false;
                    HediffDef.label = "MechRepairBoost";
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

                //计时器
                if (tickscount < 0)
                { tickscount = 0; }
                else if (tickscount > tickToRepair)
                { tickscount = 0; }
                else { tickscount += 1; }

                //遍历所有对象，如果是我的监管机械族则添加
                foreach (Pawn mech in allPawns)
                {
                    if (mech.IsColonyMechPlayerControlled && mech.GetOverseer() == parent.pawn && HasJobOnThing(parent.pawn, mech))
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
                            if (tickscount == tickToRepair)
                            {
                                mech.needs.energy.CurLevel -= mech.GetStatValue(StatDefOf.MechEnergyLossPerHP);
                                MechRepairUtility.RepairTick(mech);

                                if (parent.pawn.skills != null)
                                {
                                    parent.pawn.skills.Learn(SkillDefOf.Crafting, 0.05f);
                                }
                            }

                        }

                    }

                    else if (mech.IsColonyMechPlayerControlled && mech.GetOverseer() == parent.pawn && !HasJobOnThing(parent.pawn, mech))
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

        private bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!ModLister.CheckBiotech("Repair mech"))
            {
                return false;
            }
            Pawn pawn2 = (Pawn)t;
            CompMechRepairable compMechRepairable = t.TryGetComp<CompMechRepairable>();
            if (compMechRepairable == null)
            {
                return false;
            }
            if (!pawn2.RaceProps.IsMechanoid)
            {
                return false;
            }
            if (pawn2.Equals(pawn))
            {
                return false;
            }
            if (pawn2.InAggroMentalState || pawn2.HostileTo(pawn))
            {
                return false;
            }
            if (t.IsForbidden(pawn))
            {
                return false;
            }
            if (!pawn.CanReserve(t, 1, -1, null, forced))
            {
                return false;
            }
            if (pawn2.IsBurning())
            {
                return false;
            }
            if (pawn2.IsAttacking())
            {
                return false;
            }
            if (pawn2.needs.energy == null)
            {
                return false;
            }
            if (!MechRepairUtility.CanRepair(pawn2))
            {
                return false;
            }
            if (!forced)
            {
                return compMechRepairable.autoRepair;
            }
            return true;
        }
        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref tickscount, "tickscount");
            Scribe_Values.Look(ref ticktocomp, "ticktocomp");
        }
    }

}
