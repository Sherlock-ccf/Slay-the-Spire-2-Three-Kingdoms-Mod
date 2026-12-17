using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Three_Kingdoms.Character;
using MegaCrit.Sts2.Core.Models;
using Three_Kingdoms.Node;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Three_Kingdoms.Cards.Token;
namespace Three_Kingdoms.Cards.Ancient;

[Pool(typeof(TkCardPool))]
public class ShuLi : CustomCardModel
{
    public string SfxPath => $"res://Three_Kingdoms/sfx/{nameof(ShuLi)}.mp3";
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    public override string PortraitPath => $"res://Three_Kingdoms/images/cards/{nameof(ShuLi)}.png";
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword> { CardKeyword.Exhaust };
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("AddChouLi",3m)
    ];

    public ShuLi() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardPlayer.PlayCardSfx(SfxPath);
        List<CardModel> chouli = new List<CardModel>();
        if (CombatState == null)
        {
            return;
        }
        for (int i = 0; i < DynamicVars["AddChouLi"].BaseValue; i++)
        {
            chouli.Add(CombatState.CreateCard<ChouLi>(Owner));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(chouli, PileType.Hand, null);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["AddChouLi"].UpgradeValueBy(1);
    }
}
