using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using WardenByMech;


namespace WardenByMech {
	public class JobDriver_ChatWithPrisonerByMech : JobDriver
	{
		private int ChatDuration = 300;
		protected Pawn Talkee => (Pawn)job.targetA.Thing;
		protected Pawn Overseer => GetOverseer();

		private Pawn GetOverseer()
		{
			return MechanitorUtility.GetOverseer(pawn);
		}

		public override bool TryMakePreToilReservations(bool errorOnFailed)
		{
			return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
		}

		protected override string ReportStringProcessed(string str)
		{
			if (Talkee.guest.IsInteractionEnabled(PrisonerInteractionModeDefOf.ReduceResistance))
			{
				return "JobReport_ReduceResistance".Translate(Talkee);
			}
			return base.ReportStringProcessed(str);
		}

        protected override IEnumerable<Toil> MakeNewToils()
        {
            
            {
                this.FailOnDespawnedOrNull(TargetIndex.A);
                this.FailOnMentalState(TargetIndex.A);
                this.FailOnNotAwake(TargetIndex.A);
                this.FailOn(() => !Talkee.IsPrisonerOfColony || !Talkee.guest.PrisonerIsSecure);
                yield return Toils_Interpersonal.GotoPrisoner(pawn, Talkee, Talkee.guest.ExclusiveInteractionMode);
                yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
                yield return Toils_Interpersonal.SetLastInteractTime(TargetIndex.A);
                yield return TryRecruitByMech(TargetIndex.A);
            }
        }

        private Toil TryRecruitByMech(TargetIndex recruiteeInd)
		{
			Toil toil = ToilMaker.MakeToil("TryRecruitByMech");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//机器人
				Pawn overseer = toil.actor.GetOverseer();//机器人监管者
				IntVec3 pos_t = overseer.Position;//监管者位置
				Pawn pawn = (Pawn)actor.jobs.curJob.GetTarget(recruiteeInd).Thing;//任务目标
				if (pawn.Spawned && pawn.Awake())
				{
					//overseer.Position =actor.Position;//将监管者传送到机器人位置
					InteractionDef intDef = (pawn.AnimalOrWildMan() ? InteractionDefOf.TameAttempt : InteractionDefOf.RecruitAttempt);
					//overseer.interactions.TryInteractWith(overseer, intDef);//传统方式沟通
					TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
					tryInteractInstance.MechInteract(overseer, pawn, intDef);
					//overseer.Position = pos_t;//将监管者传送回去
					PawnUtility.ForceWait(pawn, ChatDuration, actor);//机器人和目标强制等待
				}
			};
			toil.socialMode = RandomSocialMode.Off;
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 350;
			toil.activeSkill = () => (!((Pawn)toil.actor.jobs.curJob.GetTarget(recruiteeInd).Thing).RaceProps.Animal) ? SkillDefOf.Social : SkillDefOf.Animals;
			return toil;
		}

		


	}

}
