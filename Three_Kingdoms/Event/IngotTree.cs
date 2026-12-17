using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using Three_Kingdoms.Cards.Curse;
using Three_Kingdoms.Scripts;

namespace Three_Kingdoms.Event;

public sealed class IngotTree : CustomEventModel
{
    // 背景图位置
    public override string? CustomInitialPortraitPath => "res://Three_Kingdoms/images/events/IngotTree.png";

    // 设置一些数值
    public override bool IsAllowed(IRunState runState)
    {
        return ThreeKingdomsConfig.EnableEvents && runState.CurrentActIndex < 2;
    }
    protected override Task BeforeEventStarted(bool isPreFinished)
    {
        return Task.CompletedTask;
    }
    protected override void OnEventFinished()
    {
    }
    // 生成事件初始选项：选择20金币/离开
    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        Option(TakeGold_1),
        Option(Leave),
    ];
    //选择20金币
    private async Task TakeGold_1()
    {
        if (await GainGoldAndMaybeCurse(20m, 10))
        {
            return;
        }
        Choose2Page();
    }
    //选择50金币
    private async Task TakeGold_2()
    {
        if (await GainGoldAndMaybeCurse(50m, 20))
        {
            return;
        }
        Choose3Page();
    }
    //选择100金币
    private async Task TakeGold_3()
    {
        if (await GainGoldAndMaybeCurse(100m, 40))
        {
            return;
        }
        Choose4Page();
    }
    //选择200金币
    private async Task TakeGold_4()
    {
        if (await GainGoldAndMaybeCurse(200m, 70))
        {
            return;
        }
        Leave_Page();
    }
    private async Task<bool> GainGoldAndMaybeCurse(decimal amount, int curseChance)
    {
        if (Owner == null)
        {
            return true;
        }

        await PlayerCmd.GainGold(amount, Owner);
        if (Owner.RunState.Rng.Niche.NextInt(100) >= curseChance)
        {
            return false;
        }

        CardModel greed = Owner.RunState.CreateCard<Greed>(Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(greed, PileType.Deck));
        SetEventFinished(PageDescription("CURSED_LEAVE"));
        return true;
    }
    // 离开
    private async Task Leave()
    {
        Leave_Page();
    }
    //离开界面
    private void Leave_Page()
    {
        SetEventFinished(PageDescription("SAFE_LEAVE"));
    }
    // 事件第二阶段:选择50金币/离开
    private void Choose2Page()
    {
        SetEventState(PageDescription("CHOOSE_50_OR_LEAVE"), [
            Option(TakeGold_2, "CHOOSE_50_OR_LEAVE"),
            Option(Leave, "CHOOSE_50_OR_LEAVE"),
        ]);
    }
    // 事件第三阶段:选择100金币/离开
    private void Choose3Page()
    {
        SetEventState(PageDescription("CHOOSE_100_OR_LEAVE"), [
            Option(TakeGold_3, "CHOOSE_100_OR_LEAVE"),
            Option(Leave, "CHOOSE_100_OR_LEAVE"),
        ]);
    }
    // 事件第四阶段:选择200金币/离开
    private void Choose4Page()
    {
        SetEventState(PageDescription("CHOOSE_200_OR_LEAVE"), [
            Option(TakeGold_4, "CHOOSE_200_OR_LEAVE"),
            Option(Leave, "CHOOSE_200_OR_LEAVE"),
        ]);
    }
}
