using BaseLib.Abstracts;
using Godot;

namespace Sothis.SothisCode.Character;

public class SothisRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => Sothis.Color;

    public override string BigEnergyIconPath => Sothis.BigEnergyIconPath;
    public override string TextEnergyIconPath => Sothis.TextEnergyIconPath;
}
