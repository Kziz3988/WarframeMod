using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization.Formatters;
using SmartFormat.Core.Extensions;
using SmartFormat.Core.Formatting;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(EnergyIconsFormatter))]
public static class EnergyIconsFormatterPatch
{
    private static readonly MethodInfo? WasJustUpgradedSetter =
        typeof(DynamicVar).GetProperty(nameof(DynamicVar.WasJustUpgraded),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.SetMethod;

    [HarmonyPrefix]
    [HarmonyPatch(nameof(EnergyIconsFormatter.TryEvaluateFormat), [typeof(IFormattingInfo)])]
    private static void TryEvaluateFormatPrefix(IFormattingInfo formattingInfo)
    {
        if (formattingInfo is not FormattingInfo info)
        {
            return;
        }
        if (info.CurrentValue is EnergyVar or CalculatedVar or decimal or int or string)
        {
            return;
        }
        if (info.CurrentValue is not DynamicVar dynamicVar)
        {
            return;
        }

        EnergyVar substitute = new EnergyVar(dynamicVar.Name, 0);
        substitute.BaseValue = dynamicVar.BaseValue;
        substitute.PreviewValue = dynamicVar.PreviewValue;
        substitute.EnchantedValue = dynamicVar.EnchantedValue;
        if (dynamicVar.WasJustUpgraded)
        {
            WasJustUpgradedSetter?.Invoke(substitute, [true]);
        }
        info.CurrentValue = substitute;
    }
}
