using System;
using System.Collections.Generic;
using RimWorld;
using Verse.AI;
using Verse;
using UnityEngine;
using WardenByMech;

namespace TrainByMech
{
	public class JobDriver_TrainByMech : JobDriver_InteractAnimal
	{
		protected override bool CanInteractNow => !TrainableUtility.TrainedTooRecently(base.Animal);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            
            {
                Func<bool> noLongerTrainable = () => base.Animal.training.NextTrainableToTrain() == null;
                foreach (Toil item in TBMMakeNewToils())
                {
                    item.FailOn(noLongerTrainable);
                    yield return item;
                }
                yield return TryTrainByMech(TargetIndex.A);
            }
        }

        private static Toil TryTrainByMech(TargetIndex traineeInd)
		{
			Toil toil = ToilMaker.MakeToil("TryTrain");
			toil.initAction = delegate
			{
				Pawn actor = toil.actor;
				Pawn overseer = toil.actor.GetOverseer();//机器人监管者
				Pawn pawn = (Pawn)actor.jobs.curJob.GetTarget(traineeInd).Thing;
				TryInteractWithByMech tryInteractInstance = new TryInteractWithByMech(overseer);
				if (pawn.Spawned && pawn.Awake() && tryInteractInstance.MechInteract(overseer, pawn, InteractionDefOf.TrainAttempt))
				{
					float statValue = overseer.GetStatValue(StatDefOf.TrainAnimalChance);
					statValue *= GenMath.LerpDouble(0f, 1f, 1.5f, 0.5f, pawn.RaceProps.wildness);
					if (overseer.relations.DirectRelationExists(PawnRelationDefOf.Bond, pawn))
					{
						statValue *= 5f;
					}
					statValue = Mathf.Clamp01(statValue);
					TrainableDef trainableDef = pawn.training.NextTrainableToTrain();
					if (trainableDef == null)
					{
						Log.ErrorOnce("Attempted to train untrainable animal", 7842936);
					}
					else
					{
						string text;
						if (Rand.Value < statValue)
						{
							pawn.training.Train(trainableDef, overseer);
							if (pawn.caller != null)
							{
								pawn.caller.DoCall();
							}
							text = "TextMote_TrainSuccess".Translate(trainableDef.LabelCap, statValue.ToStringPercent());
							RelationsUtility.TryDevelopBondRelation(overseer, pawn, 0.007f);
							TaleRecorder.RecordTale(TaleDefOf.TrainedAnimal, overseer, pawn, trainableDef);
						}
						else
						{
							text = "TextMote_TrainFail".Translate(trainableDef.LabelCap, statValue.ToStringPercent());
						}
						MoteMaker.ThrowText((overseer.DrawPos + pawn.DrawPos) / 2f, overseer.Map, text, 5f);
					}
				}
			};
			toil.defaultCompleteMode = ToilCompleteMode.Delay;
			toil.defaultDuration = 100;
			toil.activeSkill = () => SkillDefOf.Animals;
			return toil;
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

	}



}
