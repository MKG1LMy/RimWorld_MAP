using Verse;
using RimWorld;
using Unity;
using UnityEngine;
using System.Collections.Generic;
using Verse.AI;


namespace MAP.MoreWorkSkill
{

    public class HediffComp_MoreWorkSkill : HediffComp
    {
        private HediffCompProperties_MoreWorkSkill Props => (HediffCompProperties_MoreWorkSkill)props;
        public Pawn Pawn => parent.pawn;
        private int tickToComp = 6;

        // 静态字典存储每个ThingDef的原始技能等级
        private static Dictionary<string, int> originalSkillLevels = new Dictionary<string, int>();

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);

            // 初始化字典，如果为空
            if (originalSkillLevels.Count == 0)
            {
                InitializeOriginalSkillLevels();
            }
            if (tickToComp > 0) { tickToComp -= 1; }
            else
            {
                tickToComp = 6;
                // 如果在机械师所在地图存在，不在远行队等情况
                if (parent.pawn.Map != null)
                {
                    List<Pawn> allPawns = new List<Pawn>();
                    allPawns = (List<Pawn>)parent.pawn.Map.mapPawns.AllPawnsSpawned;

                    

                    foreach (Pawn mech in allPawns)
                    {
                        if (mech.GetOverseer() == parent.pawn && mech.IsColonyMechPlayerControlled)
                        {
                            // 获取机械族的defName
                            string defName = mech.def.defName;

                            if (originalSkillLevels.TryGetValue(defName, out int baseSkillLevel))
                            {
                                // 更新机械族的当前技能等级
                                mech.RaceProps.mechFixedSkillLevel = baseSkillLevel + ((Hediff_Level)parent).level;
                            }
                        }
                    }
                }
            }
        }

        // 初始化字典方法
        private void InitializeOriginalSkillLevels()
        {
            var allThingDefs = DefDatabase<ThingDef>.AllDefsListForReading;

            foreach (var def in allThingDefs)
            {
                if (def.race != null && def.race.IsMechanoid)
                {
                    originalSkillLevels[def.defName] = def.race.mechFixedSkillLevel;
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

            //如果在机械师所在地图存在，不在远行队等情况则
            List<Pawn> allPawns = new List<Pawn>();
            if (parent.pawn.Map != null)
            { allPawns = (List<Pawn>)parent.pawn.Map.mapPawns.AllPawnsSpawned; }
            List<Pawn> morePawns = PawnsFinder.AllMapsCaravansAndTravelingTransportPods_Alive;
            morePawns.AddRange(allPawns);

            //遍历所有对象，如果是我的监管机械族则添加
            foreach (Pawn mech in morePawns)
            {
                if (mech.GetOverseer() == parent.pawn && mech.IsColonyMechPlayerControlled)
                {
                    // 获取机械族的defName
                    string defName = mech.def.defName;

                    if (originalSkillLevels.TryGetValue(defName, out int baseSkillLevel))
                    {
                        // 更新机械族的当前技能等级
                        mech.RaceProps.mechFixedSkillLevel = baseSkillLevel;
                    }
                }
            }
        }
    }


}
