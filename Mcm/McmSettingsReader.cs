using SkillMasteryRedux.Core;
using SkillMasteryRedux.Data;

namespace SkillMasteryRedux.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override bool ShowMessages() => MCMSettings.Instance?.ShowMessages ?? ModConfiguration.ShowMessagesDefault;

    internal override bool DisableSafeguards() => MCMSettings.Instance?.DisableSafeguards ?? ModConfiguration.DisableSafeguardsDefault;

    internal override bool ShowSkillLimit() => MCMSettings.Instance?.ShowSkillLimit ?? ModConfiguration.ShowSkillLimitDefault;

    internal override bool ShowHeroListMarkers() => MCMSettings.Instance?.ShowHeroListMarkers ?? ModConfiguration.ShowHeroListMarkersDefault;

    internal override int PlayerMasteryLevelOffset() => MCMSettings.Instance?.PlayerMasteryLevelOffset ?? ModConfiguration.MasteryLevelOffsetDefault;

    internal override int PlayerMasteryStartingLevelOffset() => MCMSettings.Instance?.PlayerMasteryStartingLevelOffset ?? ModConfiguration.MasteryStartingLevelOffsetDefault;

    internal override bool AutoAssignPlayer() => MCMSettings.Instance?.AutoAssignPlayer ?? ModConfiguration.AutoAssignPlayerDefault;

    internal override bool AllowCompanions() => MCMSettings.Instance?.AllowCompanions ?? ModConfiguration.AllowCompanionsDefault;

    internal override int CompanionMasteryLevelOffset() => MCMSettings.Instance?.CompanionMasteryLevelOffset ?? ModConfiguration.MasteryLevelOffsetDefault;

    internal override int CompanionMasteryStartingLevelOffset() => MCMSettings.Instance?.CompanionMasteryStartingLevelOffset ?? ModConfiguration.MasteryStartingLevelOffsetDefault;

    internal override bool AutoAssignCompanions() => MCMSettings.Instance?.AutoAssignCompanions ?? ModConfiguration.AutoAssignCompanionsDefault;

    internal override bool AllowAILords() => MCMSettings.Instance?.AllowAILords ?? ModConfiguration.AllowAILordsDefault;

    internal override float MinimumLearningRate() => MCMSettings.Instance?.MinimumLearningRate ?? ModConfiguration.MinimumLearningRateDefault;

    internal override bool AttributeBonusesEnabled() => MCMSettings.Instance?.EnableAttributeBonuses ?? ModConfiguration.EnableAttributeBonusesDefault;

    internal override bool OverwriteBetterAttributes() => MCMSettings.Instance?.OverwriteBetterAttributes ?? ModConfiguration.OverwriteBetterAttributesDefault;

    internal override bool ShowOnlyBonusesInAttributeTooltip() => MCMSettings.Instance?.ShowOnlyBonusesInAttributeTooltip ?? ModConfiguration.ShowOnlyBonusesInAttributeTooltipDefault;

    internal override BonusSetting? Bonus(AttributeBonus bonus) => MCMSettings.Instance?.GetBonus(bonus);

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
