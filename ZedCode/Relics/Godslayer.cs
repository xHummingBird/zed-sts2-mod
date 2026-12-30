using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Relics;

public sealed class Godslayer : ZedRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Rare;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature)
            return 1m;

        if (target == null ||
            !target.HasPower<StaticPower>())
        {
            return 1m;
        }

        if (!props.IsPoweredAttack())
            return 1m;

        return 1.25m;
    }
}