using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.InfiniteMechRepair
{
    class HediffCompProperties_InfiniteMechRepair : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfiniteMechRepair()
        {
            compClass = typeof(HediffComp_InfiniteMechRepair);
        }
    }
}
