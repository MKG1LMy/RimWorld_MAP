using System.Collections.Generic;
using RimWorld;
using Verse;
using HarmonyLib;
using RimWorld.Planet;
using UnityEngine;


namespace MAP.Commander.patch
{


    [HarmonyPatch(typeof(FormCaravanComp), "CanReformNow")]
    public static class CanReformNow_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(FormCaravanComp __instance, ref bool __result)
        {
            if (!__result)
            {
                MapParent mapParent = (MapParent)__instance.parent;
                if (mapParent.HasMap && __instance.Reform && __instance.CanFormOrReformCaravanNow)
                {
                    foreach (Pawn pawn in mapParent.Map.mapPawns.AllPawns)
                    {
                        if (pawn.def.defName == "MAP_Mech_Commander" && pawn.Faction == Faction.OfPlayer)
                        {
                            __result = true;
                            break;
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(FormCaravanComp), "CanFormOrReformCaravanNow", MethodType.Getter)]
    public static class CanFormOrReformCaravanNow_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(FormCaravanComp __instance, ref bool __result)
        {
            if (!__result)
            {
                MapParent mapParent = (MapParent)__instance.parent;

                if (mapParent.HasMap && !(__instance.Reform && __instance.AnyActiveThreatNow))
                {
                    foreach (Pawn pawn in mapParent.Map.mapPawns.AllPawns)
                    {
                        if (pawn.def.defName == "MAP_Mech_Commander" && pawn.Faction == Faction.OfPlayer)
                        {
                            __result = true;
                            break;
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(FormCaravanComp), "GetGizmos")]
    public static class FormCaravanComp_GetGizmos_Patch
    {
        public static readonly Texture2D FormCaravanCommand = ContentFinder<Texture2D>.Get("UI/Commands/FormCaravan");
        static void Postfix(FormCaravanComp __instance, ref IEnumerable<Gizmo> __result)
        {
            MapParent mapParent = (MapParent)__instance.parent;
            if (!mapParent.HasMap || !__instance.Reform || !__instance.CanFormOrReformCaravanNow)
            {
                return;
            }

            // Check if there is a MAP_Mech_Commander object in the player faction
            bool hasMechCommander = false;
            foreach (Thing thing in mapParent.Map.listerThings.AllThings)
            {
                if (thing.def.defName == "MAP_Mech_Commander" && thing.Faction == Faction.OfPlayer)
                {
                    hasMechCommander = true;
                    break;
                }
            }

            if (!hasMechCommander)
            {
                return;
            }

            List<Gizmo> gizmoList = new List<Gizmo>(__result);
            bool hasCommandReformCaravan = false;
            for (int i = 0; i < gizmoList.Count; i++)
            {
                Command_Action command_Action = gizmoList[i] as Command_Action;
                if (command_Action != null && command_Action.defaultLabel == "CommandReformCaravan".Translate())
                {
                    hasCommandReformCaravan = true;
                    break;
                }
            }

            if (hasCommandReformCaravan)
            {
                return;
            }

            Command_Action newCommand_Action = new Command_Action();
            newCommand_Action.defaultLabel = "CommandReformCaravan".Translate();
            newCommand_Action.defaultDesc = "CommandReformCaravanDesc".Translate();
            newCommand_Action.icon = FormCaravanCommand;
            newCommand_Action.hotKey = KeyBindingDefOf.Misc2;
            newCommand_Action.tutorTag = "ReformCaravan";
            newCommand_Action.action = delegate
            {
                Find.WindowStack.Add(new Dialog_FormCaravan(mapParent.Map, true));
            };
            if (GenHostility.AnyHostileActiveThreatToPlayer(mapParent.Map, true))
            {
                newCommand_Action.Disable("CommandReformCaravanFailHostilePawns".Translate());
            }
            gizmoList.Add(newCommand_Action);

            __result = gizmoList;
        }
    }

}
