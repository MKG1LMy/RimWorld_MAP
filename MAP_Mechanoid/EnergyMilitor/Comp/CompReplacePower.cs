using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;


namespace MAP.MAP_Mechanoid.EnergyMilitor.Comp
{

    class CompReplacePower : ThingComp
    {
        public int backupEnergyCount = 2;
        private int cooldownTicks = 500; // Cooldown period after energy reset
        private int cooldownRemaining = 0; // Ticks remaining for cooldown

        public override void CompTickRare()
        {
            base.CompTickRare();

            if (parent is Pawn pawn)
            {
                if (pawn.Dead || parent.Destroyed)
                {
                    return;
                }

                Need_MechEnergy energyNeed = pawn.needs.energy;
                if (energyNeed != null)
                {
                    // Reduce cooldown if it's active
                    if (cooldownRemaining > 0)
                    {
                        cooldownRemaining -= 250; // CompTickRare is called every 250 ticks
                        return;
                    }

                    // Check if the pawn is currently charging
                    bool isCharging = pawn.CurJob != null && pawn.CurJob.def == JobDefOf.MechCharge;

                    if (energyNeed.CurLevel >= 99.0f && backupEnergyCount < 2)
                    {
                        energyNeed.CurLevel = 1.1f;
                        if (backupEnergyCount < 2)
                        {
                            backupEnergyCount++;
                        }
                        // Set cooldown to prevent immediate recharge
                        cooldownRemaining = cooldownTicks;
                    }
                    else if (energyNeed.CurLevel <= 1.0f)
                    {
                        if (backupEnergyCount > 0 && !isCharging)
                        {
                            backupEnergyCount--;
                            energyNeed.CurLevel = 98.9f; // Reset energy to 100%
                            // Set cooldown to prevent immediate discharge
                            cooldownRemaining = cooldownTicks;
                        }
                    }
                }
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref backupEnergyCount, "backupEnergyCount", 0);
            Scribe_Values.Look(ref cooldownRemaining, "cooldownRemaining", 0);
        }

        public override string CompInspectStringExtra()
        {
            return "电池充能: " + backupEnergyCount;
        }

        public override void Notify_Killed(Map prevMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(prevMap, dinfo);
            TriggerSelfDestruct(prevMap);
        }
       
        private void TriggerSelfDestruct(Map map)
        {
            if (parent is Pawn pawn)
            {
                int fixedDamageAmount = 15 * (1+backupEnergyCount); // 固定伤害值
                float radius = 1.9f * (1+backupEnergyCount); // 固定爆炸半径

                // 创建爆炸效果
                GenExplosion.DoExplosion(
                    pawn.Position,
                    map,
                    radius,
                    DamageDefOf.Bomb,
                    pawn,
                    fixedDamageAmount,
                    -1f,
                    Energy_SoundDefOf.MortarIncendiary_Explode,
                    null,
                    null,
                    null,
                    null,
                    1.0f,
                    1,
                    GasType.BlindSmoke,
                    false,
                    null,
                    0f,
                    1,
                    0.5f,
                    false,
                    null,
                    new List<Thing> { pawn }
                );
            }
        }
    }
}
    


