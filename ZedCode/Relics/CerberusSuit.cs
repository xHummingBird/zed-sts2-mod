using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Zed.ZedCode.Relics;

public sealed class CerberusSuit : ZedRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2)
    ];

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature))
            return;

        if (Owner.PlayerCombatState.TurnNumber > 1)
            return;

        Flash();

        List<CardModel> source =
            PileType.Draw
                .GetPile(Owner)
                .Cards
                .Where(c =>
                    !c.EnergyCost.CostsX &&
                    c.EnergyCost.GetWithModifiers(
                        CostModifiers.Local) == 0)
                .ToList();

        IEnumerable<CardModel> cards =
            source
                .Where(c =>
                    !c.Keywords.Contains(
                        CardKeyword.Innate))
                .ToList()
                .StableShuffle(
                    Owner.RunState.Rng.CombatCardSelection)
                .Concat(
                    source
                        .Where(c =>
                            c.Keywords.Contains(
                                CardKeyword.Innate))
                        .ToList()
                        .StableShuffle(
                            Owner.RunState.Rng.CombatCardSelection))
                .Take(
                    DynamicVars.Cards.IntValue);

        await CardPileCmd.Add(
            cards,
            PileType.Hand
        );
    }
}