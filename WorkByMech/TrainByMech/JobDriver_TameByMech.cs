using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;
using WardenByMech;
using UnityEngine;

namespace TrainByMech
{
	public class JobDriver_TameByMech : JobDriver_InteractAnimal
	{
		private const TargetIndex FoodIndex = TargetIndex.C;

		protected override bool CanInteractNow => !TameUtility.TriedToTameTooRecently(base.Animal);

		protected override IEnumerable<Toil> MakeNewToils()
		{
			Func<bool> noLongerDesignated = () => base.Map.designationManager.DesignationOn(base.Animal, DesignationDefOf.Tame) == null;
			if (job.GetTarget(TargetIndex.C).HasThing)
			{
				yield return Toils_Goto.GotoThing(TargetIndex.C, PathEndMode.ClosestTouch).FailOnDespawnedNullOrForbidden(TargetIndex.C).FailOn(noLongerDesignated);
				yield return Toils_Haul.TakeToInventory(TargetIndex.C, job.count).FailOn(noLongerDesignated);
			}
			foreach (Toil item in TBMMakeNewToils())
			{
				item.FailOn(noLongerDesignated);
				yield return item;
			}
			yield return TryRecruit(TargetIndex.A);
			Toil toil = ToilMaker.MakeToil("MakeNewToils");
			toil.initAction = delegate
			{
				if (base.job.GetTarget(TargetIndex.A).Thing is Pawn pawn && AnimalPenUtility.NeedsToBeManagedByRope(pawn) && pawn.Faction == Faction.OfPlayer && AnimalPenUtility.GetCurrentPenOf(pawn, allowUnenclosedPens: false) == null)
				{
					RopingPriority ropingPriority = RopingPriority.Closest;
					string jobFailReason;
					CompAnimalPenMarker penAnimalShouldBeTakenTo = AnimalPenUtility.GetPenAnimalShouldBeTakenTo(base.pawn, pawn, out jobFailReason, forced: false, canInteractWhileSleeping: true, allowUnenclosedPens: true, ignoreSkillRequirements: true, ropingPriority);
					Job job = null;
					if (penAnimalShouldBeTakenTo != null)
					{
						job = WorkGiver_TakeToPen.MakeJob(base.pawn, pawn, penAnimalShouldBeTakenTo, allowUnenclosedPens: true, ropingPriority, out jobFailReason);
					}
					if (job != null)
					{
						base.pawn.jobs.StartJob(job, JobCondition.Succeeded);
					}
					else
					{
						Messages.Message("MessageTameNoSuitablePens".Translate(pawn.Named("ANIMAL")), pawn, MessageTypeDefOf.NeutralEvent);
					}
				}
			};
			toil.defaultCompleteMode = ToilCompleteMode.Instant;
			yield return toil;
		}

		private IEnumerable<Toil> TBMMakeNewToils()
		{

			Pawn overseer = pawn.GetOverseer();//机器人监管者
			this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
			this.FailOnDowned(TargetIndex.A);
			this.FailOnNotCasualInterruptible(TargetIndex.A);
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
			yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
			yield return TalkToAnimal(TargetIndex.A);
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
			yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
			yield return TalkToAnimal(TargetIndex.A);
			foreach (Toil item in FeedToils())
			{
				yield return item;
			}
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
			yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
			yield return TalkToAnimal(TargetIndex.A);
			foreach (Toil item2 in FeedToils())
			{
				yield return item2;
			}
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).FailOn(() => !CanInteractNow);
			yield return Toils_Interpersonal.SetLastInteractTime(TargetIndex.A);
			yield return Toils_Interpersonal.GotoInteractablePosition(TargetIndex.A);
		}

		private Toil TalkToAnimal(TargetIndex tameeInd)
		{
			Toil toil = ToilMaker.MakeToil("TalkToAnimal");
			toil.initAction = delegate
			{
				Pawn actor = toil.GetActor();
				Pawn overseer = toil.actor.GetOverseer();//机器人监管者
				Pawn recipient = (Pawn)(Thing)actor.CurJob.GetTarget(tameeInd);
				TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
				tryInteractInstance.MechInteract(overseer, recipient, InteractionDefOf.AnimalChat);
			};
			toil.FailOn(() => !CanInteractNow);
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 270;
			toil.activeSkill = () => SkillDefOf.Animals;
			return toil;
		}

		private float feedNutritionLeft;
		private IEnumerable<Toil> FeedToils()
		{
			Toil toil = ToilMaker.MakeToil("FeedToils");
			toil.initAction = delegate
			{
				feedNutritionLeft = RequiredNutritionPerFeed(Animal);
			};
			toil.defaultCompleteMode = ToilCompleteMode.Instant;
			yield return toil;
			Toil gotoAnimal = Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
			yield return gotoAnimal;
			yield return StartFeedAnimal(TargetIndex.A);
			yield return Toils_Ingest.FinalizeIngest(Animal, TargetIndex.B);
			yield return Toils_General.PutCarriedThingInInventory();
			yield return Toils_General.ClearTarget(TargetIndex.B);
			yield return Toils_Jump.JumpIf(gotoAnimal, () => feedNutritionLeft > 0f);
		}

		private Toil StartFeedAnimal(TargetIndex tameeInd)
		{
			Toil toil = ToilMaker.MakeToil("StartFeedAnimal");
			toil.initAction = delegate
			{
				Pawn actor = toil.GetActor();
				Pawn pawn = (Pawn)(Thing)actor.CurJob.GetTarget(tameeInd);
				PawnUtility.ForceWait(pawn, 270, actor);
				Thing thing = FoodUtility.BestFoodInInventory(actor, pawn, FoodPreferability.NeverForNutrition, FoodPreferability.RawTasty);
				if (thing == null)
				{
					actor.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					actor.mindState.lastInventoryRawFoodUseTick = Find.TickManager.TicksGame;
					int num = FoodUtility.StackCountForNutrition(feedNutritionLeft, thing.GetStatValue(StatDefOf.Nutrition));
					int stackCount = thing.stackCount;
					Thing thing2 = actor.inventory.innerContainer.Take(thing, Mathf.Min(num, stackCount));
					actor.carryTracker.TryStartCarry(thing2);
					actor.CurJob.SetTarget(TargetIndex.B, thing2);
					float num2 = (float)thing2.stackCount * thing2.GetStatValue(StatDefOf.Nutrition);
					ticksLeftThisToil = Mathf.CeilToInt(270f * (num2 / RequiredNutritionPerFeed(pawn)));
					if (num <= stackCount)
					{
						feedNutritionLeft = 0f;
					}
					else
					{
						feedNutritionLeft -= num2;
						if (feedNutritionLeft < 0.001f)
						{
							feedNutritionLeft = 0f;
						}
					}
				}
			};
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.activeSkill = () => SkillDefOf.Animals;
			return toil;
		}

		public static Toil TryRecruit(TargetIndex recruiteeInd)
		{
			Toil toil = ToilMaker.MakeToil("TryRecruit");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;//执行者
				Pawn overseer = toil.actor.GetOverseer();//监管者获取
				Pawn pawn = (Pawn)actor.jobs.curJob.GetTarget(recruiteeInd).Thing;//目标生物
				if (pawn.Spawned && pawn.Awake())
				{
					InteractionDef intDef = (pawn.AnimalOrWildMan() ? InteractionDefOf.TameAttempt : InteractionDefOf.RecruitAttempt);
					TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
					tryInteractInstance.MechInteract(overseer, pawn, intDef);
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
