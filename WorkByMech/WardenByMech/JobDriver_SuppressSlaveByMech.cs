using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class JobDriver_SuppressSlaveByMech : JobDriver
	{
		private int SuppressDuration = 300;

		protected Pawn Slave => (Pawn)job.targetA.Thing;
		protected Pawn Overseer => GetOverseer();

		private Pawn GetOverseer()
		{
			return MechanitorUtility.GetOverseer(pawn);
		}

		public override bool TryMakePreToilReservations(bool errorOnFailed)
		{
			return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
		}

        protected override IEnumerable<Toil> MakeNewToils()
        {
            
            {
                if (ModLister.CheckIdeology("Suppress slave"))
                {
                    this.FailOnDespawnedOrNull(TargetIndex.A);
                    this.FailOnMentalState(TargetIndex.A);
                    this.FailOnNotAwake(TargetIndex.A);
                    this.FailOnForbidden(TargetIndex.A);
                    this.FailOn(() => !Slave.IsSlaveOfColony);
                    yield return Toils_Interpersonal.GotoSlave(pawn, Slave);
                    yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
                    yield return SetLastSuppressionTime(TargetIndex.A);
                    yield return TrySuppress(TargetIndex.A);
                }
            }
        }

        private Toil TrySuppress(TargetIndex slaveInd)
		{
			Toil toil = ToilMaker.MakeToil("TrySuppress");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//机器人
				Pawn overseer = toil.actor.GetOverseer();//监管者
				IntVec3 pos_t = overseer.Position;//监管者位置
				//overseer.Position = actor.Position;//将监管者传送过来
				//Overseer.interactions.TryInteractWith(Slave, InteractionDefOf.Suppress);
				//overseer.Position = pos_t;//将监管者传送回去
				TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
				tryInteractInstance.MechInteract(overseer, Slave, InteractionDefOf.Suppress);
				PawnUtility.ForceWait(Slave, SuppressDuration, pawn);
			};
			toil.socialMode = RandomSocialMode.Off;
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = SuppressDuration;
			return toil;
		}

		private Toil SetLastSuppressionTime(TargetIndex targetInd)
		{
			Toil toil = ToilMaker.MakeToil("SetLastSuppressionTime");
			toil.initAction = delegate
			{
				((Pawn)toil.actor.jobs.curJob.GetTarget(targetInd).Thing).mindState.lastSlaveSuppressedTick = Find.TickManager.TicksGame;
			};
			toil.defaultCompleteMode = ToilCompleteMode.Instant;
			return toil;
		}
	}
}
