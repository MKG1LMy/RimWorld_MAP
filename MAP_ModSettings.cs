using System.Collections.Generic;
using Verse;
using RimWorld;
using UnityEngine;
using System.Reflection;


namespace MAP
{
    public class MAP_ModSettings : ModSettings
    {
        private static readonly Dictionary<string, bool> DefaultImplantsEnabled = new Dictionary<string, bool>
    {
        { "EntropyStomach", true },
        { "NeurologicalAwarenessAid", true },
        { "MentalTerminal", true },
        { "DeathrestInhibitors", true },
        { "RationalityCore", true },
        { "MechBandWidthUpgradeComponent", true },
        { "HemogenGenerator", true },
        { "MechanoidWorkMotivator", true },
        { "MechanoidRemoteRepairController", true },
        { "MechanoidReactorRecirculationController", true },
        { "MechanoidWorkSkillEnhancementDevice", true },
        { "MeditationAid", true },
        { "ShortWaveCommunicator", true },
        { "LogicalCalculator", true }
    };

        private static readonly Dictionary<string, bool> DefaultMechanoidsEnabled = new Dictionary<string, bool>
    {
        { "MAP_Mech_Commander", true },
        { "MAP_Mech_EnergyMilitor", true },
        { "MAP_Mech_Minditor", true },
        { "MAP_Mech_AssaultTacticalDoll", true },
        { "MAP_Mech_AccurateTacticalDoll", true },
        { "MAP_Mech_RaidTacticalDoll", true },
        { "MAP_Mech_Imitator", true }        
    };

        private static readonly Dictionary<string, bool> DefaultOtherSettingsEnabled = new Dictionary<string, bool>
    {
        { "Enable Fabricor Do Art work", false },
        { "Enable Server", true }
    };

        // 字典属性
        public Dictionary<string, bool> implantsEnabled = new Dictionary<string, bool>(DefaultImplantsEnabled);
        public Dictionary<string, bool> mechanoidsEnabled = new Dictionary<string, bool>(DefaultMechanoidsEnabled);
        public Dictionary<string, bool> otherSettingsEnabled = new Dictionary<string, bool>(DefaultOtherSettingsEnabled);
        
        // 保存和加载数据
        public override void ExposeData()
        {
            base.ExposeData();

            // 加载数据
            Scribe_Collections.Look(ref implantsEnabled, "implantsEnabled", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref mechanoidsEnabled, "mechanoidsEnabled", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref otherSettingsEnabled, "otherSettingsEnabled", LookMode.Value, LookMode.Value);

            // 合并默认值
            MergeWithDefaults(implantsEnabled, DefaultImplantsEnabled);
            MergeWithDefaults(mechanoidsEnabled, DefaultMechanoidsEnabled);
            MergeWithDefaults(otherSettingsEnabled, DefaultOtherSettingsEnabled);
        }

        // 合并当前设置和默认值
        private void MergeWithDefaults(Dictionary<string, bool> current, Dictionary<string, bool> defaults)
        {
            // 创建一个列表来存储需要移除的键
            List<string> keysToRemove = new List<string>();

            // 检查当前字典中的键是否存在于默认字典中
            foreach (var key in current.Keys)
            {
                if (!defaults.ContainsKey(key))
                {
                    keysToRemove.Add(key); // 如果不存在，标记为需要移除
                }
            }

            // 移除当前字典中不存在于默认字典中的键
            foreach (var key in keysToRemove)
            {
                current.Remove(key);
            }

            // 添加默认字典中不存在于当前字典中的键
            foreach (var kvp in defaults)
            {
                if (!current.ContainsKey(kvp.Key))
                {
                    current[kvp.Key] = kvp.Value;
                }
            }
        }






        //创建窗口
        // 用于标签页切换
        public enum SettingsTab
        {
            Implants,
            Mechanoids,
            Others
        }

        public SettingsTab selectedTab = SettingsTab.Implants;

        // 创建交互窗口
        public void DoWindowContents(Rect inRect)
        {

            // 调整 Tab 矩形区域
            Rect tabRect = new Rect(inRect.x, inRect.y + 20f, inRect.width, 30f);
            List<TabRecord> tabs = new List<TabRecord>
            {
                new TabRecord("Implant Settings", () => selectedTab = SettingsTab.Implants, selectedTab == SettingsTab.Implants),
                new TabRecord("Mechanoid Settings", () => selectedTab = SettingsTab.Mechanoids, selectedTab == SettingsTab.Mechanoids),
                new TabRecord("Other Settings", () => selectedTab = SettingsTab.Others, selectedTab == SettingsTab.Others)
            };
            TabDrawer.DrawTabs(tabRect, tabs);

            Rect scrollViewRect = new Rect(inRect.x, inRect.y + 50f, inRect.width, inRect.height - 50f);
            float viewHeight = 1000f; // 假设内容的高度
            Rect viewRect = new Rect(0f, 0f, scrollViewRect.width - 16f, viewHeight);

            Widgets.BeginScrollView(scrollViewRect, ref scrollPosition, viewRect);
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(viewRect);

            switch (selectedTab)
            {
                case SettingsTab.Implants:
                    DrawImplantSettings(listingStandard);
                    break;
                case SettingsTab.Mechanoids:
                    DrawMechanoidSettings(listingStandard);
                    break;
                case SettingsTab.Others:
                    DrawOtherSettings(listingStandard);
                    break;
            }

            listingStandard.End();

            // 添加一个按钮来应用设置
            Rect applyButtonRect = new Rect(inRect.x, scrollViewRect.yMax, inRect.width, 30f);
            if (Widgets.ButtonText(applyButtonRect, "Apply Settings"))
            {
                ApplySettings();
            }

            Widgets.EndScrollView();
        }

        // 滚动条位置
        private Vector2 scrollPosition = Vector2.zero;

        private void DrawImplantSettings(Listing_Standard listingStandard)
        {
            List<string> implantKeys = new List<string>(implantsEnabled.Keys); // 使用临时列表
            foreach (var key in implantKeys)
            {
                bool isEnabledTemp = implantsEnabled[key]; // 临时变量
                listingStandard.CheckboxLabeled(key, ref isEnabledTemp);
                implantsEnabled[key] = isEnabledTemp; // 更新值
            }
        }

        private void DrawMechanoidSettings(Listing_Standard listingStandard)
        {
            List<string> mechanoidKeys = new List<string>(mechanoidsEnabled.Keys); // 使用临时列表
            foreach (var key in mechanoidKeys)
            {
                bool isEnabledTemp = mechanoidsEnabled[key]; // 临时变量
                listingStandard.CheckboxLabeled(key, ref isEnabledTemp);
                mechanoidsEnabled[key] = isEnabledTemp; // 更新值
            }
        }

        private void DrawOtherSettings(Listing_Standard listingStandard)
        {
            List<string> otherKeys = new List<string>(otherSettingsEnabled.Keys); // 使用临时列表
            foreach (var key in otherKeys)
            {
                bool isEnabledTemp = otherSettingsEnabled[key]; // 临时变量
                listingStandard.CheckboxLabeled(key, ref isEnabledTemp);
                otherSettingsEnabled[key] = isEnabledTemp; // 更新值
            }
        }













        // 应用设置
        public void ApplySettings()
        {
            // 应用植入物设置
            foreach (KeyValuePair<string, bool> entry in implantsEnabled)
            {
                string implantName = entry.Key;
                bool isEnabled = entry.Value;

                if (!isEnabled)
                {
                    ThingDef implantDef = DefDatabase<ThingDef>.GetNamedSilentFail(implantName);
                    if (implantDef != null)
                    {
                        // 移除相关 RecipeDef 所需的 ResearchDef
                        RemoveRecipeDefForRecipeMaker(implantDef);
                    }
                    else
                    {
                        Debug.Log($"There is no defname {implantName}");
                    }
                }
            }

            // 应用机械族设置
            foreach (KeyValuePair<string, bool> entry in mechanoidsEnabled)
            {
                string mechanoidName = entry.Key;
                bool isEnabled = entry.Value;

                if (!isEnabled)
                {
                    ThingDef mechanoidDef = DefDatabase<ThingDef>.GetNamedSilentFail(mechanoidName);
                    if (mechanoidDef != null)
                    {
                        // 移除相关 RecipeDef 所需的 ResearchDef
                        RemoveRecipesResearchForThing(mechanoidDef);
                    }
                    else
                    {
                        Debug.Log($"There is no defname {mechanoidName}");
                    }
                }
            }

            // 应用其他设置
            foreach (KeyValuePair<string, bool> entry in otherSettingsEnabled)
            {
                string otherSettingName = entry.Key;
                bool isEnabled = entry.Value;

                switch (otherSettingName)
                {
                    case "Enable Fabricor Do Art work":
                        if (isEnabled)
                        {
                            EnableFabricorDoArtWork();
                        }
                        break;

                    case "Enable Server":
                        if (!isEnabled)
                        {
                            RemoveResearchForThingDef(MAP_ModDefof.MAP_Server);
                        }
                        break;

                    default:
                        // 默认逻辑
                        break;
                }
            }
        }

        // 移除与指定 ThingDef 相关的 RecipeDef 所需的 ResearchDef
        private void RemoveRecipesResearchForThing(ThingDef def)
        {
            // 获取所有的 RecipeDef
            List<RecipeDef> allRecipeDefsListForReading = DefDatabase<RecipeDef>.AllDefsListForReading;

            if (allRecipeDefsListForReading != null)
            {
                foreach (RecipeDef recipe in allRecipeDefsListForReading)
                {
                    // 检查 recipe 是否包含目标 ThingDef 作为成分或产品
                    if (recipe.ingredients.Any(ingred => ingred.IsFixedIngredient && ingred.FixedIngredient == def) ||
                        recipe.products.Any(product => product.thingDef == def))
                    {
                        // 移除与 RecipeDef 相关的 ResearchDef
                        RemoveResearchForRecipe(recipe);
                    }
                }

                Debug.Log($"Removed research requirements for recipes containing {def.defName} as ingredient or product.");
            }
            else
            {
                Debug.Log("Failed to retrieve RecipeDefs.");
            }

            // 处理 ThingDef 的 recipeMaker 中的 researchPrerequisite
            if (def.recipeMaker != null && def.recipeMaker.researchPrerequisite != null)
            {
                RemoveResearchForRecipeMaker(def.recipeMaker);
            }
        }

        // 移除与指定 RecipeDef 相关的 ResearchDef
        private void RemoveResearchForRecipe(RecipeDef recipe)
        {
            // 获取 Remove 方法的 MethodInfo 对象
            MethodInfo removeMethod = typeof(DefDatabase<ResearchProjectDef>).GetMethod("Remove", BindingFlags.NonPublic | BindingFlags.Static);

            if (removeMethod != null && recipe.researchPrerequisite != null)
            {
                // 调用 Remove 方法移除相关的 ResearchDef
                removeMethod.Invoke(null, new object[] { recipe.researchPrerequisite });
                Debug.Log($"Removed research {recipe.researchPrerequisite.defName} for recipe {recipe.defName}.");
            }
            else
            {
                Debug.Log("Failed to retrieve Remove method from DefDatabase<ResearchProjectDef> or no research prerequisite found.");
            }
        }

        // 移除与指定 RecipeMaker 相关的 ResearchDef
        private void RemoveResearchForRecipeMaker(RecipeMakerProperties recipeMaker)
        {
            // 获取 Remove 方法的 MethodInfo 对象
            MethodInfo removeMethod = typeof(DefDatabase<ResearchProjectDef>).GetMethod("Remove", BindingFlags.NonPublic | BindingFlags.Static);

            if (removeMethod != null && recipeMaker.researchPrerequisite != null)
            {
                // 调用 Remove 方法移除相关的 ResearchDef
                removeMethod.Invoke(null, new object[] { recipeMaker.researchPrerequisite });
                Debug.Log($"Removed research {recipeMaker.researchPrerequisite.defName} for recipeMaker.");
            }
            else
            {
                Debug.Log("Failed to retrieve Remove method from DefDatabase<ResearchProjectDef> or no research prerequisite found in recipeMaker.");
            }
        }


        //移除指定Thingdef
        private void RemoveResearchForThingDef(ThingDef def)
        {
            if (def.researchPrerequisites != null)
            {
                // 获取 Remove 方法的 MethodInfo 对象
                MethodInfo removeMethod = typeof(DefDatabase<ResearchProjectDef>).GetMethod("Remove", BindingFlags.NonPublic | BindingFlags.Static);

                foreach (var researchDef in def.researchPrerequisites)
                {
                    
                    if (removeMethod != null)
                    {
                        // 调用 Remove 方法移除相关的 ResearchDef
                        removeMethod.Invoke(null, new object[] { researchDef });
                        Debug.Log($"Removed research {researchDef.defName} for ThingDef {def.defName}.");
                    }
                    else
                    {
                        Debug.Log("Failed to retrieve Remove method from DefDatabase<ResearchProjectDef>.");
                    }
                }
            }
        }


        //移除指定RecipeDef
        private void RemoveRecipeDefForRecipeMaker(ThingDef def)
        {
            // 获取 Remove 方法的 MethodInfo 对象
            MethodInfo removeMethod = typeof(DefDatabase<RecipeDef>).GetMethod("Remove", BindingFlags.NonPublic | BindingFlags.Static);
            string text = "Make_" + def.defName;
            RecipeDef recipeDef = DefDatabase<RecipeDef>.GetNamedSilentFail(text);
            if (removeMethod != null && recipeDef != null)
            {
                // 调用 Remove 方法移除相关的 ResearchDef
                removeMethod.Invoke(null, new object[] { recipeDef });
                Debug.Log($"Removed research {def.defName} for recipeMaker.");
            }
            else
            {
                Debug.Log("Failed to retrieve Remove method from DefDatabase<RecipeDef>.");
            }

        }



        // 启用 Fabricor 的艺术工作
        private void EnableFabricorDoArtWork()
        {
            ThingDef fabricorDef = DefDatabase<ThingDef>.GetNamedSilentFail("Mech_Fabricor");
            if (fabricorDef != null)
            {
                RaceProperties raceProps = fabricorDef.race;
                if (raceProps != null)
                {
                    if (!raceProps.mechEnabledWorkTypes.Contains(DefDatabase<WorkTypeDef>.GetNamed("Art")))
                    {
                        raceProps.mechEnabledWorkTypes.Add(DefDatabase<WorkTypeDef>.GetNamed("Art"));
                    }
                }
                Debug.Log($"There is fabricorDef");
            }
        }

        


    }
}


