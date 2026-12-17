using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Three_Kingdoms.Powers;

[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Heal))]
internal static class LongXiaoHealPatch
{
    private static bool Prefix(Creature creature, ref Task __result)
    {
        if (!creature.HasPower<LongXiaoPower>())
        {
            return true;
        }

        __result = Task.CompletedTask;
        return false;
    }
}
