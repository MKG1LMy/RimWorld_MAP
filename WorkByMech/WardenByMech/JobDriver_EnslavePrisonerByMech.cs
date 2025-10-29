using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class JobDriver_EnslavePrisonerByMech : JobDriver
	{

		private int EnslaveDuration = 300;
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
                this.FailOnDespawnedOrNull(TargetIndex.A);
                this.FailOnMentalState(TargetIndex.A);
                this.FailOnNotAwake(TargetIndex.A);
                this.FailOn(() => !Prisoner.IsPrisonerOfColony || !Prisoner.guest.PrisonerIsSecure);
                PrisonerInteractionModeDef interaction = (Prisoner.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.Enslave) ? PrisonerInteractionModeDefOf.Enslave : PrisonerInteractionModeDefOf.ReduceWill);
                yield return Toils_Interpersonal.GotoPrisoner(pawn, Prisoner, interaction);
                yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
                yield return Toils_Interpersonal.SetLastInteractTime(TargetIndex.A);
                yield return TryEnslaveByMech(TargetIndex.A);
            }
        }

        private Toil TryEnslaveByMech(TargetIndex prisonerInd)
		{
			Toil toil = ToilMaker.MakeToil("TryEnslave");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//机器人
				Pawn overseer = toil.actor.GetOverseer();//机器人的监管者
				IntVec3 pos_t = overseer.Position;//监管者位置
				Pawn pawn = (Pawn)actor.jobs.curJob.GetTarget(prisonerInd).Thing;//任务目标
				if (pawn.Spawned && pawn.Awake())
				{
					//overseer.Position = actor.Position;//将监管者传送过来
					//overseer.interactions.TryInteractWith(pawn, InteractionDefOf.EnslaveAttempt);
					TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
					tryInteractInstance.MechInteract(overseer, pawn, InteractionDefOf.EnslaveAttempt);
					//overseer.Position = pos_t;//将监管者传送回去
					PawnUtility.ForceWait(pawn, EnslaveDuration, actor);
				}
			};
			toil.socialMode = RandomSocialMode.Off;
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 350;
			toil.activeSkill = () => SkillDefOf.Social;
			return toil;
		}
	}
}

