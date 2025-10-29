using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.Infiniteimplant.LogicalCalculator
{
    class HediffCompProperties_LogicalCalculator : HediffCompProperties
    {
        public HediffDef hediffDef;
        public ThingDef thingDef;
        public BodyPartDef bodyPart;


        public HediffCompProperties_LogicalCalculator()
        {
            compClass = typeof(HediffComp_LogicalCalculator);
        }
    }
}
