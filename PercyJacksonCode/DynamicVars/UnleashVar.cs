using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace PercyJackson.PercyJacksonCode.DynamicVars;

public class UnleashVar : DynamicVar
{
    public const string Key = "UnleashX";

    public UnleashVar(decimal unleashCount) : base(Key, unleashCount)
    {
        this.WithTooltip();
    }
}