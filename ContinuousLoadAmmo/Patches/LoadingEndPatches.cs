using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using ContinuousLoadAmmo.Utils;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;

#pragma warning disable VSTHRD003

namespace ContinuousLoadAmmo.Patches;

public class LoadingEndPatches
{
    public static event Action OnLoadingEnd;

    public static void Enable()
    {
        var harmony = new Harmony($"{nameof(ContinuousLoadAmmo)}.{nameof(LoadingEndPatches)})");
        harmony.CreateClassProcessor(typeof(LoadingEndPatches), true).Patch();
        L.Info($"Enabled patch {nameof(LoadingEndPatches)}");
    }

    /// <summary>
    /// Get all methods implementing <see cref="IMagazineLoadingProcess.Start"/> and patch those
    /// </summary>
    private static List<MethodBase> TargetMethods()
    {
        var methods = new List<MethodBase>
        {
            typeof(Player.PlayerInventoryController.LoadMagazineProcess).Method(
                nameof(Player.PlayerInventoryController.LoadMagazineProcess.Start)
            ),
            typeof(Player.PlayerInventoryController.UnloadMagazineProcess).Method(
                nameof(Player.PlayerInventoryController.UnloadMagazineProcess.Start)
            ),
        };

        return methods;
    }

    public static async void Postfix(Il2CppSystem.Threading.Tasks.Task<IResult> __result)
    {
        await __result.AsManaged();
        OnLoadingEnd?.Invoke();
    }
}
