using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Vista.STS2_VistaCode.Character;
using STS2_Vista.STS2_VistaCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;

namespace STS2_Vista.STS2_VistaCode.Cards;

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaSharedProfit : STS2_VistaCard
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ratio", 0.5m)];

    public STS2_VistaSharedProfit() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        int grant = (int)decimal.Floor(Owner.Gold * DynamicVars["Ratio"].BaseValue);
        if (grant <= 0)
        {
            return;
        }

        var teammates = CombatState.GetTeammatesOf(Owner.Creature)
            .Where(c => c != null && c.IsAlive && c.IsPlayer && c.Player != null && c != Owner.Creature);
        foreach (var teammate in teammates)
        {
            await PlayerCmd.GainGold(grant, teammate.Player!);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Ratio"].UpgradeValueBy(0.2m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaGetToWork : STS2_VistaCard
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(20), new DynamicVar("Strength", 2m)];

    public STS2_VistaGetToWork() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AllAllies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        var teammates = CombatState.GetTeammatesOf(Owner.Creature)
            .Where(c => c != null && c.IsAlive && c.IsPlayer && c != Owner.Creature);
        foreach (var teammate in teammates)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, teammate, DynamicVars["Strength"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaRepairSupport : STS2_VistaCard
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(10), new DynamicVar("Focus", 2m)];

    public STS2_VistaRepairSupport() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        var teammates = CombatState.GetTeammatesOf(Owner.Creature)
            .Where(c => c != null && c.IsAlive && c.IsPlayer && c != Owner.Creature);
        foreach (var teammate in teammates)
        {
            await PowerCmd.Apply<FocusPower>(choiceContext, teammate, DynamicVars["Focus"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars["Focus"].UpgradeValueBy(1m);
        DynamicVars.Gold.UpgradeValueBy(5m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaEnrageTrade : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Strength", 3m), new GoldVar(20)];

    public STS2_VistaEnrageTrade() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, DynamicVars["Strength"].BaseValue, Owner.Creature, this);
        await PlayerCmd.GainGold(DynamicVars.Gold.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(-1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaResetDeal : STS2_VistaCard
{
    public STS2_VistaResetDeal() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var powers = cardPlay.Target.Powers.ToList();
        foreach (var power in powers)
        {
            await PowerCmd.Remove(power);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaWeirdStrike : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9m, ValueProp.Move)];

    public STS2_VistaWeirdStrike() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        int amount = DynamicVars.Damage.IntValue;
        var options = new Func<Task>[]
        {
            () => PowerCmd.Apply<PoisonPower>(choiceContext, cardPlay.Target, amount, Owner.Creature, this),
            () => PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, amount, Owner.Creature, this),
            () => PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, amount, Owner.Creature, this),
            () => PowerCmd.Apply<DoomPower>(choiceContext, cardPlay.Target, amount, Owner.Creature, this),
            () => PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, -amount, Owner.Creature, this),
            () => PowerCmd.Apply<DexterityPower>(choiceContext, cardPlay.Target, -amount, Owner.Creature, this)
        };
        var effect = Owner.RunState.Rng.CombatCardSelection.NextItem(options);
        if (effect != null)
        {
            await effect();
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaStatusTwist : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8m, ValueProp.Move)];

    public STS2_VistaStatusTwist() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        int extraHits = MerchantEconomy.CountPowers(cardPlay.Target);
        if (IsUpgraded)
        {
            extraHits += MerchantEconomy.CountPowers(Owner.Creature);
        }

        int hitCount = 1 + Math.Max(0, extraHits);
        for (int i = 0; i < hitCount; i++)
        {
            if (!cardPlay.Target.IsAlive)
            {
                break;
            }

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaMutualDoom : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Doom", 6m), new DynamicVar("EnemyBonusDoom", 0m)];

    public STS2_VistaMutualDoom() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<DoomPower>(choiceContext, Owner.Creature, DynamicVars["Doom"].BaseValue, Owner.Creature, this);

        decimal enemyDoom = DynamicVars["Doom"].BaseValue + DynamicVars["EnemyBonusDoom"].BaseValue;
        await PowerCmd.Apply<DoomPower>(choiceContext, cardPlay.Target, enemyDoom, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["EnemyBonusDoom"].UpgradeValueBy(6m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaPollutedPotion : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("StatusCount", 2m)];

    public STS2_VistaPollutedPotion() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        foreach (var creature in CombatState.Creatures.Where(c => c != null && c.IsAlive))
        {
            for (int i = 0; i < DynamicVars["StatusCount"].IntValue; i++)
            {
                var options = new Func<Task>[]
                {
                    () => PowerCmd.Apply<WeakPower>(choiceContext, creature, 1m, Owner.Creature, this),
                    () => PowerCmd.Apply<VulnerablePower>(choiceContext, creature, 1m, Owner.Creature, this),
                    () => PowerCmd.Apply<PoisonPower>(choiceContext, creature, 2m, Owner.Creature, this),
                    () => PowerCmd.Apply<FrailPower>(choiceContext, creature, 1m, Owner.Creature, this),
                    () => PowerCmd.Apply<DoomPower>(choiceContext, creature, 2m, Owner.Creature, this)
                };
                var effect = Owner.RunState.Rng.CombatCardSelection.NextItem(options);
                if (effect != null)
                {
                    await effect();
                }
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBusinessZone : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Poison", 2m)];

    public STS2_VistaBusinessZone() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        int poisonAmount = MerchantEconomy.GoldThresholdValue(Owner, 30, DynamicVars["Poison"].IntValue);
        if (poisonAmount > 0)
        {
            await PowerCmd.Apply<PoisonPower>(choiceContext, cardPlay.Target, poisonAmount, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Poison"].UpgradeValueBy(1m);
    }
}
