using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Max Hit Points (Endurance) attribute bonus | gate: setting:MaxHitPoints | Wrapper: add a factor labelled with the attribute to the active model's hit point breakdown
internal class SmrCharacterStatsModel : CharacterStatsModel
{
    public override int MaxCharacterTier => BaseModel.MaxCharacterTier;

    public override ExplainedNumber MaxHitpoints(CharacterObject character, bool includeDescriptions = false)
    {
        ExplainedNumber result = BaseModel.MaxHitpoints(character, includeDescriptions);
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.MaxHitPoints, AttributeBonusRules.HeroOf(character));
        return result;
    }

    public override int GetTier(CharacterObject character) =>
        BaseModel.GetTier(character);

    public override int WoundedHitPointLimit(Hero hero) =>
        BaseModel.WoundedHitPointLimit(hero);
}
