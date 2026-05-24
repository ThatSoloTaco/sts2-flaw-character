using BaseLib.Abstracts;
using Flaw.FlawCode.Extensions;
using Godot;

namespace Flaw.FlawCode.Character;

public class FlawRelicPool : CustomRelicPoolModel
{

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}