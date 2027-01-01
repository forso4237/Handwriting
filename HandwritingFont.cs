using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BTD_Mod_Helper;
using Il2CppTMPro;
using MelonLoader.Utils;
using UnityEngine;

namespace Handwriting;

public static class HandwritingFont
{
    private const string Characters =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,!?'\":;-+=/%$()&#*@<>[]_×~^\u2018\u2019\u201C\u201D\u2013\u2014\u00A0";

    private static string? fontPath;
    private static bool failed;

    private static TMP_FontAsset? fontAsset;
    private static Font? legacyFont;
    
    private static readonly Dictionary<int, Material> Materials = new();
    private static readonly HashSet<int> Fallbacks = new();

    private static bool Active => fontPath != null && !failed && Handwriting.UseHandwriting;

    public static void ExtractFontFile()
    {
        var assembly = typeof(HandwritingFont).Assembly;
        var resource = assembly.GetManifestResourceNames().FirstOrDefault(name => name.EndsWith("Handwriting.ttf"));
        if (resource == null)
        {
            ModHelper.Warning<Handwriting>("No Handwriting.ttf in the project, so text is left alone.");
            return;
        }

        var path = Path.Combine(MelonEnvironment.UserDataDirectory, "Handwriting.ttf");
        using (var stream = assembly.GetManifestResourceStream(resource)!)
        using (var file = File.Create(path))
        {
            stream.CopyTo(file);
        }

        fontPath = path;
    }

    public static bool IsHandwriting(TMP_FontAsset? font) =>
        fontAsset != null && font != null && font.GetInstanceID() == fontAsset.GetInstanceID();

    public static void Apply(TMP_Text text)
    {
        if (!Active || text == null) return;

        try
        {
            var oldFont = text.font;
            if (oldFont == null || IsHandwriting(oldFont)) return;

            var oldMaterial = text.fontSharedMaterial;
            if (oldMaterial == null) oldMaterial = oldFont.material;

            var font = GetFont(oldFont);
            if (font == null) return;

            AddFallback(oldFont);
            text.font = font;
            text.fontSharedMaterial = ConvertMaterial(oldMaterial);
        }
        catch (Exception e)
        {
            Fail(e);
        }
    }
    public static void Apply(UnityEngine.UI.Text text)
    {
        if (!Active || text == null) return;

        try
        {
            text.font = GetLegacyFont();
        }
        catch (Exception e)
        {
            Fail(e);
        }
    }

    public static Material ConvertMaterial(Material original)
    {
        if (original == null || fontAsset == null) return original!;

        var atlas = fontAsset.atlasTexture;
        if (!original.HasProperty("_MainTex") || !original.HasProperty("_GradientScale")) return fontAsset.material;

        var currentTexture = original.GetTexture("_MainTex");
        if (currentTexture != null && currentTexture.GetInstanceID() == atlas.GetInstanceID()) return original;

        var id = original.GetInstanceID();
        if (Materials.TryGetValue(id, out var existing) && existing != null) return existing;

        var material = new Material(original)
        {
            name = original.name + " Handwriting",
            hideFlags = HideFlags.HideAndDontSave
        };
        material.SetTexture("_MainTex", atlas);
        material.SetFloat("_TextureWidth", atlas.width);
        material.SetFloat("_TextureHeight", atlas.height);
        material.SetFloat("_GradientScale", fontAsset.atlasPadding + 1);

        return Materials[id] = material;
    }

    public static void AddFallback(TMP_FontAsset original)
    {
        if (fontAsset == null || IsHandwriting(original) || !Fallbacks.Add(original.GetInstanceID())) return;

        fontAsset.fallbackFontAssetTable ??= new Il2CppSystem.Collections.Generic.List<TMP_FontAsset>();
        fontAsset.fallbackFontAssetTable.Add(original);
    }

    private static Font GetLegacyFont()
    {
        if (legacyFont == null)
        {
            legacyFont = new Font(fontPath!) { hideFlags = HideFlags.HideAndDontSave };
        }

        return legacyFont;
    }

    private static TMP_FontAsset? GetFont(TMP_FontAsset original)
    {
        if (fontAsset != null) return fontAsset;

        if (ShaderUtilities.k_ShaderRef_MobileSDF == null)
        {
            ShaderUtilities.k_ShaderRef_MobileSDF = original.material.shader;
        }

        var created = TMP_FontAsset.CreateFontAsset(GetLegacyFont());
        if (created == null) throw new InvalidOperationException("Unity couldn't read Handwriting.ttf");

        created.isMultiAtlasTexturesEnabled = false;

        created.TryAddCharacters(Characters);
        created.atlasPopulationMode = AtlasPopulationMode.Static;
        created.name = "Handwriting";

        created.hideFlags = HideFlags.HideAndDontSave;
        created.material.hideFlags = HideFlags.HideAndDontSave;
        created.atlasTexture.hideFlags = HideFlags.HideAndDontSave;

        ModHelper.Msg<Handwriting>($"Handwriting font ready with {created.characterTable.Count} characters");
        return fontAsset = created;
    }

    public static void Fail(Exception e)
    {
        failed = true;
        ModHelper.Error<Handwriting>("Couldn't apply the handwriting font, turning it off");
        ModHelper.Error<Handwriting>(e);
    }
}
