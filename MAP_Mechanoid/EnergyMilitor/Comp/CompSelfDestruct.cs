using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.MAP_Mechanoid.EnergyMilitor.Comp
{
	internal class CompSelfDestruct : CompAbilityEffect
	{
		public new CompProperties_SelfDestruct Props => (CompProperties_SelfDestruct)props;

		public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
		{
			base.Apply(target, dest);
			Detonate();
		}

		public void Detonate()
		{
			var compReplacePower = parent.pawn.TryGetComp<Comp.CompReplacePower>();
			int backupEnergyCount = compReplacePower?.backupEnergyCount ?? 0;

			List<Thing> list = new List<Thing>();
			if (!Props.damageUser)
			{
				list.Add(parent.pawn);
			}
			GenExplosion.DoExplosion(parent.pawn.Position, parent.pawn.Map, Props.radius*(1+ backupEnergyCount), Props.damageType, parent.pawn, Props.damageAmount * (1 + backupEnergyCount), Props.damagePenetration, Props.soundCreated, null, null, null, Props.thingCreated, Props.thingCreatedChance, 1, GasType.BlindSmoke, false, null, 0f, 1, Props.chanceToStartFire, false, null, list);
			if (Props.killUser)
			{
				parent.pawn.Kill(null, null);
			}
			if (Props.destroyUser)
			{
				parent.pawn.Destroy();
			}
		}
	}

}
