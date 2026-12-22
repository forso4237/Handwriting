using HarmonyLib;
using Il2CppTMPro;
using UnityEngine;

namespace Handwriting.Patches;

/// <summary>
/// Text in menus and UI, whenever it appears
/// </summary>
[HarmonyPatch(typeof(TextMeshProUGUI), nameof(TextMeshProUGUI.OnEnable))]
internal static class TextMeshProUGUI_OnEnable
{
    [HarmonyPostfix]
    internal static void Postfix(TextMeshProUGUI __instance) => HandwritingFont.Apply(__instance);
}

/// <summary>
/// Text placed in the world, like cash popups
/// </summary>
[HarmonyPatch(typeof(TextMeshPro), nameof(TextMeshPro.OnEnable))]
internal static class TextMeshPro_OnEnable
{
    [HarmonyPostfix]
    internal static void Postfix(TextMeshPro __instance) => HandwritingFont.Apply(__instance);
}

/// <summary>
/// Unity's older text component
/// </summary>
[HarmonyPatch(typeof(UnityEngine.UI.Text), nameof(UnityEngine.UI.Text.OnEnable))]
internal static class Text_OnEnable
{
    [HarmonyPostfix]
    internal static void Postfix(UnityEngine.UI.Text __instance) => HandwritingFont.Apply(__instance);
}

/// <summary>
/// The game (or another mod) giving already converted text a new font: keep the handwriting, but take that font's style
/// </summary>
[HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.font), MethodType.Setter)]
internal static class TMP_Text_SetFont
{
    [HarmonyPrefix]
    internal static void Prefix(TMP_Text __instance, ref TMP_FontAsset value, ref Material? __state)
    {
        __state = null;
        if (value == null || HandwritingFont.IsHandwriting(value)) return;

        var current = __instance.font;
        if (!HandwritingFont.IsHandwriting(current)) return;

        HandwritingFont.AddFallback(value);
        __state = value.material;
        value = current;
    }

    [HarmonyPostfix]
    internal static void Postfix(TMP_Text __instance, Material? __state)
    {
        if (__state != null) __instance.fontSharedMaterial = HandwritingFont.ConvertMaterial(__state);
    }
}

/// <summary>
/// The game changing the style of converted text, like the hero name styles
/// </summary>
[HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.fontSharedMaterial), MethodType.Setter)]
internal static class TMP_Text_SetFontSharedMaterial
{
    [HarmonyPrefix]
    internal static void Prefix(TMP_Text __instance, ref Material value)
    {
        if (value != null && HandwritingFont.IsHandwriting(__instance.font))
            value = HandwritingFont.ConvertMaterial(value);
    }
}

[HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.fontMaterial), MethodType.Setter)]
internal static class TMP_Text_SetFontMaterial
{
    [HarmonyPrefix]
    internal static void Prefix(TMP_Text __instance, ref Material value)
    {
        if (value != null && HandwritingFont.IsHandwriting(__instance.font))
            value = HandwritingFont.ConvertMaterial(value);
    }
}
