using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace WardenByMech {
	public class JobDriver_InterrogatePrisonerByMech : JobDriver
	{
		private const int NumTalks = 3;
		private int InterrogateDuration = 300;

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
                if (ModsConfig.AnomalyActive)
                {
                    this.FailOnDespawnedOrNull(TargetIndex.A);
                    this.FailOnMentalState(TargetIndex.A);
                    this.FailOnNotAwake(TargetIndex.A);
                    this.FailOn(() => !Prisoner.IsPrisonerOfColony || !Prisoner.guest.PrisonerIsSecure);
                    for (int i = 0; i < 3; i++)
                    {
                        yield return Toils_Interpersonal.GotoPrisoner(pawn, Prisoner, PrisonerInteractionModeDefOf.Interrogate);
                        yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
                        yield return InterrogateByMech(Overseer, Prisoner);
                    }
                    yield return Toils_Interpersonal.SetLastInteractTime(TargetIndex.A);
                }
            }
        }

        private Toil InterrogateByMech(Pawn pawn, Pawn talkee)
		{
			Toil toil = ToilMaker.MakeToil("Interrogate");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//机器人
				Pawn overseer = toil.actor.GetOverseer();//机器人监管者
				IntVec3 pos_t = overseer.Position;//监管者位置
				overseer.Position = actor.Position;
				TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
				if (!tryInteractInstance.MechInteract(pawn, talkee, InteractionDefOf.InterrogateIdentity))
				{
					pawn.jobs.curDriver.ReadyForNextToil();
				}
				else
				{
					pawn.records.Increment(RecordDefOf.PrisonersChatted);
				}
				overseer.Position = pos_t;
				PawnUtility.ForceWait(talkee, InterrogateDuration, actor);
			};
			toil.FailOn(() => !talkee.guest.ScheduledForInteraction);
			toil.socialMode = RandomSocialMode.Off;
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 350;
			toil.activeSkill = () => SkillDefOf.Social;
			return toil;
		}
	}
}

