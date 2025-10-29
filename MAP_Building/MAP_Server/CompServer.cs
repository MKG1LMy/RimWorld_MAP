using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace MAP.MAP_Building.MAP_Server
{
    class CompServer : ThingComp
    {
        private int tickToComp = 0;
        private const int MaxTickToComp = 80000; // 每 80000 个 tick 执行一次

        public override void CompTick()
        {
            base.CompTick();

            // 获取建筑的电力组件
            var powerComp = parent.GetComp<CompPowerTrader>();

            // 仅在通电时执行逻辑
            if (powerComp != null && powerComp.PowerOn)
            {
                if (tickToComp < MaxTickToComp)
                {
                    tickToComp++;
                }
                else
                {
                    tickToComp = 0;
                    CompleteRandomResearchProject();
                }
            }
        }

        private void CompleteRandomResearchProject()
        {
            // 获取所有未完成且有资格的研究项目
            List<ResearchProjectDef> unfinishedProjects = DefDatabase<ResearchProjectDef>.AllDefsListForReading
                .Where(proj => !proj.IsFinished && !Find.ResearchManager.IsCurrentProject(proj))
                .ToList();

            List<ResearchProjectDef> eligibleProjects = unfinishedProjects
                .Where(proj => proj.prerequisites == null || proj.prerequisites.All(prereq => prereq.IsFinished) && proj.AnalyzedThingsRequirementsMet == true)
                .ToList();

            if (eligibleProjects.Count > 0)
            {
                ResearchProjectDef projectToComplete = eligibleProjects.RandomElement();
                Find.ResearchManager.FinishProject(projectToComplete);

                Log.Message($"CompServer: Completed research project {projectToComplete.LabelCap}.");
                // 发送信件类型的通知
                string letterLabel = "Research Completed 研究完成";
                string letterText = $"The research project \"{projectToComplete.LabelCap}\" has been completed by server. 服务器已完成以下科技的检索\"{projectToComplete.LabelCap}\"。";
                LetterDef letterDef = LetterDefOf.PositiveEvent;
                Find.LetterStack.ReceiveLetter(letterLabel, letterText, letterDef);
            }
            else
            {
                Log.Message("CompServer: No eligible research projects found to complete.");
            }
        }

        // 添加当前进度的提示
        public override string CompInspectStringExtra()
        {
            float progressPercent = (float)tickToComp / MaxTickToComp * 100;
            return $"Current progress: {progressPercent:F1}%";
        }

        // 保存和加载 tickToComp 的值
        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref tickToComp, "tickToComp", 0);
        }
    }
}
