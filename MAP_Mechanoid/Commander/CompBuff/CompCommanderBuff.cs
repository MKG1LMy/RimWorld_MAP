using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace MAP.Commander.CompBuff
{
    class CompCommanderBuff : ThingComp
    {
		private static readonly CachedTexture ToggleTurretIcon = new CachedTexture("UI/commander_battlecommand");

		private bool battlecommand = true;

		public Thing Thing => parent;

		public CompProperties_CommanderBuff Props => (CompProperties_CommanderBuff)props;


        public override void CompTick()
        {
            base.CompTick();
            // 获取自身的位置
            IntVec3 position = parent.Position;

            // 获取地图
            Map map = parent.Map;

            // 获取所有的生物
            List<Pawn> allPawns = new List<Pawn>();
            if (map != null)
            { allPawns = (List<Pawn>)map.mapPawns.AllPawnsSpawned; }

            // 遍历所有生物
            foreach (Pawn pawn in allPawns)
            {
                // 如果是友方Mechanoid
                if (pawn.Faction == parent.Faction && pawn.RaceProps.IsMechanoid)
                {
                    // 检查角色是否在49.9f以内
                    bool inRange = pawn.Position.DistanceTo(position) <= 49.9f;

                    // 如果battlecommand为true
                    if (battlecommand)
                    {
                        // 如果在范围内，赋予hediffDef1
                        if (inRange && pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1) == null)
                        {
                            BodyPartRecord bodyPartRecord = pawn.RaceProps.body.GetPartsWithDef(Props.bodyPart).FirstOrFallback();
                            Hediff hediff = HediffMaker.MakeHediff(Props.hediffDef1, pawn);
                            pawn.health.AddHediff(hediff, bodyPartRecord);
                        }
                        // 如果不在范围内，移除hediffDef1
                        else if (!inRange && pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1) != null)
                        {
                            Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1);
                            pawn.health.RemoveHediff(hediff);
                        }

                        // 如果有hediffDef2，移除它
                        if (pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2) != null)
                        {
                            Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2);
                            pawn.health.RemoveHediff(hediff);
                        }
                    }
                    // 如果battlecommand为false
                    else
                    {
                        // 如果在范围内，赋予hediffDef2
                        if (inRange && pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2) == null)
                        {
                            BodyPartRecord bodyPartRecord = pawn.RaceProps.body.GetPartsWithDef(Props.bodyPart).FirstOrFallback();
                            Hediff hediff = HediffMaker.MakeHediff(Props.hediffDef2, pawn);
                            pawn.health.AddHediff(hediff, bodyPartRecord);
                        }
                        // 如果不在范围内，移除hediffDef2
                        else if (!inRange && pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2) != null)
                        {
                            Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2);
                            pawn.health.RemoveHediff(hediff);
                        }

                        // 如果有hediffDef1，移除它
                        if (pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1) != null)
                        {
                            Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1);
                            pawn.health.RemoveHediff(hediff);
                        }
                    }
                }
            }
        }




        public override IEnumerable<Gizmo> CompGetGizmosExtra()
		{
			foreach (Gizmo item in base.CompGetGizmosExtra())
			{
				yield return item;
			}

			Pawn pawn = (Pawn)parent;

			if (pawn.IsColonyMechPlayerControlled != false)
			{
				Command_Toggle command_Toggle = new Command_Toggle();
				command_Toggle.defaultLabel = "Battle Command Mode".Translate();
				command_Toggle.defaultDesc = "Change Mode".Translate();
				command_Toggle.isActive = () => battlecommand;
				command_Toggle.icon = ToggleTurretIcon.Texture;
				command_Toggle.toggleAction = delegate
				{
					battlecommand = !battlecommand;
				};
				yield return command_Toggle;
			}
		}



		

		public override void PostExposeData()
		{
			base.PostExposeData();
			
			Scribe_Values.Look(ref battlecommand, "battlecommand", defaultValue: true);

		}


        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(prevMap, dinfo);

            // 获取自身的位置
            IntVec3 position = parent.Position;

            // 获取地图
            Map map = parent.Map;

            // 获取所有的生物
            List<Pawn> allPawns = new List<Pawn>();
            if (map != null)
            { allPawns = (List<Pawn>)map.mapPawns.AllPawnsSpawned; }

            // 遍历所有生物
            foreach (Pawn pawn in allPawns)
            {
                // 如果是友方Mechanoid且在49.9f范围内
                if (pawn.Faction == Faction.OfPlayer && pawn.RaceProps.IsMechanoid && pawn.Position.DistanceTo(position) <= 49.9f)
                {
                    // 如果有hediffDef1，移除它
                    if (pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1) != null)
                    {
                        Hediff hediff1 = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef1);
                        pawn.health.RemoveHediff(hediff1);
                    }

                    // 如果有hediffDef2，移除它
                    if (pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2) != null)
                    {
                        Hediff hediff2 = pawn.health.hediffSet.GetFirstHediffOfDef(Props.hediffDef2);
                        pawn.health.RemoveHediff(hediff2);
                    }
                }
            }
        }


    }
}
