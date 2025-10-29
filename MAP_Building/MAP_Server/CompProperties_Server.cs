using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using Verse;

namespace MAP.MAP_Building.MAP_Server
{
    class CompProperties_Server : CompProperties
    {
        public CompProperties_Server()
        {
            compClass = typeof(CompServer);
        }
    }
}
