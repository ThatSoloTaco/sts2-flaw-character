using BaseLib.Abstracts;
using Flaw.FlawCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace Flaw.FlawCode.Character;

public class FlawPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => StsColors.aqua;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}