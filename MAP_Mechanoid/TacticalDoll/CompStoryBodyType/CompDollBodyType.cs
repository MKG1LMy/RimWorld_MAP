using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MAP.TacticalDoll.CompStoryBodyType
{
    class CompDollBodyType : ThingComp
    {
        private int tickCount = 3;
        public CompProperties_DollBodyType Props => (CompProperties_DollBodyType)props;

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (parent is Pawn pawn && MAP.TacticalDoll.List_Defname.DefNames.Contains(pawn.def.defName))
            {
                if (pawn.story != null)
                {
                    pawn.story.bodyType = BodyTypeDefOf.Female;                  
                    Log.Message("Pawn story exists. Body type set to Female.");
                }
                else
                {
                    pawn.story = new Pawn_StoryTracker(pawn);
                    pawn.story.bodyType = BodyTypeDefOf.Female;
                    Log.Message("Pawn story was null. Created new story and set body type to Female.");
                }

            }
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (tickCount < 4)
            {
                tickCount += 1;
            }
            if (tickCount == 4)
            {
                tickCount = 0;
                if (parent is Pawn pawn && MAP.TacticalDoll.List_Defname.DefNames.Contains(pawn.def.defName))
                {
                    Pawn overseer = pawn.GetOverseer();
                    if (overseer != null)
                    {
                        // 如果 pawn.skills 为空，则初始化
                        if (pawn.skills == null)
                        {
                            pawn.skills = new Pawn_SkillTracker(pawn);
                        }

                        // 创建新的 SkillRecord 列表来复制 overseer 的技能
                        List<SkillRecord> newSkills = new List<SkillRecord>();
                        foreach (SkillRecord overseerSkill in overseer.skills.skills)
                        {
                            SkillRecord newSkill = new SkillRecord(pawn.GetOverseer(), overseerSkill.def);
                            newSkill.Level = overseerSkill.Level;
                            newSkill.xpSinceLastLevel = overseerSkill.xpSinceLastLevel;
                            newSkill.xpSinceMidnight = overseerSkill.xpSinceMidnight;
                            newSkills.Add(newSkill);
                        }

                        // 清除不需要的技能
                        foreach (SkillRecord skill in newSkills)
                        {
                            if (skill.def.defName != "Shooting" && skill.def.defName != "Melee" && skill.def.defName != "Social")
                            {
                                skill.Level = 0;
                                skill.xpSinceLastLevel = 0;
                                skill.xpSinceMidnight = 0;
                            }
                        }

                        // 将复制的技能列表赋值给 pawn 的技能
                        pawn.skills.skills = newSkills;

                        //Log.Message($"Modified {pawn.LabelShort} skills to be its overseer.");
                    }
                }
            }
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(prevMap, dinfo);

            if (parent is Pawn pawn)
            {
                DropAllEquipment(pawn);
            }
        }

        private void DropAllEquipment(Pawn pawn)
        {
            if (pawn.equipment != null && pawn.equipment.AllEquipmentListForReading.Count > 0)
            {
                List<ThingWithComps> equipmentList = new List<ThingWithComps>(pawn.equipment.AllEquipmentListForReading);
                foreach (ThingWithComps equipment in equipmentList)
                {
                    pawn.equipment.TryDropEquipment(equipment, out ThingWithComps resultingEq, pawn.Position, false);
                }
            }

            if (pawn.apparel != null && pawn.apparel.WornApparelCount > 0)
            {
                List<Apparel> apparelList = new List<Apparel>(pawn.apparel.WornApparel);
                foreach (Apparel apparel in apparelList)
                {
                    pawn.apparel.TryDrop(apparel, out Apparel resultingAp, pawn.Position, false);
                }
            }
        }



    }
}
