using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Three_Kingdoms.Powers;

public class LongXiaoPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string? CustomPackedIconPath => "res://Three_Kingdoms/images/powers/LongXiao.png";
    public override string? CustomBigIconPath => "res://Three_Kingdoms/images/powers/LongXiao.png";

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (Owner.Player is not { } player ||
            dealer != Owner ||
            target.Side == Owner.Side ||
            result.UnblockedDamage <= 0 ||
            cardSource?.Type != CardType.Attack ||
            cardSource.Owner != player)
        {
            return;
        }

        // This callback runs after damage; compare HP at the moment the attack hit.
        bool targetHadMoreHp = target.CurrentHp + result.UnblockedDamage - result.OverkillDamage > Owner.CurrentHp;

        await CardPileCmd.Draw(choiceContext, Amount, player);
        if (targetHadMoreHp)
        {
            await PlayerCmd.GainEnergy(Amount, player);
        }
    }
}
