using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.MoreWorkSkill
{
    class HediffCompProperties_MoreWorkSkill : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_MoreWorkSkill()
        {
            compClass = typeof(HediffComp_MoreWorkSkill);
        }
    }
}
