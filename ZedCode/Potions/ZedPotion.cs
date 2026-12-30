using BaseLib.Abstracts;
using BaseLib.Utils;
using Zed.ZedCode.Character;

namespace Zed.ZedCode.Potions;

[Pool(typeof(ZedPotionPool))]
public abstract class ZedPotion : CustomPotionModel;