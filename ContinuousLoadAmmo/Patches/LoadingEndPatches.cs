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
    /// <summary>
    /// Raised when a load/unload process finishes, with the inventory controller that owns the process.
    /// Bots run the same processes, so listeners compare it against their own controller.
    /// </summary>
    public static event Action<InventoryController> OnLoadingEnd;

    public static void Enable()
    {
        var harmony = new Harmony($"{nameof(ContinuousLoadAmmo)}.{nameof(LoadingEndPatches)})");
        harmony.CreateClassProcessor(typeof(LoadPatch), true).Patch();
        harmony.CreateClassProcessor(typeof(UnloadPatch), true).Patch();
        L.Info($"Enabled patch {nameof(LoadingEndPatches)}");
    }

    // One class per process type, __instance needs the declaring type of the target
    private static class LoadPatch
    {
        private static MethodBase TargetMethod() =>
            typeof(Player.PlayerInventoryController.LoadMagazineProcess).Method(
                nameof(Player.PlayerInventoryController.LoadMagazineProcess.Start)
            );

        public static void Postfix(
            Player.PlayerInventoryController.LoadMagazineProcess __instance,
            Il2CppSystem.Threading.Tasks.Task<IResult> __result
        ) => NotifyWhenDone(__instance._inventoryController, __result);
    }

    private static class UnloadPatch
    {
        private static MethodBase TargetMethod() =>
            typeof(Player.PlayerInventoryController.UnloadMagazineProcess).Method(
                nameof(Player.PlayerInventoryController.UnloadMagazineProcess.Start)
            );

        public static void Postfix(
            Player.PlayerInventoryController.UnloadMagazineProcess __instance,
            Il2CppSystem.Threading.Tasks.Task<IResult> __result
        ) => NotifyWhenDone(__instance._inventoryController, __result);
    }

    // The owner is read before the await, while the process is still current.
    private static async void NotifyWhenDone(InventoryController owner, Il2CppSystem.Threading.Tasks.Task<IResult> result)
    {
        await result.AsManaged();
        OnLoadingEnd?.Invoke(owner);
    }
}
