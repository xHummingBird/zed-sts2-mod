using Godot;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Nodes;

public partial class ZedNRestSiteCharacter : NRestSiteCharacter
{
    public override void _Ready()
    {
        base._Ready();

        if (Player?.Character is not Character.Zed)
            return;

        bool isTransformed =
            Player.GetRelic<ZedsHeart>()?.IsTransformed == true;

        var animPlayer =
            GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer == null)
            return;

        string animationName =
            isTransformed
                ? "rest_site_sr"
                : "rest_site_normal";

        if (animPlayer.HasAnimation(animationName))
        {
            animPlayer.Play(animationName);
        }
    }
}