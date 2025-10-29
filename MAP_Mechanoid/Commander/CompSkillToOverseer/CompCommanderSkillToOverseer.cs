using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace MAP.Commander
{
    class CompCommanderSkillToOverseer : ThingComp
    {
        private int tickCount = 3;
        public CompProperties_CommanderSkillToOverseer Props => (CompProperties_CommanderSkillToOverseer)props;
        public override void CompTickRare()
        {
            base.CompTickRare();
            if (tickCount < 4)
            { tickCount += 1; }
            if (tickCount == 4)
            {
                tickCount = 0;
                if (parent is Pawn pawn && pawn.def.defName == "MAP_Mech_Commander")
                {
                    if (pawn.GetOverseer() != null)
                    {
                        pawn.skills = pawn.GetOverseer().skills;                       
                        pawn.royalty = pawn.GetOverseer().royalty;
                        //Log.Message($"Modified {pawn.LabelShort} skills to be its overseer.");
                    }
                }
            }
        }
    }
}
