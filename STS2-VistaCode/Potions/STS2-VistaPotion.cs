using STS2_Vista.STS2_VistaCode.Character;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_Vista.STS2_VistaCode.Potions;

/// <summary>
/// 角色药水基类（抽象）。
/// 继承此类创建药水会自动注册到角色药水池。
/// </summary>
[RegisterPotion(typeof(STS2_VistaPotionPool), Inherit = true)]
public abstract class STS2_VistaPotion : ModPotionTemplate;