using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Localization;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Companion Limit (Social) attribute bonus | gate: setting:CompanionLimit | Wrapper: add companions from each clan's own leader's Social to the active model's limit
internal class SmrClanTierModel : ClanTierModel
{
    public override int MinClanTier => BaseModel.MinClanTier;

    public override int MaxClanTier => BaseModel.MaxClanTier;

    public override int MercenaryEligibleTier => BaseModel.MercenaryEligibleTier;

    public override int VassalEligibleTier => BaseModel.VassalEligibleTier;

    public override int BannerEligibleTier => BaseModel.BannerEligibleTier;

    public override int RebelClanStartingTier => BaseModel.RebelClanStartingTier;

    public override int CompanionToLordClanStartingTier => BaseModel.CompanionToLordClanStartingTier;

    public override int CalculateInitialRenown(Clan clan) =>
        BaseModel.CalculateInitialRenown(clan);

    public override int CalculateInitialInfluence(Clan clan) =>
        BaseModel.CalculateInitialInfluence(clan);

    public override int CalculateTier(Clan clan) =>
        BaseModel.CalculateTier(clan);

    public override (ExplainedNumber, bool) HasUpcomingTier(Clan clan, out TextObject extraExplanation, bool includeDescriptions = false) =>
        BaseModel.HasUpcomingTier(clan, out extraExplanation, includeDescriptions);

    public override int GetRequiredRenownForTier(int tier) =>
        BaseModel.GetRequiredRenownForTier(tier);

    public override int GetPartyLimitForTier(Clan clan, int clanTierToCheck) =>
        BaseModel.GetPartyLimitForTier(clan, clanTierToCheck);

    public override int GetCompanionLimit(Clan clan)
    {
        int result = BaseModel.GetCompanionLimit(clan);
        int extra = (int)AttributeBonusRules.Value(AttributeBonus.CompanionLimit, clan?.Leader);
        return extra > 0 ? result + extra : result;
    }
}
