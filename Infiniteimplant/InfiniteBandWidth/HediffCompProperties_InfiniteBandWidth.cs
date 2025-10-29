using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.InfiniteBandWidth
{
    class HediffCompProperties_InfiniteBandWidth : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfiniteBandWidth()
        {
            compClass = typeof(HediffComp_InfiniteBandWidth);
        }
    }
}
