using System.Collections.Generic;
using RimWorld;
using Verse;
using MAP.InfiniteBandWidth;

namespace MAP.InfiniteHemogen
{
    class HediffCompProperties_InfiniteHemogen : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfiniteHemogen()
        {
            compClass = typeof(HediffComp_InfiniteHemogen);
        }
    }
}
