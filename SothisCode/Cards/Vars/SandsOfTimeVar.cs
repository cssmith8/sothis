using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Sothis.SothisCode.Cards.Vars;

public class SandsOfTimeVar : DynamicVar
{
    public const string Key = "SandsOfTime";

    public SandsOfTimeVar(decimal baseValue) : base(Key, baseValue)
    {
        this.WithTooltip();
    }
}