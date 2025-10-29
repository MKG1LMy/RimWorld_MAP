using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.InfiniteMechWork
{
    class HediffCompProperties_InfiniteMechWork : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfiniteMechWork()
        {
            compClass = typeof(HediffComp_InfiniteMechWork);
        }
    }
}
