using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class JobDriver_ConvertPrisonerByMech : JobDriver
	{
		private const int NumTalks = 3;
		private int ConvertDuration = 300;

		protected Pawn Prisoner => (Pawn)job.targetA.Thing;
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
                if (ModLister.CheckIdeology("Ideoligion conversion"))
                {
                    this.FailOnDespawnedOrNull(TargetIndex.A);
                    this.FailOnMentalState(TargetIndex.A);
                    this.FailOnNotAwake(TargetIndex.A);
                    this.FailOn(() => !Prisoner.IsPrisonerOfColony || !Prisoner.guest.PrisonerIsSecure);
                    yield return Toils_Interpersonal.GotoPrisoner(pawn, Prisoner, PrisonerInteractionModeDefOf.Convert);
                    yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A).FailOn(() => !Prisoner.guest.ScheduledForInteraction);
                    yield return Toils_Interpersonal.SetLastInteractTime(TargetIndex.A);
                    yield return TryConvertByMech(TargetIndex.A);
                }
            }
        }

        private Toil TryConvertByMech(TargetIndex prisonerInd)
		{
			Toil toil = ToilMaker.MakeToil("TryConvert");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//工作执行者机器人
				Pawn overseer = toil.actor.GetOverseer();//机器人的监管者
				IntVec3 pos_t = overseer.Position;//机器人监管者现在的位置
				Pawn recipient = (Pawn)actor.jobs.curJob.GetTarget(prisonerInd).Thing;//任务目标
				//overseer.Position = actor.Position;//将监管者传送到机器人位置
				//overseer.interactions.TryInteractWith(recipient, InteractionDefOf.ConvertIdeoAttempt);
				TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
				tryInteractInstance.MechInteract(overseer, recipient, InteractionDefOf.ConvertIdeoAttempt);
				//overseer.Position = pos_t;//将监管者传送回去
				PawnUtility.ForceWait(recipient, ConvertDuration, actor);//机器人和目标强制等待
			};
			toil.socialMode = RandomSocialMode.Off;
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 350;
			toil.activeSkill = () => SkillDefOf.Social;
			return toil;
		}

	}

}
