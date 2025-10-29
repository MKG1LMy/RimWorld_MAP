using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;
using Verse.AI;
using UnityEngine;

namespace MAP.MAP_Mechanoid.EnergyMilitor.ReplaceEnergyJob
{
    public class JobDriver_ReplaceEnergyByEnergyMilitor : JobDriver
    {
        private const TargetIndex TargetMechInd = TargetIndex.A;
        private const int ChargeDurationTicks = 300; // 5 seconds

        public Pawn TargetMech => (Pawn)job.targetA.Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            if (!pawn.Reserve(TargetMech, job, 1, -1, null, errorOnFailed))
            {
                return false;
            }
            return true;
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() => TargetMech.needs.energy == null);
            this.FailOn(() => pawn.TryGetComp<Comp.CompReplacePower>()?.backupEnergyCount <= 0);
            yield return Toils_Goto.Goto(TargetIndex.A, PathEndMode.Touch).FailOnForbidden(TargetIndex.A);

            Toil transferEnergyToil = new Toil();
            transferEnergyToil.initAction = delegate
            {
                TargetMech.pather.StopDead();
                pawn.pather.StopDead();
            };
            transferEnergyToil.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(TargetMech);
                TargetMech.rotationTracker.FaceTarget(pawn);
            };
            transferEnergyToil.defaultCompleteMode = ToilCompleteMode.Delay;
            transferEnergyToil.defaultDuration = ChargeDurationTicks;
            transferEnergyToil.AddFinishAction(delegate
            {
                var comp = pawn.TryGetComp<Comp.CompReplacePower>();
                if (comp != null)
                {
                    var mechWeightClass = TargetMech.RaceProps.mechWeightClass;
                    int energyConsumption = mechWeightClass == MechWeightClass.Heavy || mechWeightClass == MechWeightClass.UltraHeavy ? 2 : 1;

                    if (comp.backupEnergyCount >= energyConsumption)
                    {
                        comp.backupEnergyCount -= energyConsumption;
                        TargetMech.needs.energy.CurLevel = TargetMech.needs.energy.MaxLevel;
                        MoteMaker.ThrowText(TargetMech.DrawPos, TargetMech.Map, "Fully Recharged!", Color.green);
                    }
                }
            });

            // Add a progress bar to the toil
            transferEnergyToil.WithProgressBar(TargetMechInd, () => 1f - (float)transferEnergyToil.actor.jobs.curDriver.ticksLeftThisToil / ChargeDurationTicks, false, -0.5f);

            yield return transferEnergyToil;
        }
    }
}


