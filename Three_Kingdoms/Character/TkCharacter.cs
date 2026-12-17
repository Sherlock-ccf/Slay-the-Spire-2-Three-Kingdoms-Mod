using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Characters;
using Godot;
using Three_Kingdoms.Cards.Basic;
using Three_Kingdoms.Relics;
using System.Diagnostics.CodeAnalysis;
namespace Three_Kingdoms.Character;

public class TkCharacter : PlaceholderCharacterModel
{
    public override Color NameColor => new(1f, 1f, 0.6f);
    public override Color EnergyLabelOutlineColor => new(0.8f, 0.7f, 0f);

    public override CharacterGender Gender => CharacterGender.Masculine;

    public override int StartingHp => 70;

    public override string CustomVisualPath => "res://Three_Kingdoms/scenes/Tk_character.tscn";

    //出牌时卡牌的拖尾特效场景
    // public override string CustomTrailPath => "res://scenes/vfx/card_trail_ironclad.tscn";

    public override string CustomIconTexturePath => "res://Three_Kingdoms/images/icon/Tk_icon.svg";

    public override string CustomIconPath => "res://Three_Kingdoms/scenes/Tk_icon.tscn";

    public override string CustomEnergyCounterPath => "res://Three_Kingdoms/scenes/Tk_energy_counter.tscn";

    public override string CustomRestSiteAnimPath => "res://Three_Kingdoms/scenes/Tk_rest_site.tscn";

    public override string CustomMerchantAnimPath => "res://Three_Kingdoms/scenes/Tk_merchant.tscn";

    // public override string CustomArmPointingTexturePath => null;
    // public override string CustomArmRockTexturePath => null;
    // public override string CustomArmPaperTexturePath => null;
    // public override string CustomArmScissorsTexturePath => null;

    public override string CustomCharacterSelectBg => "res://Three_Kingdoms/scenes/Tk_bg.tscn";
    public override string CustomCharacterSelectIconPath => "res://Three_Kingdoms/images/select/char_select_Tk.png";
    public override string CustomCharacterSelectLockedIconPath => "res://Three_Kingdoms/images/select/char_select_Tk_locked.png";

    // public override string CustomCharacterSelectTransitionPath => "res://materials/transitions/ironclad_transition_mat.tres";

    // public override string CustomMapMarkerPath => null;

    // public override string CustomAttackSfx => null;
    // public override string CustomCastSfx => null;
    // public override string CustomDeathSfx => null;
    // public override string CharacterSelectSfx => null;
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override CardPoolModel CardPool => ModelDb.CardPool<TkCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<TkRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<TkPotionPool>();
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<Sha>(),
        ModelDb.Card<Sha>(),
        ModelDb.Card<Sha>(),
        ModelDb.Card<Sha>(),
        ModelDb.Card<Sha>(),
        ModelDb.Card<Shan>(),
        ModelDb.Card<Shan>(),
        ModelDb.Card<Shan>(),
        ModelDb.Card<Shan>(),
        ModelDb.Card<Tao>(),
        ModelDb.Card<Jiu>(),
    ];
    public override IReadOnlyList<RelicModel> StartingRelics => [
        ModelDb.Relic<InitRelicOne>()
    ];
    public override List<string> GetArchitectAttackVfx() => [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];
}
