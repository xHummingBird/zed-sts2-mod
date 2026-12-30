using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Zed.ZedCode.Powers;

public sealed class ResidualEnergyPower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (amount <= 0m)
            return;

        if (power.Owner != Owner)
            return;

        if (power is not OverchargePower)
            return;

        Flash();

        SfxCmd.Play(
            "res://Zed/sfx/from_killia/" +
            "charged_thunder (2).wav"
        );

        if (Owner.Player?.Character is Character.Zed zed)
        {
            foreach (var target in CombatState.HittableEnemies)
            {
                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "discharge"
                );
            }
        }

        await CreatureCmd.Damage(
            choiceContext,
            CombatState.HittableEnemies,
            Amount,
            ValueProp.Unpowered,
            Owner);
    }
}