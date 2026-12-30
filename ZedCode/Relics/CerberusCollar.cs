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
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Relics;

public sealed class CerberusCollar : ZedRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromPower<VigorPower>()
    ];

    public override async Task BeforeCombatStart()
    {
        var heart = Owner.GetRelic<ZedsHeart>();

        if (heart == null)
            return;

        int level = heart.SuperReincarnationLevel;

        if (level <= 0)
            return;

        Flash();

        await CreatureCmd.GainBlock(
            Owner.Creature,
            level,
            ValueProp.Unpowered,
            null
        );
    }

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

        var heart = Owner.GetRelic<ZedsHeart>();

        if (heart == null)
            return;

        int level = heart.SuperReincarnationLevel;

        if (level <= 0)
            return;

        if (Owner.RunState.CurrentRoom is not CombatRoom room)
            return;

        if (room.RoomType != RoomType.Elite &&
            room.RoomType != RoomType.Boss)
        {
            return;
        }

        Flash();

        await PowerCmd.Apply<VigorPower>(
            choiceContext,
            Owner.Creature,
            level,
            Owner.Creature,
            null
        );
    }
}