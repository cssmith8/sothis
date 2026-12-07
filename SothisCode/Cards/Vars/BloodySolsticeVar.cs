using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Sothis.SothisCode.Cards.Vars;

public class BloodySolsticeVar : DynamicVar
{
    public const string Key = "BloodySolstice";

    public BloodySolsticeVar(decimal baseValue) : base(Key, baseValue)
    {
        this.WithTooltip();
    }
}