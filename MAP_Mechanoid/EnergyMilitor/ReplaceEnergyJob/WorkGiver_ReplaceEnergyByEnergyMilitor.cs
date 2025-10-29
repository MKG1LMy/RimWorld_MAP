using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using MAP.MAP_Mechanoid.EnergyMilitor.Comp;


namespace MAP.MAP_Mechanoid.EnergyMilitor.ReplaceEnergyJob
{
    public class WorkGiver_ReplaceEnergyByEnergyMilitor : WorkGiver_Scanner
    {
        public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Pawn);

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return pawn.Map.mapPawns.SpawnedPawnsInFaction(pawn.Faction);
        }

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            if (pawn.TryGetComp<Comp.CompReplacePower>()?.backupEnergyCount <= 0)
            {
                return true;
            }

            if (!pawn.RaceProps.IsMechanoid || !pawn.IsColonyMech)
            {
                return true;
            }

            return false;
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!ModLister.CheckBiotech("Replace energy for mechanoid"))
            {
                return false;
            }

            if (pawn.TryGetComp<Comp.CompReplacePower>()?.backupEnergyCount <= 0)
            {
                return false;
            }

            Pawn targetMech = t as Pawn;
            if (targetMech == null || !targetMech.RaceProps.IsMechanoid || !targetMech.IsColonyMech || targetMech==pawn)
            {
                return false;
            }

            CompReplacePower compReplacePower = pawn.TryGetComp<CompReplacePower>();
            var mechWeightClass = targetMech.RaceProps.mechWeightClass;
            int energyConsumption = mechWeightClass == MechWeightClass.Heavy || mechWeightClass == MechWeightClass.UltraHeavy ? 2 : 1;
            if (compReplacePower.backupEnergyCount < energyConsumption)
            {
                return false;
            }

            if (targetMech.needs.energy != null)
            {
                if (targetMech.needs.energy.CurLevel  >= JobGiver_GetEnergy.GetMinAutorechargeThreshold(targetMech))
                {
                    return false;
                }
            }

            if (targetMech.needs.energy == null)
            {
                return false;
            }

            if (targetMech.CurJobDef == JobDefOf.MechCharge)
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

            return true;
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Job job = JobMaker.MakeJob(JobDefOf_EnergyMilitor.ReplaceEnergyByEnergyMilitor, t);
            job.count = 1;
            return job;
        }
    }
}

