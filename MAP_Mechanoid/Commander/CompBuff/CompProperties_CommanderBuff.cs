using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MAP.Commander.CompBuff
{
    class CompProperties_CommanderBuff : CompProperties
    {
        public HediffDef hediffDef1;
        public HediffDef hediffDef2;
        public BodyPartDef bodyPart;

        public CompProperties_CommanderBuff()
        {
            compClass = typeof(CompCommanderBuff);
        }
    }
}
