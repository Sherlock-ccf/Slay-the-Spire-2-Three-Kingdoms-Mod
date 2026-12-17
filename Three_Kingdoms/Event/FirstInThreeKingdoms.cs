using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using Three_Kingdoms.Cards.Curse;
using Three_Kingdoms.Scripts;

namespace Three_Kingdoms.Event;

public sealed class FirstInThreeKingdoms : CustomEventModel
{
    private const decimal RechargeCost = 50m;
    private const decimal RecoveryAmount = 10m;

    public override string? CustomInitialPortraitPath =>
        "res://Three_Kingdoms/images/events/FirstInThreeKingdoms.png";

    public override bool IsAllowed(IRunState runState) =>
        ThreeKingdomsConfig.EnableEvents &&
        runState.TotalFloor == 1 && runState.Players.All(player => player.Gold >= RechargeCost);

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        Option(Recharge),
        Option(Decline),
    ];

    private async Task Recharge()
    {
        if (Owner == null || Owner.Gold < RechargeCost)
        {
            return;
        }

        List<CardModel> commonCards = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(card => card.Rarity == CardRarity.Common)
            .ToList();
        CardModel? selected = Owner.RunState.Rng.Niche.NextItem(commonCards);
        if (selected == null)
        {
            return;
        }

        await PlayerCmd.LoseGold(RechargeCost, Owner, GoldLossType.Spent);
        CardModel card = Owner.RunState.CreateCard(selected, Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
        SetEventFinished(PageDescription("RECHARGED"));
    }

    private async Task Decline()
    {
        if (Owner == null)
        {
            return;
        }

        await CreatureCmd.Heal(Owner.Creature, RecoveryAmount);
        CardModel envy = Owner.RunState.CreateCard<Envy>(Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(envy, PileType.Deck));
        SetEventFinished(PageDescription("DECLINED"));
    }
}
