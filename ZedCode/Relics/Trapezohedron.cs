using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace Zed.ZedCode.Relics;

public sealed class Trapezohedron : ZedRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>()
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

        decimal amount = 1m;

        if (Owner.RunState.CurrentRoom is CombatRoom room &&
            (room.RoomType == RoomType.Elite ||
             room.RoomType == RoomType.Boss))
        {
            amount = 2m;
        }

        Flash();

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            null
        );

        await PowerCmd.Apply<DexterityPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            null
        );
    }
}