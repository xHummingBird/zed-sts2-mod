using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using Zed.ZedCode.Cards.Common;
using Zed.ZedCode.Cards.Rare;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Relics;

public abstract class OverchargeRelicBase : ZedRelic
{
    private bool _isActivating;
    private int _overchargeProgress;

    public override RelicRarity Rarity =>
        RelicRarity.Starter;

    public override bool ShowCounter =>
        CombatManager.Instance.IsInProgress;

    protected virtual int AttacksRequired =>
        3;
    
    private int _dischargesThisTurn;
    private int _dischargesThisCombat;
    
    public int DischargesThisTurn
    {
        get => _dischargesThisTurn;
        private set
        {
            AssertMutable();
            _dischargesThisTurn = value;
        }
    }

    public int DischargesThisCombat
    {
        get => _dischargesThisCombat;
        private set
        {
            AssertMutable();
            _dischargesThisCombat = value;
        }
    }


    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(
            AttacksRequired)
    ];

    public override int DisplayAmount =>
        CurrentCharge;

    public int CurrentCharge =>
        GetOverchargeAmountForUI();

    public int MaximumCharge =>
        DynamicVars.Cards.IntValue;

    public bool IsOvercharged =>
        Owner.Creature
            .HasPower<OverchargePower>();
    
    public void RecordDischarge()
    {
        AssertMutable();

        _dischargesThisTurn++;
        _dischargesThisCombat++;
    }

    private bool IsActivating
    {
        get => _isActivating;

        set
        {
            AssertMutable();

            _isActivating = value;

            UpdateDisplay();
        }
    }

    private int OverchargeProgress
    {
        get => _overchargeProgress;

        set
        {
            AssertMutable();

            _overchargeProgress =
                Math.Clamp(
                    value,
                    0,
                    MaximumCharge);

            UpdateDisplay();
        }
    }

    // =====================================================================
    // RELIC LOOKUP
    // =====================================================================

    public static OverchargeRelicBase? GetForPlayer(
        Player player)
    {
        return player.Relics
            .OfType<OverchargeRelicBase>()
            .FirstOrDefault();
    }

    public static int GetCurrentCharge(
        Player player)
    {
        return GetForPlayer(player)?
            .CurrentCharge ?? 0;
    }

    public static bool IsPlayerOvercharged(
        Player player)
    {
        return GetForPlayer(player)?
            .IsOvercharged ?? false;
    }

    // =====================================================================
    // GAIN CHARGE
    // =====================================================================

    public async Task GainOvercharge(
        PlayerChoiceContext? choiceContext,
        int amount = 1,
        CardModel? cardSource = null)
    {
        if (amount <= 0)
            return;

        if (Owner.Creature.HasPower<NoChargePower>())
            return;

        OverchargePower? overcharge =
            Owner.Creature
                .GetPower<OverchargePower>();

        if (overcharge != null)
        {
            bool canRefillOvercharge =
                cardSource is Overclock ||
                cardSource is PolarOpposite;

            if (!canRefillOvercharge)
                return;

            int missingCharge =
                Math.Max(
                    0,
                    MaximumCharge -
                    (int)overcharge.Amount);

            int chargeToGain =
                Math.Min(
                    amount,
                    missingCharge);

            if (chargeToGain <= 0)
            {
                UpdateDisplay();
                return;
            }

            await PowerCmd.ModifyAmount(
                choiceContext,
                overcharge,
                chargeToGain,
                Owner.Creature,
                cardSource);

            UpdateDisplay();

            return;
        }

        OverchargeProgress =
            Math.Min(
                OverchargeProgress + amount,
                MaximumCharge);

        if (OverchargeProgress < MaximumCharge)
            return;

        await FullyOvercharge(
            choiceContext,
            cardSource);
    }

    public static async Task GainOvercharge(
        PlayerChoiceContext? choiceContext,
        Player player,
        int amount = 1,
        CardModel? cardSource = null)
    {
        OverchargeRelicBase? relic =
            GetForPlayer(player);
        
        if (relic == null)
            return;

        await relic.GainOvercharge(
            choiceContext,
            amount,
            cardSource);
    }

    public async Task FullyOvercharge(
        PlayerChoiceContext? choiceContext,
        CardModel? cardSource = null)
    {
        if (IsOvercharged)
        {
            UpdateDisplay();

            return;
        }

        /*
         * Reset stored Charge before applying OverchargePower.
         *
         * While Overcharged, CurrentCharge and the UI read the remaining
         * Charge directly from OverchargePower.Amount.
         */
        OverchargeProgress = 0;

        await PowerCmd.Apply<OverchargePower>(
            choiceContext,
            Owner.Creature,
            MaximumCharge,
            Owner.Creature,
            cardSource);

        TaskHelper.RunSafely(
            DoActivateVisuals());

        UpdateDisplay();
    }

    // =====================================================================
    // CONSUME CHARGE
    // =====================================================================

    public async Task<int> ConsumeCharge(
        PlayerChoiceContext? choiceContext,
        int amount)
    {
        if (amount <= 0)
            return 0;

        OverchargePower? overcharge =
            Owner.Creature
                .GetPower<OverchargePower>();

        /*
         * While Overcharged, Charge is stored in
         * OverchargePower.Amount.
         */
        if (overcharge != null)
        {
            int available =
                Math.Max(
                    0,
                    (int)overcharge.Amount);

            int consumed =
                Math.Min(
                    amount,
                    available);

            if (consumed <= 0)
                return 0;

            await PowerCmd.ModifyAmount(
                choiceContext,
                overcharge,
                -consumed,
                null,
                null);

            UpdateDisplay();

            return consumed;
        }

        /*
         * Before Overcharge, Charge is stored in
         * OverchargeProgress.
         */
        int progressConsumed =
            Math.Min(
                amount,
                OverchargeProgress);

        if (progressConsumed <= 0)
            return 0;

        OverchargeProgress -=
            progressConsumed;

        UpdateDisplay();

        return progressConsumed;
    }

    public static async Task<int> ConsumeCharge(
        PlayerChoiceContext? choiceContext,
        Player player,
        int amount)
    {
        OverchargeRelicBase? relic =
            GetForPlayer(player);

        if (relic == null)
            return 0;

        return await relic.ConsumeCharge(
            choiceContext,
            amount);
    }

    public async Task<int> ConsumeAllCharge(
        PlayerChoiceContext? choiceContext)
    {
        int amount =
            CurrentCharge;

        if (amount <= 0)
            return 0;

        return await ConsumeCharge(
            choiceContext,
            amount);
    }

    public static async Task<int> ConsumeAllCharge(
        PlayerChoiceContext? choiceContext,
        Player player)
    {
        OverchargeRelicBase? relic =
            GetForPlayer(player);

        if (relic == null)
            return 0;

        return await relic.ConsumeAllCharge(
            choiceContext);
    }

    // =====================================================================
    // ATTACK DISCHARGE CONSUMPTION
    // =====================================================================

    public async Task DischargeOvercharge(
        PlayerChoiceContext? choiceContext)
    {
        await ConsumeCharge(
            choiceContext,
            1);
    }

    // =====================================================================
    // DISPLAY
    // =====================================================================

    public int GetOverchargeAmountForUI()
    {
        OverchargePower? overcharge =
            Owner.Creature
                .GetPower<OverchargePower>();

        if (overcharge != null)
        {
            return Math.Clamp(
                (int)overcharge.Amount,
                0,
                MaximumCharge);
        }

        return Math.Clamp(
            OverchargeProgress,
            0,
            MaximumCharge);
    }

    public bool IsOverchargedForUI()
    {
        return IsOvercharged;
    }

    private void UpdateDisplay()
    {
        int amount =
            CurrentCharge;

        if (IsActivating ||
            IsOvercharged)
        {
            Status =
                RelicStatus.Active;
        }
        else
        {
            Status =
                amount == MaximumCharge - 1
                    ? RelicStatus.Active
                    : RelicStatus.Normal;
        }

        InvokeDisplayAmountChanged();
    }

    private async Task DoActivateVisuals()
    {
        IsActivating = true;

        Flash();

        await Cmd.Wait(
            1f);

        IsActivating = false;
    }
    
    public override Task AfterRoomEntered(
        AbstractRoom room)
    {
        if (!room.RoomType.IsCombatRoom() &&
            room.RoomType != RoomType.Event)
        {
            return Task.CompletedTask;
        }

        if (Owner.Character is not Character.Zed zed)
            return Task.CompletedTask;

        if (!LocalContext.IsMe(Owner.Creature))
            return Task.CompletedTask;

        zed.PlayAnimation(
            Owner.Creature,
            "idle");

        return Task.CompletedTask;
    }

    // =====================================================================
    // CARD PLAY
    // =====================================================================

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!IsValidAttack(cardPlay))
            return;

        bool hadOvercharge =
            IsOvercharged;

        /*
         * Polar Opposite gains 3 Charge instead of the
         * normal 1 Charge gained by an Attack.
         */
        if (cardPlay.Card is PolarOpposite)
        {
            await GainOvercharge(
                choiceContext,
                3,
                cardPlay.Card);

            return;
        }

        if (hadOvercharge)
        {
            bool shouldConsumeCharge =
                cardPlay.Card is not VortexSlash &&
                !Owner.Creature.HasPower<OverclockPower>();

            if (shouldConsumeCharge)
            {
                await DischargeOvercharge(
                    choiceContext);
            }

            return;
        }

        await GainOvercharge(
            choiceContext,
            1,
            cardPlay.Card);
    }

    private bool IsValidAttack(
        CardPlay cardPlay)
    {
        return
            cardPlay.Card.Owner == Owner &&
            CombatManager.Instance.IsInProgress &&
            cardPlay.Card.Type == CardType.Attack;
    }

    // =====================================================================
    // COMBAT LIFECYCLE
    // =====================================================================

    public override Task BeforeCombatStart()
    {
        Creature? creature =
            Owner?.Creature;

        var room =
            Owner.RunState.CurrentRoom;

        if (Owner.GetRelic<ZedsHeart>() == null)
        {
            RelicCmd.Obtain<ZedsHeart>(
                Owner);
        }
        
        DischargesThisTurn = 0;
        DischargesThisCombat = 0;

        if (room == null ||
            !room.RoomType.IsCombatRoom())
        {
            return Task.CompletedTask;
        }
        
        if (Owner.Character is Character.Zed zed &&
            creature != null)
        {
            zed.PlayAnimation(
                creature,
                "idle");
        }
        
        if (!LocalContext.IsMe(creature))
            return Task.CompletedTask;

        BattleTheme.Play(
            RunManager.Instance
                .NetService
                .NetId,
            Owner.RunState.CurrentActIndex + 1,
            room.RoomType);

        IsActivating = false;
        OverchargeProgress = 0;
        Status = RelicStatus.Normal;

        return Task.CompletedTask;
    }

    public override async Task AfterCombatVictory(
        CombatRoom room)
    {
        Creature? creature =
            Owner?.Creature;

        if (creature == null)
            return;

        /*
         * Only the client controlling Zed runs local
         * audio and visual behavior.
         */
        if (!LocalContext.IsMe(creature))
            return;

        bool isBoss =
            room.RoomType ==
            RoomType.Boss;

        BattleTheme.PlayVictoryFanfare(
            RunManager.Instance
                .NetService
                .NetId,
            isBoss);

        await Task.CompletedTask;
    }
    
    public override Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(
                Owner.Creature))
        {
            DischargesThisTurn = 0;
        }

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(
        CombatRoom _)
    {
        Status = RelicStatus.Normal;
        IsActivating = false;
        OverchargeProgress = 0;

        DischargesThisTurn = 0;
        DischargesThisCombat = 0;

        return Task.CompletedTask;
    }
}