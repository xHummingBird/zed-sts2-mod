using BaseLib.Extensions;
using BaseLib.Utils;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Zed.ZedCode.Cards.Basic;

public class StrikeZed() : ZedCard(1, CardType.Attack,
    CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new DamageVar(5, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null && Owner?.Character is Character.Zed zed)
        {
            AudioHelper.PlayRandomAttack();
            zed.DashTo(Owner.Creature, play.Target, 0.2F, 250, false, "attack");
            await Task.Delay(150);
            SfxCmd.Play("res://Zed/sfx/from_tifa/punch_swing_1.wav");
            await Task.Delay(50);
            zed.PlayVfxOnTarget(
                play.Target,
                "res://Zed/scenes/vfx.tscn",
                "hit"
            );
            await CommonActions.CardAttack(this, play.Target)
                .WithHitFx(null, "res://Zed/sfx/from_killia/punch_normal.mp3")
                .Execute(choiceContext);
            await zed.Retreat(ownerCreature, duration: 0.2F);
        }
        else await CommonActions.CardAttack(this, play.Target)
            .WithHitFx(null, "res://Zed/sfx/from_killia/punch_normal.mp3")
            .Execute(choiceContext);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}