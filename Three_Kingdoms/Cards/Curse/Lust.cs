using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using Three_Kingdoms.Character;
namespace Three_Kingdoms.Cards.Curse;

[Pool(typeof(TkCardPool))]
public class Lust : CustomCardModel
{
    public override string PortraitPath => $"res://Three_Kingdoms/images/curse/{nameof(Lust)}.png";
    public override int MaxUpgradeLevel => 0;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Exhaust,
        CardKeyword.Eternal
    };
    protected override IEnumerable<IHoverTip> ExtraHoverTips => new List<IHoverTip> { HoverTipFactory.FromCard<Slimed>() };
    private const int energyCost = 0;
    private const CardType type = CardType.Curse;
    private const CardRarity rarity = CardRarity.Curse;
    private const TargetType targetType = TargetType.None;
    private const bool shouldShowInCardLibrary = true;
    public Lust() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = PileType.Hand.GetPile(Owner).Cards.ToList();
        int cardCount = list.Count;
        foreach (CardModel item in list)
        {
            await CardCmd.Exhaust(choiceContext, item);
        }
        if (CombatState == null)
        {
            return;
        }
        List<CardModel> slimed = new List<CardModel>();
        for (int i = 0; i < cardCount; i++)
        {
            slimed.Add(CombatState.CreateCard<Slimed>(Owner));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(slimed, PileType.Hand, null);
    }
    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner != Owner)
        {
            return true;
        }
        CardPile? pile = Pile;
        if (pile == null || pile.Type != PileType.Hand)
        {
            return true;
        }
        if (card is Lust)
        {
            return true;
        }
        if (autoPlayType != AutoPlayType.None)
        {
            return true;
        }
        return false;
    }
}
