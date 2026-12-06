using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Experience Gain (Intelligence) attribute bonus | gate: setting:ExperienceGain | Wrapper: scale the active model's experience multiplier by the hero's Intelligence
internal class SmrGenericXpModel : GenericXpModel
{
    public override float GetXpMultiplier(Hero hero)
    {
        float result = BaseModel.GetXpMultiplier(hero);
        float value = AttributeBonusRules.Value(AttributeBonus.ExperienceGain, hero);
        return value > 0f ? result * (1f + value) : result;
    }
}
