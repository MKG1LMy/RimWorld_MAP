using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;
using Verse.Sound;


namespace MAP.MAP_Mechanoid.Imitator
{
	public class CompAbilityEffect_EmulateHuman : CompAbilityEffect 
	{
		private static List<Pawn> tmpDuplicateCandidates = new List<Pawn>();

		public new CompProperties_EmulateHuman Props => (CompProperties_EmulateHuman)props;

		public Pawn mechpawn =>parent.pawn;
		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{

			Pawn pawn = target.Pawn;
			Map map = pawn.MapHeld;			
			base.Apply(target, dest);
			if (TryDuplicatePawn_NewTemp(mechpawn,pawn, parent.pawn.Position, map, out var duplicatePawn, null, false))
			{
				parent.pawn.DeSpawn(); 			
			}
		}

		public override bool AICanTargetNow(LocalTargetInfo target)
		{
			return false;
		}

		public override bool CanApplyOn(LocalTargetInfo target, LocalTargetInfo dest)
		{
			return Valid(target);
		}

		public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
		{
			Pawn pawn = target.Pawn;
			if (pawn == null)
			{
				return false;
			}
			if (!pawn.RaceProps.IsFlesh)
			{
				if (throwMessages)
				{
					Messages.Message("MessageSlaughterNoFlesh".Translate(pawn.Named("PAWN")), pawn, MessageTypeDefOf.RejectInput);
				}
				return false;
			}
			return true;
		}

		private static bool TryDuplicatePawn_NewTemp(Pawn MechPawn, Pawn originalPawn, IntVec3 targetCell, Map map, out Pawn duplicatePawn, Faction faction = null, bool allowCreepjoiners = false)
		{
			if (!allowCreepjoiners && originalPawn.IsCreepJoiner)
			{
				duplicatePawn = null;
				return false;
			}
			AddScanningSickness(originalPawn);
			duplicatePawn = Find.PawnDuplicator.Duplicate(originalPawn);
			AddMAP_ImitatorHediff(MechPawn, duplicatePawn);
			if (faction != null)
			{
				duplicatePawn.SetFaction(faction);
			}			
			map.effecterMaintainer.AddEffecterToMaintain(EffecterDefOf.Skip_EntryNoDelay.Spawn(targetCell, map), targetCell, 60);
			SoundDefOf.Psycast_Skip_Entry.PlayOneShot(new TargetInfo(targetCell, map));
			Find.PawnDuplicator.AddDuplicate(originalPawn.duplicate.duplicateOf, originalPawn);
			Find.PawnDuplicator.AddDuplicate(duplicatePawn.duplicate.duplicateOf, duplicatePawn);
			GenSpawn.Spawn(duplicatePawn, targetCell, map);
			return duplicatePawn != null;
		}

		private static void AddScanningSickness(Pawn originalPawn)
		{
			HediffWithComps hediff_ScanningSickness = (HediffWithComps)originalPawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.ScanningSickness);
			if (hediff_ScanningSickness == null)
			{
				hediff_ScanningSickness = (HediffWithComps)HediffMaker.MakeHediff(HediffDefOf.ScanningSickness, originalPawn);
				originalPawn.health.AddHediff(hediff_ScanningSickness);
			}
			else
			{
				originalPawn.health.RemoveHediff(hediff_ScanningSickness);
				hediff_ScanningSickness = (HediffWithComps)HediffMaker.MakeHediff(HediffDefOf.ScanningSickness, originalPawn);
				originalPawn.health.AddHediff(hediff_ScanningSickness);
			}			
		}

		private static void AddMAP_ImitatorHediff(Pawn originalPawn,Pawn duplicatePawn)
		{			
			Hediff_Imitator MAP_ImitatorHediff = (Hediff_Imitator)duplicatePawn.health.hediffSet.GetFirstHediffOfDef(MAP_ModDefof.MAP_ImitatorHediff);
			if (MAP_ImitatorHediff == null)
			{
				MAP_ImitatorHediff = (Hediff_Imitator)HediffMaker.MakeHediff(MAP_ModDefof.MAP_ImitatorHediff, duplicatePawn);
				MAP_ImitatorHediff.originalPawn = originalPawn;
				duplicatePawn.health.AddHediff(MAP_ImitatorHediff);
			}
			else
			{
				duplicatePawn.health.RemoveHediff(MAP_ImitatorHediff);
				MAP_ImitatorHediff = (Hediff_Imitator)HediffMaker.MakeHediff(MAP_ModDefof.MAP_ImitatorHediff, duplicatePawn);
				MAP_ImitatorHediff.originalPawn = originalPawn;
				duplicatePawn.health.AddHediff(MAP_ImitatorHediff);
			}
		}


	}
}
