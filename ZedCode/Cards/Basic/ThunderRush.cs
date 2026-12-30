using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Basic;

public class ThunderRush() : ZedCard(1, CardType.Attack,
    CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DamageVar(7, ValueProp.Move),
        new PowerVar<VulnerablePower>(1)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature?.HasPower<OverchargePower>() == true;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null && Owner?.Character is Character.Zed zed)
        {
            CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
            AudioHelper.PlayRandomPhrase();
            zed.PlayAnimation(ownerCreature, "thunder_rush");
            await Task.Delay(133);
            SfxCmd.Play("res://Zed/sfx/from_killia/charge_thunder (2).wav");
            await Task.Delay(317);
            SfxCmd.Play("res://Zed/sfx/from_killia/charge_thunder (1).wav");
            zed.DashTo(Owner.Creature, play.Target, 0.15F, -250, false, "thunder_rush");
            await Task.Delay(100);
            SfxCmd.Play("res://Zed/sfx/from_tifa/punch_swing_1.wav");
            await Task.Delay(50);
            zed.PlayVfxOnTarget(
                play.Target,
                "res://Zed/scenes/vfx.tscn",
                "thunder_rush_hit"
            );
            await CommonActions.CardAttack(this, play.Target)
                .WithHitFx(null, "res://Zed/sfx/from_tifa/punch_hit_hard.wav")
                .Execute(choiceContext);
            if (ownerCreature.HasPower<OverchargePower>())
                await PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target, DynamicVars.Vulnerable.BaseValue,
                    Owner.Creature, this);
            await zed.Retreat(ownerCreature, duration: 0.2F);
            CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
        }
        else await CommonActions.CardAttack(this, play.Target)
            .WithHitFx(null, "res://Zed/sfx/from_killia/punch_normal.mp3")
            .Execute(choiceContext);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}