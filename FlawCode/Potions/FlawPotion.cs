using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;

namespace Flaw.FlawCode.Potions;

[Pool(typeof(FlawPotionPool))]
public abstract class FlawPotion : CustomPotionModel;