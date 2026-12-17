using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Three_Kingdoms.Character;

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
internal static class TkAttackAnimationHook
{
    private static void Prefix(CardPlay cardPlay)
    {
        if (cardPlay.Card.Type != CardType.Attack ||
            cardPlay.Card.Owner.Character is not TkCharacter)
            return;

        var creature = NCombatRoom.Instance?.GetCreatureNode(cardPlay.Card.Owner.Creature);
        if (creature?.Visuals is TkCreatureVisuals visuals)
            visuals.PlayAttack();
    }
}
