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
using CharacterType = STS2_Vista.STS2_VistaCode.Character.STS2_Vista;

namespace STS2_Vista.STS2_VistaCode.Cards;

[RegisterCard(typeof(STS2_VistaCardPool))]
[RegisterCharacterStarterCard(typeof(CharacterType), 1)]
public sealed class STS2_VistaPlunder : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8m, ValueProp.Move)];

    public STS2_VistaPlunder() : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var attackCommand = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);

        int dealtDamage = attackCommand.Results
            .SelectMany(r => r)
            .Where(r => r.Receiver == cardPlay.Target)
            .Sum(r => r.UnblockedDamage);

        if (dealtDamage > 0)
        {
            await PlayerCmd.GainGold(dealtDamage, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaProfit : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(5)];

    public STS2_VistaProfit() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal amount = DynamicVars.Gold.BaseValue;
        var strength = Owner.Creature.GetPower<StrengthPower>()?.Amount ?? 0;
        var weak = Owner.Creature.GetPower<WeakPower>()?.Amount ?? 0;
        amount += strength;
        if (weak > 0)
        {
            amount = decimal.Floor(amount * 0.75m);
        }

        if (amount > 0)
        {
            await PlayerCmd.GainGold(amount, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBurnGold : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(10), new CardsVar(1), new EnergyVar(1)];

    public STS2_VistaBurnGold() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Gold.UpgradeValueBy(10m);
        DynamicVars.Cards.UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaHeadDown : STS2_VistaCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(3), new BlockVar(4m, ValueProp.Move)];

    public STS2_VistaHeadDown() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainGold(DynamicVars.Gold.IntValue, Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Gold.UpgradeValueBy(1m);
        DynamicVars.Block.UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaGoldenArmor : STS2_VistaCard
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(1m, ValueProp.Move)];

    public STS2_VistaGoldenArmor() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int blockAmount = MerchantEconomy.GoldThresholdValue(Owner, 20, DynamicVars.Block.IntValue);
        if (blockAmount > 0)
        {
            await CreatureCmd.GainBlock(Owner.Creature, blockAmount, DynamicVars.Block.Props, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaWrathOfMoney : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Strength", 1m)];

    public STS2_VistaWrathOfMoney() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int strength = MerchantEconomy.GoldThresholdValue(Owner, 30, DynamicVars["Strength"].IntValue);
        if (strength > 0)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, strength, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaSellBlood : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("HpCost", 5m), new GoldVar(30)];

    public STS2_VistaSellBlood() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int newHp = Math.Max(0, Owner.Creature.CurrentHp - DynamicVars["HpCost"].IntValue);
        await CreatureCmd.SetCurrentHp(Owner.Creature, newHp);
        await PlayerCmd.GainGold(DynamicVars.Gold.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HpCost"].UpgradeValueBy(2m);
        DynamicVars.Gold.UpgradeValueBy(10m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBinding : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(30)];

    public STS2_VistaBinding() : base(3, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainGold(DynamicVars.Gold.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Gold.UpgradeValueBy(10m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaLoan : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2), new GoldVar(40)];

    public STS2_VistaLoan() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1m);
        DynamicVars.Gold.UpgradeValueBy(10m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaHighValueStrike : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(18m, ValueProp.Move), new DynamicVar("BonusPer20Gold", 1m)];

    public STS2_VistaHighValueStrike() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
        {
            return;
        }

        decimal bonus = MerchantEconomy.GoldThresholdValue(Owner, 20, DynamicVars["BonusPer20Gold"].IntValue);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6m);
        DynamicVars["BonusPer20Gold"].UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBuyIn : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(20), new DynamicVar("FreeCount", 1m)];

    public STS2_VistaBuyIn() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        decimal freeCount = DynamicVars["FreeCount"].BaseValue;
        await PowerCmd.Apply<FreeAttackPower>(choiceContext, Owner.Creature, freeCount, Owner.Creature, this);
        await PowerCmd.Apply<FreeSkillPower>(choiceContext, Owner.Creature, freeCount, Owner.Creature, this);
        await PowerCmd.Apply<FreePowerPower>(choiceContext, Owner.Creature, freeCount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["FreeCount"].UpgradeValueBy(1m);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaBuyBack : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(10)];

    public STS2_VistaBuyBack() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!await MerchantEconomy.TrySpendGold(Owner, DynamicVars.Gold.IntValue))
        {
            return;
        }

        var exhaustCards = PileType.Exhaust.GetPile(Owner).Cards.ToList();
        foreach (var card in exhaustCards)
        {
            await CardPileCmd.Add(card, PileType.Discard);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}

[RegisterCard(typeof(STS2_VistaCardPool))]
public sealed class STS2_VistaCleanup : STS2_VistaCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(5)];

    public STS2_VistaCleanup() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var handCards = PileType.Hand.GetPile(Owner).Cards.ToList();
        foreach (var card in handCards)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }

        int gold = handCards.Count * DynamicVars.Gold.IntValue;
        if (gold > 0)
        {
            await PlayerCmd.GainGold(gold, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Gold.UpgradeValueBy(2m);
    }
}
