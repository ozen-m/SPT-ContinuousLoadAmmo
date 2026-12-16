/*
    Continuous Load Ammo - You are now able to continuously load or unload ammo outside your inventory!
    Copyright (C) 2026  ozen-m

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using ContinuousLoadAmmo.Models;
using ContinuousLoadAmmo.Patches;
using ContinuousLoadAmmo.Utils;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace ContinuousLoadAmmo;

[BepInPlugin("com.ozen.continuousloadammo", "Continuous Load Ammo", "2.0.0")]
[BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
public class ContinuousLoadAmmo : BasePlugin
{
    public static ConfigEntry<float> SpeedLimit { get; private set; }
    public static ConfigEntry<bool> ReachableOnly { get; private set; }
    public static ConfigEntry<bool> InventoryTabs { get; private set; }
    public static ConfigEntry<bool> MagPresetFallback { get; private set; }
    public static ConfigEntry<bool> QuickLoadNotify { get; private set; }
    public static ConfigEntry<QuickLoadMode> QuickLoadMode { get; private set; }
    public static ConfigEntry<KeyboardShortcut> QuickLoadHotkey { get; private set; }

    public override void Load()
    {
        L.SetLogger(Log);

        SpeedLimit = Config.Bind(
            "General",
            "Speed Limit",
            0.45f,
            new ConfigDescription(
                "The speed limit, as a percentage of the walk speed, set to the player while loading ammo",
                new AcceptableValueRange<float>(0f, 1f),
                new ConfigurationManagerAttributes { Order = 6, ShowRangeAsPercent = true }
            )
        );
        ReachableOnly = Config.Bind(
            "General",
            "Reachable Places Only",
            true,
            new ConfigDescription(
                "Allow loading ammo outside the inventory only when Magazine and Ammo is in your Vest, Pockets, or Secure Container",
                null,
                new ConfigurationManagerAttributes { Order = 5 }
            )
        );
        InventoryTabs = Config.Bind(
            "General",
            "Inventory Tabs",
            true,
            new ConfigDescription(
                "Do not interrupt loading ammo when switching inventory tabs (maps tab, tasks tab, etc.)",
                null,
                new ConfigurationManagerAttributes { Order = 4 }
            )
        );
        MagPresetFallback = Config.Bind(
            "General",
            "Mag Preset Fallback",
            true,
            new ConfigDescription(
                "Fallback to quick load if magazine preset is unavailable",
                null,
                new ConfigurationManagerAttributes { Order = 3 }
            )
        );
        QuickLoadHotkey = Config.Bind(
            "Quick Load",
            "Hotkey",
            new KeyboardShortcut(KeyCode.K),
            new ConfigDescription("Key used to load ammo outside the inventory", null, new ConfigurationManagerAttributes { Order = 2 })
        );
        QuickLoadMode = Config.Bind(
            "Quick Load",
            "Mode",
            Models.QuickLoadMode.HighestPenetration,
            new ConfigDescription(
                "Highest Penetration Available - choose ammo that has the highest penetration power.\nLast Bullet in Magazine - prioritize the last ammo of the current weapon's magazine.\nLast Used Magazine Preset - load the last used magazine preset",
                null,
                new ConfigurationManagerAttributes { Order = 1 }
            )
        );
        QuickLoadNotify = Config.Bind(
            "Quick Load",
            "Notify",
            true,
            new ConfigDescription(
                "When using Quick Load, notify the player of the ammo being loaded",
                null,
                new ConfigurationManagerAttributes { Order = 0 }
            )
        );

        Il2CppInjection.RegisterAll(typeof(ContinuousLoadAmmo).Assembly, Log);
        var patchManager = new PatchManager(this, true);
        patchManager.EnablePatches();
        LoadingEndPatches.Enable();

        if (MultiSelectInterop.StopLoadingMethod is not null)
        {
            patchManager.EnablePatch(new ScreensPatches.MultiSelectStopLoadingPatch());
        }

        ProfileMagazinePresetStore.LoadProfileLastPresets();
    }
}
