using System.Collections.Generic;
using UnityEngine;
using Verse;
using RimWorld;
using RimWorld.Planet;


namespace MAP.InfiniteMechRepair
{
    public class WorldComponent_MAP_MechRepair : WorldComponent
    {
        // 用于保存HediffDef名字的列表
        public List<string> defNames;

        public WorldComponent_MAP_MechRepair(World world) : base(world)
        {
            defNames = new List<string>(); // 在这里添加你的初始化代码           
        }
        

        // 在这个方法中保存你的数据
        public override void ExposeData()
        {            
            Scribe_Collections.Look(ref defNames, "defNames", LookMode.Value);

            //加载Hediffdef
            foreach (string defName in defNames)
            {
                if (DefDatabase<HediffDef>.GetNamedSilentFail(defName) == null)
                {
                    HediffDef HediffDef = new HediffDef();
                    HediffDef.defName = defName;
                    HediffDef.isBad = false;
                    HediffDef.description = "Mechanoid is being repaired.";
                    HediffDef.priceImpact = false;
                    HediffDef.label = "MechRepairBoost";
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
                    HediffDef.defaultLabelColor = new Color(0.6f, 1.0f, 0.6f);
                    DefDatabase<HediffDef>.Add(HediffDef);
                }
            }
        }

        // 添加一个新的HediffDef名字到列表中
        public void AddHediffDefName(string name)
        {
            // 检查defName是否已经存在
            if (!defNames.Contains(name))
            {
                defNames.Add(name);
            }
        }

        // 删除一个存在的HediffDef名字
        public void RemoveHediffDefName(string name)
        {
            // 检查defName是否存在
            if (defNames.Contains(name))
            {
                defNames.Remove(name);
            }
        }

        // 获取所有的HediffDef名字
        public List<string> GetHediffDefNames()
        {
            return defNames;
        }

        
        


    }
}
