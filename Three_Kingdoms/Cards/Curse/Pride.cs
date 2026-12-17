using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using Three_Kingdoms.Character;
namespace Three_Kingdoms.Cards.Curse;

[Pool(typeof(TkCardPool))]
public class Pride : CustomCardModel
{
    public override string PortraitPath => $"res://Three_Kingdoms/images/curse/{nameof(Pride)}.png";
    public override int MaxUpgradeLevel => 0;
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new List<CardKeyword>
    {
        CardKeyword.Eternal,
        CardKeyword.Unplayable,
        CardKeyword.Innate,
        CardKeyword.Retain
    };
    private const int energyCost = -1;
    private const CardType type = CardType.Curse;
    private const CardRarity rarity = CardRarity.Curse;
    private const TargetType targetType = TargetType.None;
    private const bool shouldShowInCardLibrary = true;
    public Pride() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }
}
