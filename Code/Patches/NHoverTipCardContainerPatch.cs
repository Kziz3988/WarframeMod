using System.Collections.Generic;
using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.HoverTips;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(NHoverTipCardContainer))]
public static class NHoverTipCardContainerPatch
{
    private const float Padding = 4f;
    private const float VerticalMargin = 50f;

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NHoverTipCardContainer.LayoutResizeAndReposition),
    [typeof(Vector2), typeof(HoverTipAlignment)])]
    private static bool LayoutResizeAndRepositionPatch(NHoverTipCardContainer __instance, Vector2 globalStartLocation, HoverTipAlignment alignment)
    {
        NGame? game = NGame.Instance;
        if (game == null)
        {
            return true;
        }

        List<Control> tips = __instance.GetChildren().OfType<Control>().ToList();
        float maxColumnHeight = game.GetViewportRect().Size.Y - VerticalMargin;
        if (maxColumnHeight <= Padding)
        {
            return true;
        }

        float columnWidth = tips.Count > 0 ? tips.Max(t => t.Size.X) : 0f;

        List<List<Control>> columns = [];
        List<Control> currentColumn = [];
        float currentHeight = 0f;
        foreach (Control tip in tips)
        {
            float step = tip.Size.Y + Padding;
            if (currentColumn.Count > 0 && currentHeight + step > maxColumnHeight)
            {
                columns.Add(currentColumn);
                currentColumn = [];
                currentHeight = 0f;
            }
            currentColumn.Add(tip);
            currentHeight += step;
        }
        if (currentColumn.Count > 0)
        {
            columns.Add(currentColumn);
        }

        float totalWidth = columns.Count > 0 ? columns.Count * columnWidth + (columns.Count - 1) * Padding : 0f;
        float totalHeight = columns.Count > 0 ? columns.Max(c => c.Sum(t => t.Size.Y + Padding)) : 0f;
        Vector2 size = new Vector2(totalWidth, totalHeight);

        for (int col = 0; col < columns.Count; col++)
        {
            float x = alignment == HoverTipAlignment.Left ? (columns.Count - 1 - col) * (columnWidth + Padding) : col * (columnWidth + Padding);
            float y = 0f;
            foreach (Control tip in columns[col])
            {
                tip.Position = new Vector2(x, y);
                y += tip.Size.Y + Padding;
            }
        }

        __instance.GlobalPosition = alignment == HoverTipAlignment.Left ? globalStartLocation + Vector2.Left * size.X : globalStartLocation;
        __instance.Size = size;
        return false;
    }
}
