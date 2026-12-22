global using BTD_Mod_Helper.Extensions;
using MelonLoader;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.ModOptions;
using Handwriting;

[assembly: MelonInfo(typeof(Handwriting.Handwriting), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace Handwriting;

public class Handwriting : BloonsTD6Mod
{
    public static readonly ModSettingBool UseHandwriting = new(true)
    {
        displayName = "Use Handwriting",
        description = "Replaces the game's fonts with the handwriting font.",
        requiresRestart = true
    };

    public override void OnApplicationStart()
    {
        HandwritingFont.ExtractFontFile();
    }
}
