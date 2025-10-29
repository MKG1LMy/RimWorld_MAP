using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.InfiniteMechPower
{
    class HediffCompProperties_InfiniteMechPower : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfiniteMechPower()
        {
            compClass = typeof(HediffComp_InfiniteMechPower);
        }
    }
}
