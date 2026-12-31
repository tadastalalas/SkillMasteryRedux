using System.Collections.Generic;
using System.Reflection;
using Bannerlord.UIExtenderEx.Attributes;
using Bannerlord.UIExtenderEx.ViewModels;
using HarmonyLib;
using SkillMasteryRedux.Core;
using SkillMasteryRedux.Diagnostics;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterDeveloper;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;

namespace SkillMasteryRedux.UI;

// SMR-FEATURE: Skill limit marker on the character screen skill bar | gate: setting:ShowSkillLimit
// SMR-FEATURE: Learning limit tooltip ends with the skill limit | gate: setting:ShowSkillLimit
// Hands the level to SkillLimitMarkerPrefab. Refreshed by vanilla whenever a focus or attribute point changes.
[ViewModelMixin(nameof(SkillVM.RefreshWithCurrentValues))]
public sealed class SkillVMMixin : BaseViewModelMixin<SkillVM>
{
    private const string HeroItemFieldName = "_heroItem";

    // Fragile: private vanilla name, re-verify on game updates. Null = feature inert, logged once.
    private static readonly FieldInfo? HeroItemField = AccessTools.Field(typeof(SkillVM), HeroItemFieldName);

    private readonly CharacterDeveloperHeroItemVM? _hero;
    private int _smrSkillLimitLevel;
    private bool _smrIsSkillLimitVisible;

    public SkillVMMixin(SkillVM vm) : base(vm)
    {
        _hero = HeroItemField?.GetValue(vm) as CharacterDeveloperHeroItemVM;
        if (_hero == null)
        {
            SmrLog.WarnOnce("SkillVM._heroItem", "SkillVM._heroItem not found; skill limit marker inert.");
            return;
        }
        vm.LearningLimitTooltip?.SetToolipCallback(BuildTooltip);
        Refresh();
    }

    [DataSourceProperty]
    public int SmrSkillLimitLevel { get => _smrSkillLimitLevel; set => SetField(ref _smrSkillLimitLevel, value, nameof(SmrSkillLimitLevel)); }

    [DataSourceProperty]
    public bool SmrIsSkillLimitVisible { get => _smrIsSkillLimitVisible; set => SetField(ref _smrIsSkillLimitVisible, value, nameof(SmrIsSkillLimitVisible)); }

    public override void OnRefresh() => Refresh();

    private void Refresh()
    {
        int level = MasteryRules.ShowSkillLimit ? FindLevel() : SkillLimitRules.NoLimit;
        SmrIsSkillLimitVisible = level > 0;
        if (level > 0) SmrSkillLimitLevel = level;
    }

    private int FindLevel()
    {
        SkillVM? skill = ViewModel;
        return skill == null || _hero == null ? SkillLimitRules.NoLimit : SkillLimitRules.FindLevel(_hero.CharacterAttributes, skill.CurrentFocusLevel, skill.Skill);
    }

    // Runs when the tooltip opens: vanilla's rows, then ours.
    private List<TooltipProperty> BuildTooltip()
    {
        SkillVM? skill = ViewModel;
        if (skill == null || _hero == null) return [];
        List<TooltipProperty> rows = CampaignUIHelper.GetLearningLimitTooltip(_hero.CharacterAttributes, skill.CurrentFocusLevel, skill.Skill);
        int level = MasteryRules.ShowSkillLimit ? FindLevel() : SkillLimitRules.NoLimit;
        if (level > 0) rows.Add(new TooltipProperty(Texts.MinimumLearningRateFrom.ToString(), level.ToString(), 0));
        return rows;
    }
}
