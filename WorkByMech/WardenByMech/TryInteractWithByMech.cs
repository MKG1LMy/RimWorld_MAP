using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;



namespace WardenByMech
{
	public class TryInteractWithByMech : Pawn
	{

		private Pawn pawn;

		private bool wantsRandomInteract;

		private int lastInteractionTime = -9999;

		private string lastInteraction;

		private InteractionDef lastInteractionDef;

		private int lastOccultInteraction = -9999;

		private int lastRambling = -9999;

		private const int RandomInteractMTBTicks_Quiet = 22000;

		private const int RandomInteractMTBTicks_Normal = 6600;

		private const int RandomInteractMTBTicks_SuperActive = 550;

		public const int RandomInteractIntervalMin = 320;

		private const int RandomInteractCheckInterval = 60;

		private const float SlaveSocialFightFactor = 0.5f;

		private const int ChildSocialFightAgeRange = 6;

		private const int InteractIntervalAbsoluteMin = 120;

		public const int DirectTalkInteractInterval = 320;

		public const float IdeoExposurePointsInteraction = 0.5f;

		private const float MetalhorrorDetectionChance = 0.001f;

		private const float MetalhorrorDetectionNoticed = 0.3f;

		private const float DisturbingInhumanRamblingDaysMTB = 1f;

		private const float OccultInteractionWait = 60000f;

		private List<Pawn> tmpPawns;

		private List<int> tmpTicks;

		private static readonly List<Pawn> workingList = new List<Pawn>();

		public InteractionDef LastInteractionDef => lastInteractionDef;

		public TryInteractWithByMech(Pawn pawn)
		{
			this.pawn = pawn;
		}



		public bool  MechInteract(Pawn pawn, Pawn recipient, InteractionDef intDef)
		{
			if (DebugSettings.alwaysSocialFight)
			{
				intDef = InteractionDefOf.Insult;
			}
			if (pawn == recipient)
			{
				Log.Warning(string.Concat(pawn, " tried to interact with self, interaction=", intDef.defName));
				return false;
			}
			if (!intDef.ignoreTimeSinceLastInteraction && recipient.interactions.InteractedTooRecentlyToInteract())
			{
				Log.Error($"{pawn} tried to do interaction {intDef} to {recipient} only {Find.TickManager.TicksGame - lastInteractionTime} ticks since last interaction {lastInteraction.ToStringSafe()} (min is {120}).");
				return false;
			}
			List<RulePackDef> list = new List<RulePackDef>();
			if (intDef.initiatorThought != null)
			{
				Pawn_InteractionsTracker.AddInteractionThought(pawn, recipient, intDef.initiatorThought);
			}
			if (intDef.recipientThought != null && recipient.needs.mood != null)
			{
				Pawn_InteractionsTracker.AddInteractionThought(recipient, pawn, intDef.recipientThought);
			}
			if (intDef.initiatorXpGainSkill != null)
			{
				pawn.skills.Learn(intDef.initiatorXpGainSkill, intDef.initiatorXpGainAmount);
			}
			if (intDef.recipientXpGainSkill != null && recipient.RaceProps.Humanlike)
			{
				recipient.skills.Learn(intDef.recipientXpGainSkill, intDef.recipientXpGainAmount);
			}
			recipient.ideo?.IncreaseIdeoExposureIfBaby(pawn.Ideo, 0.5f);
			bool flag = false;
			if (recipient.RaceProps.Humanlike && recipient.Spawned)
			{
				flag = recipient.interactions.CheckSocialFightStart(intDef, pawn);
			}
			string letterText;
			string letterLabel;
			LetterDef letterDef;
			LookTargets lookTargets;
			if (!flag)
			{
				intDef.Worker.Interacted(pawn, recipient, list, out letterText, out letterLabel, out letterDef, out lookTargets);
			}
			else
			{
				letterText = null;
				letterLabel = null;
				letterDef = null;
				lookTargets = null;
			}
			MoteMaker.MakeInteractionBubble(pawn, recipient, intDef.interactionMote, intDef.GetSymbol(pawn.Faction, pawn.Ideo), intDef.GetSymbolColor(pawn.Faction));
			lastInteractionTime = Find.TickManager.TicksGame;
			lastInteraction = intDef.defName;
			lastInteractionDef = intDef;
			//if (recipient.interactions != null)
			//{
				//recipient.interactions.lastInteractionTime = Find.TickManager.TicksGame;
				//recipient.interactions.lastInteraction = intDef.defName;
				//recipient.interactions.lastInteractionDef = intDef;
			//}
			if (flag)
			{
				list.Add(RulePackDefOf.Sentence_SocialFightStarted);
			}
			PlayLogEntry_Interaction playLogEntry_Interaction = new PlayLogEntry_Interaction(intDef, pawn, recipient, list);
			Find.PlayLog.Add(playLogEntry_Interaction);
			if (letterDef != null)
			{
				string text = playLogEntry_Interaction.ToGameStringFromPOV(pawn);
				if (!letterText.NullOrEmpty())
				{
					text = text + "\n\n" + letterText;
				}
				Find.LetterStack.ReceiveLetter(letterLabel, text, letterDef, lookTargets ?? ((LookTargets)pawn));
			}
			if (ModsConfig.AnomalyActive)
			{
				if (intDef == InteractionDefOf.OccultTeaching)
				{
					Find.ResearchManager.ApplyKnowledge(KnowledgeCategoryDefOf.Basic, 1f);
					lastOccultInteraction = GenTicks.TicksAbs;
				}
				MetalhorrorDetectionCheck(recipient);
			}
			return true;
		}

		private void MetalhorrorDetectionCheck(Pawn recipient)
		{
			bool num = MetalhorrorUtility.IsInfected(pawn);
			Hediff_MetalhorrorImplant firstHediff = recipient.health.hediffSet.GetFirstHediff<Hediff_MetalhorrorImplant>();
			if (!num && firstHediff != null && !firstHediff.Visible && (Rand.Chance(0.001f) || firstHediff.debugDiscoverNextInteraction))
			{
				TaggedString taggedString = "MetalhorrorReasonInteraction".Translate(pawn.Named("PAWN"), recipient.Named("INFECTED"));
				TaggedString taggedString2 = "MetalhorrorNoticedDetailsAppended".Translate(pawn.Named("PAWN"), recipient.Named("INFECTED"));
				TaggedString taggedString3 = "InteractionDetectedDesc".Translate(pawn.Named("PAWN"), recipient.Named("INFECTED"));
				taggedString3 += $"\n\n{taggedString2}";
				MetalhorrorUtility.Detect(recipient, taggedString, taggedString3, 0.3f);
			}
		}

	}
}
