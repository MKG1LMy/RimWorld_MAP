using System.Collections.Generic;
using UnityEngine;
using Verse;
using RimWorld;
using RimWorld.Planet;

namespace MAP.InfiniteBandWidth
{
    public class GameComponent_MAP_BandWidth : GameComponent
    {
        public GameComponent_MAP_BandWidth(Game game) { }


        public override void LoadedGame()
        {
            base.LoadedGame();
            // 获取你的GameComponent的实例
            WorldComponent_MAP_BandWidth myWorldComponent = Current.Game.World.GetComponent<WorldComponent_MAP_BandWidth>();

            // 获取defNames列表
            List<string> defNames = myWorldComponent.GetHediffDefNames();

            // 遍历defNames列表
            foreach (string defName in defNames)
            {               
                if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
                {
                    HediffDef HediffDef = new HediffDef();
                    HediffDef.defName = defName;
                    HediffDef.isBad = false;
                    HediffDef.description = "Add mechanitor'bandwidth";
                    HediffDef.priceImpact = false;
                    HediffDef.label = "MechBandwidthBoost";
                    HediffDef.initialSeverity = 1;
                    HediffDef.minSeverity = 0;
                    HediffDef.maxSeverity = 2;
                    HediffDef.keepOnBodyPartRestoration = true;
                    HediffDef.levelIsQuantity = true;
                    HediffDef.hediffClass = typeof(Hediff_Level);
                    HediffDef.stages = HediffDef.stages ?? new List<HediffStage>();
                    HediffStage stage = new HediffStage();
                    stage.statOffsets = stage.statOffsets ?? new List<StatModifier>();
                    stage.minSeverity = 1;
                    // 添加HediffStage到HediffDef的stages中
                    HediffDef.stages.Add(stage);
                    HediffDef.duplicationAllowed = true;
                    HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                    DefDatabase<HediffDef>.Add(HediffDef);
                }
            }

        }
    }

}
