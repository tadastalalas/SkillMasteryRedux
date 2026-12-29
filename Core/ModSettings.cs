using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using SkillMasteryRedux.Data;
using SkillMasteryRedux.Diagnostics;

namespace SkillMasteryRedux.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    // Default values for MCM reads while MCM has no settings instance.
    private static readonly ModConfiguration Defaults = new();

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    internal static bool ShowMessages => _mcm != null ? _mcm.ShowMessages() : _xml.GlobalSettings.ShowMessages;

    internal static bool DisableSafeguards => _mcm != null ? _mcm.DisableSafeguards() : _xml.GlobalSettings.DisableSafeguards;

    internal static bool ShowSkillLimit => _mcm != null ? _mcm.ShowSkillLimit() : _xml.GlobalSettings.ShowSkillLimit;

    internal static bool ShowHeroListMarkers => _mcm != null ? _mcm.ShowHeroListMarkers() : _xml.GlobalSettings.ShowHeroListMarkers;

    internal static int PlayerMasteryLevelOffset => _mcm != null ? _mcm.PlayerMasteryLevelOffset() : _xml.PlayerSettings.PlayerMasteryLevelOffset;

    internal static int PlayerMasteryStartingLevelOffset => _mcm != null ? _mcm.PlayerMasteryStartingLevelOffset() : _xml.PlayerSettings.PlayerMasteryStartingLevelOffset;

    internal static bool AutoAssignPlayer => _mcm != null ? _mcm.AutoAssignPlayer() : _xml.PlayerSettings.AutoAssignPlayer;

    internal static bool AllowCompanions => _mcm != null ? _mcm.AllowCompanions() : _xml.CompanionSettings.AllowCompanions;

    internal static int CompanionMasteryLevelOffset => _mcm != null ? _mcm.CompanionMasteryLevelOffset() : _xml.CompanionSettings.CompanionMasteryLevelOffset;

    internal static int CompanionMasteryStartingLevelOffset => _mcm != null ? _mcm.CompanionMasteryStartingLevelOffset() : _xml.CompanionSettings.CompanionMasteryStartingLevelOffset;

    internal static bool AutoAssignCompanions => _mcm != null ? _mcm.AutoAssignCompanions() : _xml.CompanionSettings.AutoAssignCompanions;

    internal static bool AllowAILords => _mcm != null ? _mcm.AllowAILords() : _xml.AILordSettings.AllowAILords;

    internal static float MinimumLearningRate => _mcm != null ? _mcm.MinimumLearningRate() : _xml.LearningSettings.MinimumLearningRate;

    internal static bool AttributeBonusesEnabled => _mcm != null ? _mcm.AttributeBonusesEnabled() : _xml.AttributeBonusSettings.EnableAttributeBonuses;

    internal static bool OverwriteBetterAttributes => _mcm != null ? _mcm.OverwriteBetterAttributes() : _xml.AttributeBonusSettings.OverwriteBetterAttributes;

    internal static bool ShowOnlyBonusesInAttributeTooltip => _mcm != null ? _mcm.ShowOnlyBonusesInAttributeTooltip() : _xml.AttributeBonusSettings.CharacterScreen.ShowOnlyBonusesInAttributeTooltip;

    internal static BonusSetting Bonus(AttributeBonus bonus) => _mcm != null ? _mcm.Bonus(bonus) ?? Defaults.AttributeBonusSettings.GetBonus(bonus) : _xml.AttributeBonusSettings.GetBonus(bonus);

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            SmrLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            SmrLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                SmrLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            SmrLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SmrLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SmrLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
