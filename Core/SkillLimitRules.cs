using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;

namespace SkillMasteryRedux.Core;

// The level from which a skill learns only at the minimum rate.
// Asks the active model instead of repeating its formula, so it also holds when another mod changes the learning rate.
internal static class SkillLimitRules
{
    internal const int NoLimit = -1;

    // The learning rate never rises with the skill level, so the first level at the minimum is found by halving the range.
    internal static int FindLevel(IReadOnlyPropertyOwner<CharacterAttribute> attributes, int focus, SkillObject skill)
    {
        CharacterDevelopmentModel model = Campaign.Current.Models.CharacterDevelopmentModel;
        if (!IsAtMinimum(model, attributes, focus, SkillLimitBalance.HighestSkillLevel, skill)) return NoLimit;
        int low = 0;
        int high = SkillLimitBalance.HighestSkillLevel;
        while (low < high)
        {
            int middle = low + (high - low) / 2;
            if (IsAtMinimum(model, attributes, focus, middle, skill)) high = middle;
            else low = middle + 1;
        }
        return low;
    }

    private static bool IsAtMinimum(CharacterDevelopmentModel model, IReadOnlyPropertyOwner<CharacterAttribute> attributes, int focus, int level, SkillObject skill) =>
        model.CalculateLearningRate(attributes, focus, level, skill).ResultNumber <= MasteryRules.MinimumLearningRate;
}
