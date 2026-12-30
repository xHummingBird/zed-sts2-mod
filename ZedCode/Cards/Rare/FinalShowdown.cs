using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Rare;

public class FinalShowdown() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<FinalShowdownPower>(
            1m)
    ];

    private bool IsEliteOrBoss =>
        Owner.RunState.CurrentRoom?.RoomType is
            RoomType.Elite or RoomType.Boss;

    protected override bool ShouldGlowGoldInternal =>
        IsEliteOrBoss;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (IsEliteOrBoss)
        {
            await PowerCmd.Apply<DoubleDamagePower>(
                choiceContext,
                Owner.Creature,
                2m,
                Owner.Creature,
                this);

            return;
        }

        await PowerCmd.Apply<FinalShowdownPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["FinalShowdownPower"]
                .BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(
            -1);
    }
}