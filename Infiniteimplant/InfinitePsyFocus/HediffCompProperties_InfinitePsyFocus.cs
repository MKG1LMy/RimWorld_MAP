using System.Collections.Generic;
using RimWorld;
using Verse;
using MAP.InfiniteBandWidth;

namespace MAP.InfinitePsyFocus
{
    class HediffCompProperties_InfinitePsyFocus : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_InfinitePsyFocus()
        {
            compClass = typeof(HediffComp_InfinitePsyFocus);
        }
    }
}
