using System;
using System.IO;
using System.Reflection;
using SkillMasteryRedux.Data;
using SkillMasteryRedux.Diagnostics;
using TaleWorlds.ModuleManager;

namespace SkillMasteryRedux.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in SkillMasteryRedux.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "SkillMasteryRedux.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    internal abstract bool ShowMessages();

    internal abstract bool DisableSafeguards();

    internal abstract bool ShowSkillLimit();

    internal abstract bool ShowHeroListMarkers();

    internal abstract int PlayerMasteryLevelOffset();

    internal abstract int PlayerMasteryStartingLevelOffset();

    internal abstract bool AutoAssignPlayer();

    internal abstract bool AllowCompanions();

    internal abstract int CompanionMasteryLevelOffset();

    internal abstract int CompanionMasteryStartingLevelOffset();

    internal abstract bool AutoAssignCompanions();

    internal abstract bool AllowAILords();

    internal abstract float MinimumLearningRate();

    internal abstract bool AttributeBonusesEnabled();

    internal abstract bool OverwriteBetterAttributes();

    internal abstract bool ShowOnlyBonusesInAttributeTooltip();

    // Null when MCM has no settings instance.
    internal abstract BonusSetting? Bonus(AttributeBonus bonus);

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            SmrLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
