using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class DefyDeath() : ZedCard(
    1,
    CardType.Power,
    CardRarity.Uncommon,
    TargetType.Self)
{
    private const string AdditionalDexterity =
        "AdditionalDexterity";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<DexterityPower>(
            2m),

        new DynamicVar(
            AdditionalDexterity,
            1m)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.CurrentHp * 2 <
        Owner.Creature.MaxHp;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<DexterityPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DexterityPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars.Dexterity.BaseValue,
            Owner.Creature,
            this);

        if (Owner.Creature.CurrentHp * 2 >=
            Owner.Creature.MaxHp)
        {
            return;
        }

        await PowerCmd.Apply<DexterityPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[AdditionalDexterity].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[AdditionalDexterity]
            .UpgradeValueBy(
                1m);
    }
}