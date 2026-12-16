using System;
using System.Collections.Generic;
using System.Reflection;
using ContinuousLoadAmmo.Utils;
using Diz.LanguageExtensions;
using EFT.Builds;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppSystem.Threading.Tasks;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace ContinuousLoadAmmo.Patches;

public class ApplyMagPresetPatch : ModulePatch
{
    public static event Action<MagPreset, List<Magazine>> OnApplyMagPreset;

    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemUiContext).GetMethod(nameof(ItemUiContext.ApplyMagPreset));
    }

    [PatchPrefix]
    protected static bool Prefix(
        MagPreset preset,
        Il2CppSystem.Collections.Generic.IReadOnlyCollection<Magazine> magazines,
        ref Task<Option> __result
    )
    {
        ProfileMagazinePresetStore.UpdateMagPreset(preset);

        if (!CommonUtils.InRaid) return true;

        __result = System.Threading.Tasks.Task.FromResult(new Option()).ToIl2Cpp(); // Task only used by mag presets window, which we disable in-raid
        OnApplyMagPreset?.Invoke(
            preset,
            magazines.ToManagedList()
        );
        return false;
    }
}
