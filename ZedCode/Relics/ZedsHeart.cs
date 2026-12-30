using System;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Mechanics;

namespace Zed.ZedCode.Relics;

public class ZedsHeart : ZedRelic
{
    /*
     * Keep this as one constant so changing the maximum from
     * Level 8 to Level 10 only requires changing this value.
     */
    private const int MaximumSuperReincarnationLevel = 10;

    private int _superReincarnationLevel;
    private bool _wasSuperReincarnationUsed;
    private bool _pendingSuperReincarnationLevel;

    public override RelicRarity Rarity =>
        RelicRarity.Starter;
    
    private bool _isTransformed;

    [SavedProperty]
    public bool IsTransformed
    {
        get => _isTransformed;

        private set
        {
            AssertMutable();
            _isTransformed = value;
        }
    }


    public int MaxSuperReincarnationLevel =>
        MaximumSuperReincarnationLevel;
    
    public override bool ShowCounter => true;

    public override int DisplayAmount =>
        SuperReincarnationLevel;

    public bool IsMaxSuperReincarnationLevel =>
        SuperReincarnationLevel >=
        MaxSuperReincarnationLevel;

    /*
     * At maximum level, Zed's Heart is always treated as active,
     * even if an old used state was restored from a save.
     */
    public override bool IsUsedUp =>
        WasSuperReincarnationUsed &&
        !IsMaxSuperReincarnationLevel;

    public bool CanSuperReincarnate =>
        !IsMaxSuperReincarnationLevel &&
        !WasSuperReincarnationUsed;

    [SavedProperty]
    public int SuperReincarnationLevel
    {
        get => _superReincarnationLevel;

        set
        {
            AssertMutable();

            _superReincarnationLevel = Math.Clamp(
                value,
                0,
                MaxSuperReincarnationLevel
            );

            /*
             * Reaching maximum level makes the relic permanently active.
             */
            if (_superReincarnationLevel >=
                MaxSuperReincarnationLevel)
            {
                _wasSuperReincarnationUsed = false;
            }

            UpdateDisplay();
        }
    }

    [SavedProperty]
    public bool WasSuperReincarnationUsed
    {
        get => _wasSuperReincarnationUsed;

        set
        {
            AssertMutable();

            /*
             * The relic cannot remain disabled at maximum level.
             */
            _wasSuperReincarnationUsed =
                !IsMaxSuperReincarnationLevel &&
                value;

            UpdateDisplay();
        }
    }

    /*
     * This is saved because the player may save and quit after
     * reincarnating but before winning the current combat.
     *
     * The level is awarded only by AfterCombatVictory.
     */
    [SavedProperty]
    public bool PendingSuperReincarnationLevel
    {
        get => _pendingSuperReincarnationLevel;

        set
        {
            AssertMutable();
            _pendingSuperReincarnationLevel = value;
        }
    }

    public void SetSuperReincarnationLevel(
        int level)
    {
        SuperReincarnationLevel = level;
    }

    public async Task GainSuperReincarnationLevel(
        int amount = 1)
    {
        if (amount <= 0)
            return;

        if (IsMaxSuperReincarnationLevel)
            return;

        int previousLevel =
            SuperReincarnationLevel;

        SuperReincarnationLevel += amount;
        
        if (previousLevel < 10 &&
            SuperReincarnationLevel >= 10)
        {
            await CreatureCmd.GainMaxHp(
                Owner.Creature,
                40m
            );
        }
    }
    
    public bool TryUseSuperReincarnation()
    {
        if (!CanSuperReincarnate)
            return false;

        PendingSuperReincarnationLevel = true;

        if (!IsMaxSuperReincarnationLevel)
        {
            WasSuperReincarnationUsed = true;
        }

        Flash();

        return true;
    }

    public void RefreshSuperReincarnation()
    {
        WasSuperReincarnationUsed = false;
    }

    private void UpdateDisplay()
    {
        if (IsMaxSuperReincarnationLevel)
        {
            Status = RelicStatus.Active;
        }
        else
        {
            Status = WasSuperReincarnationUsed
                ? RelicStatus.Disabled
                : RelicStatus.Active;
        }

        InvokeDisplayAmountChanged();
    }

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is RestSiteRoom)
        {
            if (IsMaxSuperReincarnationLevel)
                return;
            
            if (WasSuperReincarnationUsed)
            {
                RefreshSuperReincarnation();
            }
            else
            {
                await GainSuperReincarnationLevel();
            }

            Flash();
        }
    }

    public override async Task AfterCombatVictory(
        CombatRoom room)
    {
        bool wasUnavailableAtVictory =
            WasSuperReincarnationUsed;

        bool gainedLevelFromReincarnation =
            PendingSuperReincarnationLevel;

        if (gainedLevelFromReincarnation)
        {
            await GainSuperReincarnationLevel();

            PendingSuperReincarnationLevel = false;
        }

        bool isCheckpointCombat =
            room.RoomType == RoomType.Elite ||
            room.RoomType == RoomType.Boss;

        if (isCheckpointCombat)
        {
            if (IsMaxSuperReincarnationLevel)
            {
                RefreshSuperReincarnation();
            }
            else if (wasUnavailableAtVictory)
            {
                /*
                 * Zed used Super Reincarnation during this combat,
                 * or it was already unavailable before this combat.
                 *
                 * The pending level was granted above if applicable.
                 * The Elite/Boss checkpoint now refreshes availability.
                 */
                RefreshSuperReincarnation();
            }
            else
            {
                /*
                 * Super Reincarnation remained available throughout
                 * the combat, so the checkpoint grants one level.
                 */
                await GainSuperReincarnationLevel();
            }
        }

        if (gainedLevelFromReincarnation ||
            isCheckpointCombat)
        {
            Flash();
        }

        UpdateDisplay();
    }
    
    public override bool ShouldDieLate(
        Creature creature)
    {
        if (creature != Owner.Creature)
            return true;

        if (IsMaxSuperReincarnationLevel)
            return true;

        if (!CanSuperReincarnate)
            return true;

        return false;
    }

    public override async Task AfterPreventingDeath(
        Creature creature)
    {
        if (!TryUseSuperReincarnation())
            return;
        
        if (!IsMaxSuperReincarnationLevel)
        {
            decimal healAmount =
                Math.Max(
                    1m,
                    creature.MaxHp * 0.5m
                );

            await CreatureCmd.Heal(
                creature,
                healAmount
            );
        }
    }
    
    public override decimal ModifyHandDraw(
        Player player,
        decimal count)
    {
        if (player != Owner)
            return count;

        if (SuperReincarnationLevel < 4)
            return count;

        if (Owner.RunState.CurrentRoom is not CombatRoom room)
            return count;

        if (room.RoomType != RoomType.Elite &&
            room.RoomType != RoomType.Boss)
        {
            return count;
        }

        return count + 1m;
    }
    
    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner)
            return;

        // Apply Strength and Dexterity once per combat.
        if (Owner.PlayerCombatState.TurnNumber == 1)
        {
            int level = SuperReincarnationLevel;

            if (level >= 1)
            {
                decimal dexterityAmount =
                    level >= 6 ? 2m : 1m;

                await PowerCmd.Apply<DexterityPower>(
                    choiceContext,
                    Owner.Creature,
                    dexterityAmount,
                    Owner.Creature,
                    null
                );
            }

            if (level >= 2)
            {
                decimal strengthAmount =
                    level >= 5 ? 2m : 1m;

                await PowerCmd.Apply<StrengthPower>(
                    choiceContext,
                    Owner.Creature,
                    strengthAmount,
                    Owner.Creature,
                    null
                );
            }
            
            if (level >= 10)
            {
                await OverchargeHelper.GainCharge(
                    Owner,
                    choiceContext,
                    3);
            }
            else if (level >= 3)
            {
                await OverchargeHelper.GainCharge(
                    Owner,
                    choiceContext,
                    1);
            }
        
            if (level >= 8 &&
                Owner.RunState.CurrentRoom is CombatRoom combatRoom &&
                (combatRoom.RoomType == RoomType.Elite ||
                 combatRoom.RoomType == RoomType.Boss))
            {
                await PowerCmd.Apply<PlatingPower>(
                    choiceContext,
                    Owner.Creature,
                    6m,
                    Owner.Creature,
                    null);
            }

            if (level >= 1)
                Flash();
        }

        // Permanent transformation at Level 10.
        if (!IsMaxSuperReincarnationLevel)
            return;

        if (IsTransformed)
            return;

        if (Owner.Character is not Character.Zed zed)
            return;

        var ownerCreature = Owner.Creature;

        Flash();
        AudioHelper.PlayRandomTransform();
        zed.PlayAnimation(
            ownerCreature,
            "transform"
        );

        SfxCmd.Play(
            "res://Zed/sfx/from_killia/charge_thunder (1).wav"
        );

        await Task.Delay(800);

        IsTransformed = true;

        zed.PlayAnimation(
            ownerCreature,
            "idle"
        );
    }
    
    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (SuperReincarnationLevel < 9)
            return 1m;

        if (dealer != Owner.Creature)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        var room = Owner.RunState.CurrentRoom;

        if (room == null ||
            (room.RoomType != RoomType.Elite &&
             room.RoomType != RoomType.Boss))
        {
            return 1m;
        }

        return 1.25m;
    }
}