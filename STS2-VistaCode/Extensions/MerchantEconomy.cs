using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;

namespace STS2_Vista.STS2_VistaCode.Extensions;

public static class MerchantEconomy
{
    public static async Task<bool> TrySpendGold(Player player, int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (player.Gold < amount)
        {
            return false;
        }

        await PlayerCmd.LoseGold(amount, player, GoldLossType.Spent);
        return true;
    }

    public static async Task<int> SpendUpTo(Player player, int amount)
    {
        if (amount <= 0 || player.Gold <= 0)
        {
            return 0;
        }

        int spent = Math.Min(player.Gold, amount);
        await PlayerCmd.LoseGold(spent, player, GoldLossType.Spent);
        return spent;
    }

    public static int GoldThresholdValue(Player player, int threshold, int perThreshold)
    {
        if (threshold <= 0 || perThreshold <= 0)
        {
            return 0;
        }

        return (player.Gold / threshold) * perThreshold;
    }

    public static int CountPowers(Creature creature)
    {
        return creature.Powers?.Count ?? 0;
    }
}
