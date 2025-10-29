using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.MAP_Mechanoid.EnergyMilitor.Comp
{
	public class CompProperties_SelfDestruct : CompProperties_AbilityEffect
	{
		public float radius;

		public DamageDef damageType;

		public int damageAmount = -1;

		public float damagePenetration = -1f;

		public SoundDef soundCreated = null;

		public ThingDef thingCreated = null;

		public float thingCreatedChance = 0f;

		public float chanceToStartFire = 0f;

		public bool damageUser = true;

		public bool killUser = false;

		public bool destroyUser = false;

		public CompProperties_SelfDestruct()
		{
			compClass = typeof(CompSelfDestruct);
		}
	}

}
