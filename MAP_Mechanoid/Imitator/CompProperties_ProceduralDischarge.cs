using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;

namespace MAP.MAP_Mechanoid.Imitator
{
    public class CompProperties_ProceduralDischarge : CompProperties_AbilityEffect
    {
        public CompProperties_ProceduralDischarge()
        {
            compClass = typeof(CompAbilityEffect_ProceduralDischarge);
        }

    }
}
