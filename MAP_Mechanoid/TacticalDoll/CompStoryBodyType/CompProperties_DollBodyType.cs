using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.TacticalDoll.CompStoryBodyType
{
    class CompProperties_DollBodyType : CompProperties
    {
        public CompProperties_DollBodyType()
        {
            compClass = typeof(CompDollBodyType);
        }
    }
}
