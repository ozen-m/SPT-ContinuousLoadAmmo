using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using EFT;
using EFT.Builds;
using Il2CppInterop.Runtime.Injection;
using Newtonsoft.Json;
using SPTushonka.Reflection.Utils;

namespace ContinuousLoadAmmo.Utils;

public static class ProfileMagazinePresetStore
{
    private const string StoreFilename = "lastMagPresets.json";

    private static readonly string _modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    private static readonly string _pathToStoreFile = Path.Combine(_modFolder, StoreFilename);

    private static ProfileLastMagPresets _profileLastMagPresets = [];

    private static string ProfileId => field ??= ClientAppUtils.GetMainApp().Session.Profile.ProfileId;

    public static MagPreset GetMagPreset(string caliber)
    {
        if (!_profileLastMagPresets.TryGetValue(ProfileId, out var caliberLastPreset))
        {
            return null;
        }
        if (!caliberLastPreset.TryGetValue(caliber, out var presetId))
        {
            return null;
        }

        var magBuildsStorage = ClientAppUtils.GetClientApp().Session.MagBuildsStorage;
        return magBuildsStorage?.TryFindPresetById(presetId, out var preset) == true ? preset : null;
    }

    public static void UpdateMagPreset(MagPreset preset)
    {
        if (!_profileLastMagPresets.TryGetValue(ProfileId, out var caliberLastPreset))
        {
            caliberLastPreset = [];
            _profileLastMagPresets[ProfileId] = caliberLastPreset;
        }

        var caliber = preset.GetCaliberReally();
        if (caliberLastPreset.TryGetValue(caliber, out var prevPresetId) && prevPresetId == preset.Id)
        {
            return;
        }

        caliberLastPreset[caliber] = preset.Id;
        SaveProfileLastPresets();
    }

    public static void LoadProfileLastPresets()
    {
        if (!File.Exists(_pathToStoreFile))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(_pathToStoreFile);

            _profileLastMagPresets = JsonConvert.DeserializeObject<ProfileLastMagPresets>(json);
        }
        catch (Exception ex)
        {
            L.Warning($"Caught an exception while trying to load user last used magazine presets\n{ex}");
        }
    }

    private static void SaveProfileLastPresets()
    {
        try
        {
            var json = JsonConvert.SerializeObject(_profileLastMagPresets);
            File.WriteAllText(_pathToStoreFile, json);
        }
        catch (Exception ex)
        {
            L.Warning($"Caught an exception while trying to save user last used magazine presets\n{ex}");
        }
    }
}

/// <summary>
/// Key: Caliber, Value: Mag Preset ID
/// </summary>
public class CaliberLastPreset(IntPtr pointer) : Il2CppSystem.Collections.Generic.Dictionary<string, MongoID>(pointer)
{
    public CaliberLastPreset()
        : this(ClassInjector.DerivedConstructorPointer<CaliberLastPreset>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<Il2CppSystem.Collections.Generic.Dictionary<string, MongoID>>(this);
    }
}

/// <summary>
/// Key: ProfileId, Value: Key: Caliber, Value: Mag Preset ID
/// </summary>
public class ProfileLastMagPresets(IntPtr pointer) : Il2CppSystem.Collections.Generic.Dictionary<string, CaliberLastPreset>(pointer)
{
    public ProfileLastMagPresets()
        : this(ClassInjector.DerivedConstructorPointer<ProfileLastMagPresets>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<Il2CppSystem.Collections.Generic.Dictionary<string, CaliberLastPreset>>(this);
    }
}
