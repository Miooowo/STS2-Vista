using STS2_Vista.STS2_VistaCode.Character;
using STS2_Vista.STS2_VistaCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using CharacterType = STS2_Vista.STS2_VistaCode.Character.STS2_Vista;

namespace STS2_Vista.STS2_VistaCode.Relics;

/// <summary>
/// 模板初始遗物：
/// - 默认作为角色起始遗物
/// - 每回合开始时抽 1 张牌
/// </summary>
[RegisterRelic(typeof(STS2_VistaRelicPool))]
[RegisterCharacterStarterRelic(typeof(CharacterType))]
public sealed class STS2_VistaStarterRelic : ModRelicTemplate
{
    private bool _isCleaningDebuff;

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        IconOutlinePath: "res://icon.svg",
        BigIconPath: "res://icon.svg"
    );

    public override decimal ModifyGoldGained(Player player, decimal amount)
    {
        if (player != Owner || amount <= 0m)
        {
            return amount;
        }

        return amount * 2m;
    }

    public override Task AfterModifyingGoldGained(Player player, decimal amount)
    {
        if (player == Owner && amount > 0m)
        {
            Flash();
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (_isCleaningDebuff)
        {
            return;
        }

        if (Owner?.Creature == null || power.Owner != Owner.Creature || amount <= 0m)
        {
            return;
        }

        if (power.TypeForCurrentAmount != PowerType.Debuff)
        {
            return;
        }

        int stackToClean = Math.Min(power.Amount, Owner.Gold);
        if (stackToClean <= 0)
        {
            return;
        }

        _isCleaningDebuff = true;
        try
        {
            int spent = await MerchantEconomy.SpendUpTo(Owner, stackToClean);
            if (spent > 0)
            {
                Flash();
                await PowerCmd.ModifyAmount(choiceContext, power, -spent, Owner.Creature, cardSource, silent: true);
            }
        }
        finally
        {
            _isCleaningDebuff = false;
        }
    }
}
