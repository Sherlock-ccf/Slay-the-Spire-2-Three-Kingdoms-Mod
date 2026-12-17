using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace Three_Kingdoms.Node;

[GlobalClass]
public partial class TkMerchantCharacter : NMerchantCharacter
{
    public override void _Ready()
    {
        // The base class expects a Spine sprite; this merchant uses the idle frame scene.
        GetNode<AnimatedSprite2D>("IdleVisual/Visuals").Play("idle");
    }
}

[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter.PlayAnimation))]
internal static class TkMerchantAnimationPatch
{
    private static bool Prefix(NMerchantCharacter __instance)
    {
        if (__instance is not TkMerchantCharacter merchant)
        {
            return true;
        }

        merchant.GetNodeOrNull<AnimatedSprite2D>("IdleVisual/Visuals")?.Play("idle");
        return false;
    }
}
