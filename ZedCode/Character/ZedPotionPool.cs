using BaseLib.Abstracts;
using Zed.ZedCode.Extensions;
using Godot;

namespace Zed.ZedCode.Character;

public class ZedPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Zed.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}