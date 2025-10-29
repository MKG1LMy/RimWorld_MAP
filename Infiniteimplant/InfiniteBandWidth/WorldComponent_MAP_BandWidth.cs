using System.Collections.Generic;
using UnityEngine;
using Verse;
using RimWorld;
using RimWorld.Planet;


namespace MAP.InfiniteBandWidth
{
    public class WorldComponent_MAP_BandWidth : WorldComponent
    {
        // 用于保存HediffDef名字的列表
        public List<string> defNames;

        // 用于保存每个HediffDef的statOffset属性的列表
        public List<float> statOffsetsvalue;

        public WorldComponent_MAP_BandWidth(World world) : base(world)
        {
            defNames = new List<string>();
            statOffsetsvalue = new List<float>(); // 初始化新的列表
        }


        // 在这个方法中保存你的数据
        public override void ExposeData()
        {
            Scribe_Collections.Look(ref defNames, "defNames", LookMode.Value);
            Scribe_Collections.Look(ref statOffsetsvalue, "statOffsetsvalue", LookMode.Value); // 加载和保存新的列表

            //加载Hediffdef
            for (int i = 0; i < defNames.Count; i++)
            {
                string defName = defNames[i];
                float statOffsetvalue = statOffsetsvalue[i]; // 获取对应的statOffset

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
                    stage.statOffsets = new List<StatModifier>(); // 创建新的statOffset列表
                    StatModifier statModifier = new StatModifier { stat = StatDefOf.MechBandwidth, value = statOffsetvalue };
                    stage.statOffsets.Add(statModifier);
                    stage.minSeverity = 1;
                    // 添加HediffStage到HediffDef的stages中
                    HediffDef.stages.Add(stage);
                    HediffDef.duplicationAllowed = true;
                    HediffDef.defaultLabelColor = new Color(0.6f, 0.6f, 1.0f);
                    DefDatabase<HediffDef>.Add(HediffDef);
                }
            }
        }

        // 添加一个新的HediffDef名字和对应的statOffset到列表中
        public void AddHediffDef(string name, float statOffsetvalue)
        {
            // 检查defName是否已经存在
            int index = defNames.IndexOf(name);
            if (index != -1)
            {
                // 如果存在，则先移除原先的
                defNames.RemoveAt(index);
                statOffsetsvalue.RemoveAt(index);
            }

            // 添加新的HediffDef名字和对应的statOffset
            defNames.Add(name);
            statOffsetsvalue.Add(statOffsetvalue);
        }


        // 删除一个存在的HediffDef名字和对应的statOffset
        public void RemoveHediffDef(string name)
        {
            // 检查defName是否存在
            int index = defNames.IndexOf(name);
            if (index != -1)
            {
                defNames.RemoveAt(index);
                statOffsetsvalue.RemoveAt(index); // 移除对应的statOffset
            }
        }

        // 获取所有的HediffDef名字
        public List<string> GetHediffDefNames()
        {
            return defNames;
        }
    }
}

