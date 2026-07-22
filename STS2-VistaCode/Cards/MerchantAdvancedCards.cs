using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Vista.STS2_VistaCode.Character;
using STS2_Vista.STS2_VistaCode.Extensions;
using STS2_Vista.STS2_VistaCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace STS2_Vista.STS2_VistaCode.Cards;

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaSellFuture : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DelayRatio", 1m)];

    public STS2_VistaSellFuture() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<STS2_VistaFutureSellPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DelayRatio"].BaseValue * 100m,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["DelayRatio"].UpgradeValueBy(-0.3m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaOtherworldResistance : STS2_VistaCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(80), new DynamicVar("SqrtMultiplier", 1m)];

    public STS2_VistaOtherworldResistance() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        await PowerCmd.Apply<STS2_VistaSqrtResistancePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SqrtMultiplier"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Gold.UpgradeValueBy(20m);
        DynamicVars["SqrtMultiplier"].UpgradeValueBy(-0.25m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBuildRoute : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(0)];

    public STS2_VistaBuildRoute() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (DynamicVars.Gold.IntValue > 0 && !await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        // 暂无可安全调用的改路命令时，先用随机“前景收益”替代。
        int roll = Owner.RunState.Rng.CombatCardSelection.NextInt(3);
        switch (roll)
        {
            case 0:
                await CardPileCmd.Draw(choiceContext, 2, Owner);
                break;
            case 1:
                await PlayerCmd.GainGold(30, Owner);
                break;
            default:
                await CreatureCmd.Heal(Owner.Creature, 10m);
                break;
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Gold.UpgradeValueBy(20m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaMadness : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Turns", 1m)];

    public STS2_VistaMadness() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<STS2_VistaMadnessPower>(choiceContext, Owner.Creature, DynamicVars["Turns"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBreakdown : STS2_VistaCard
{
    public STS2_VistaBreakdown() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<STS2_VistaBreakdownPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaCalmDown : STS2_VistaCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8m, ValueProp.Move), new DynamicVar("Weak", 2m)];

    public STS2_VistaCalmDown() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<WeakPower>(choiceContext, Owner.Creature, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        await PowerCmd.Remove<STS2_VistaBreakdownPower>(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Weak"].UpgradeValueBy(-1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaAllIn : STS2_VistaCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(0m, ValueProp.Move)];

    public STS2_VistaAllIn() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        int gold = Owner.Gold;
        if (gold <= 0)
        {
            return;
        }

        await MerchantEconomy.SpendUpTo(Owner, gold);
        await DamageCmd.Attack(gold)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
