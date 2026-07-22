using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace STS2_Vista.STS2_VistaCode.Powers;

[RegisterPower]
public sealed class STS2_VistaFutureSellPower : STS2_VistaPower
{
    private readonly List<PendingDamageEntry> _pending = [];
    private bool _isResolving;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || amount <= 0m || _isResolving)
        {
            return amount;
        }

        decimal ratio = Math.Clamp(Amount <= 0 ? 1m : Amount / 100m, 0m, 1m);
        int delayedAmount = (int)decimal.Ceiling(amount * ratio);
        if (delayedAmount > 0)
        {
            _pending.Add(new PendingDamageEntry(2, delayedAmount));
            Flash();
        }

        return 0m;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || _pending.Count == 0)
        {
            return;
        }

        foreach (var entry in _pending)
        {
            entry.RemainingTurns--;
        }

        var toResolve = _pending.Where(e => e.RemainingTurns <= 0).ToList();
        _pending.RemoveAll(e => e.RemainingTurns <= 0);
        if (toResolve.Count == 0)
        {
            return;
        }

        _isResolving = true;
        try
        {
            foreach (var entry in toResolve)
            {
                await CreatureCmd.Damage(
                    choiceContext,
                    Owner,
                    entry.Amount,
                    ValueProp.Unblockable | ValueProp.Unpowered,
                    null,
                    null);
            }
        }
        finally
        {
            _isResolving = false;
        }
    }

    private sealed class PendingDamageEntry(int remainingTurns, int amount)
    {
        public int RemainingTurns { get; set; } = remainingTurns;
        public int Amount { get; } = amount;
    }
}

[RegisterPower]
public sealed class STS2_VistaMadnessPower : STS2_VistaPower
{
    private bool _isTransforming;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_isTransforming || cardPlay.Card is not { IsTransformable: true } card || card.Owner != Owner.Player)
        {
            return;
        }

        if (card.Pile == null || !card.Pile.Type.IsCombatPile())
        {
            return;
        }

        _isTransforming = true;
        try
        {
            Flash();
            await CardCmd.TransformToRandom(card, Owner.Player.RunState.Rng.CombatCardSelection);
        }
        finally
        {
            _isTransforming = false;
        }
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || Owner.Player == null)
        {
            return;
        }

        if (participants.All(p => p != Owner))
        {
            return;
        }

        await PowerCmd.Decrement(this);
    }
}

[RegisterPower]
public sealed class STS2_VistaBreakdownPower : STS2_VistaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.None;

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner)
        {
            return amount * 1.5m;
        }

        return amount;
    }
}

[RegisterPower]
public sealed class STS2_VistaSqrtResistancePower : STS2_VistaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;

    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || amount <= 0m)
        {
            return amount;
        }

        decimal multiplier = Math.Clamp(Amount <= 0 ? 1m : Amount, 0.1m, 2m);
        decimal reduced = (decimal)Math.Sqrt((double)amount) * multiplier;
        return decimal.Max(0m, reduced);
    }
}
