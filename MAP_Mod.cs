using System.Collections.Generic;
using UnityEngine;
using Verse;
using RimWorld;
using HarmonyLib;

namespace MAP
{
    public class MAP_Mod : Mod
    {
        // 静态设置实例
        public static MAP_ModSettings settings;

        public MAP_Mod(ModContentPack content) : base(content)
        {
            // 初始化Harmony
            var harmony = new Harmony("mzksg.MAP");
            harmony.PatchAll();

            // 初始化设置
            settings = GetSettings<MAP_ModSettings>();

            // 注册回调函数
            LongEventHandler.QueueLongEvent(() =>
            {
                // 应用设置
                settings.ApplySettings();
            }, "InitializingSettings", false, null);
        }

        // 绘制设置窗口内容
        public override void DoSettingsWindowContents(Rect inRect)
        {
            settings.DoWindowContents(inRect);
        }

        // 设置窗口的标题
        public override string SettingsCategory()
        {
            return "MAP Mod Settings";
        }
    }
}
