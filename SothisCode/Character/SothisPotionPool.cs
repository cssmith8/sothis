using BaseLib.Abstracts;
using Godot;

namespace Sothis.SothisCode.Character;

public class SothisPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Sothis.Color;

    public override string BigEnergyIconPath => Sothis.BigEnergyIconPath;
    public override string TextEnergyIconPath => Sothis.TextEnergyIconPath;
}
