using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Three_Kingdoms.Character;

[GlobalClass]
public partial class TkCreatureVisuals : NCreatureVisuals
{
    private AnimatedSprite2D? _idle;
    private AnimatedSprite2D? _attack;
    private Node2D? _attackScene;
    private Tween? _transition;
    private Color _attackTint;

    private const float BlendDuration = 0.12f;

    public override void _Ready()
    {
        base._Ready();

        _idle = GetNode<AnimatedSprite2D>("Visuals");
        _attackScene = GetNode<Node2D>("Attack");
        _attack = _attackScene.GetNode<AnimatedSprite2D>("Visuals");
        _attack.AnimationFinished += ReturnToIdle;
        _attackTint = _attack.Modulate;

        _attackScene.Visible = false;
        _attack.Modulate = WithAlpha(_attackTint, 0f);
        _attack.Stop();
        _idle.Play("idle");
    }

    public void PlayAttack()
    {
        if (_idle == null || _attack == null || _attackScene == null)
            return;

        _transition?.Kill();
        var idleAlpha = _idle.Visible ? _idle.Modulate.A : 0f;
        var attackAlpha = _attackScene.Visible ? _attack.Modulate.A : 0f;

        _idle.Visible = true;
        _attackScene.Visible = true;
        _idle.Modulate = WithAlpha(Colors.White, idleAlpha);
        _attack.Modulate = WithAlpha(_attackTint, attackAlpha);
        _attack.Stop();
        _attack.Play("attack");

        _transition = CreateTween().SetParallel();
        _transition.TweenProperty(_idle, "modulate:a", 0f, BlendDuration);
        _transition.TweenProperty(_attack, "modulate:a", 1f, BlendDuration);
        _transition.Finished += () => _idle.Visible = false;
    }

    private void ReturnToIdle()
    {
        if (_idle == null || _attack == null || _attackScene == null)
            return;

        _transition?.Kill();
        var idleAlpha = _idle.Visible ? _idle.Modulate.A : 0f;
        var attackAlpha = _attack.Modulate.A;

        _idle.Visible = true;
        _idle.Modulate = WithAlpha(Colors.White, idleAlpha);
        _attack.Modulate = WithAlpha(_attackTint, attackAlpha);
        _idle.Play("idle");

        _transition = CreateTween().SetParallel();
        _transition.TweenProperty(_idle, "modulate:a", 1f, BlendDuration);
        _transition.TweenProperty(_attack, "modulate:a", 0f, BlendDuration);
        _transition.Finished += () => _attackScene.Visible = false;
    }

    private static Color WithAlpha(Color color, float alpha) =>
        new(color.R, color.G, color.B, alpha);
}
