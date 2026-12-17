using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Three_Kingdoms.Character;
namespace Three_Kingdoms.Cards.Curse;

[Pool(typeof(TkCardPool))]
public class Sloth : CustomCardModel
{
    private const int _numOfCardsPerTurn = 1;

    private const string _calculatedCardsKey = "CalculatedCards";

    protected override bool ShouldGlowRedInternal => ShouldPreventCardPlay;

    private bool ShouldPreventCardPlay => CombatState != null && CardsPlayedThisTurn >= _numOfCardsPerTurn;
    public override string PortraitPath => $"res://Three_Kingdoms/images/curse/{nameof(Sloth)}.png";
    public override int MaxUpgradeLevel => 0;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Unplayable
    };
    private const int energyCost = -1;
    private const CardType type = CardType.Curse;
    private const CardRarity rarity = CardRarity.Curse;
    private const TargetType targetType = TargetType.None;
    private const bool shouldShowInCardLibrary = true;
    public override bool HasTurnEndInHandEffect => true;
    public Sloth() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new CalculationBaseVar(1m),
        new CalculationExtraVar(-1m),
        new CalculatedVar(_calculatedCardsKey).WithMultiplier((CardModel card, Creature? _) => Math.Min(1, ((Sloth)card).CardsPlayedThisTurn)),
        new HealVar(3m)
    ];

    private int CardsPlayedThisTurn => CombatManager.Instance.History.CardPlaysStarted.Count((CardPlayStartedEntry e) => e.HappenedThisTurn(CombatState) && e.CardPlay.Player == Owner);

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner != Owner || Pile?.Type != PileType.Hand)
        {
            return true;
        }

        return !ShouldPreventCardPlay;
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }
}
