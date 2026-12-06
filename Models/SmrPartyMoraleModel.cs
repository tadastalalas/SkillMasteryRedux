using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Party Morale (Social) attribute bonus | gate: setting:PartyMorale | Wrapper: add a factor labelled with the attribute from the party leader's Social to the active model's morale
internal class SmrPartyMoraleModel : PartyMoraleModel
{
    public override float HighMoraleValue => BaseModel.HighMoraleValue;

    public override int GetDailyStarvationMoralePenalty(PartyBase party) =>
        BaseModel.GetDailyStarvationMoralePenalty(party);

    public override int GetDailyNoWageMoralePenalty(MobileParty party) =>
        BaseModel.GetDailyNoWageMoralePenalty(party);

    public override float GetStandardBaseMorale(PartyBase party) =>
        BaseModel.GetStandardBaseMorale(party);

    public override float GetVictoryMoraleChange(PartyBase party) =>
        BaseModel.GetVictoryMoraleChange(party);

    public override float GetDefeatMoraleChange(PartyBase party) =>
        BaseModel.GetDefeatMoraleChange(party);

    public override ExplainedNumber GetEffectivePartyMorale(MobileParty party, bool includeDescription = false)
    {
        ExplainedNumber result = BaseModel.GetEffectivePartyMorale(party, includeDescription);
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.PartyMorale, party?.LeaderHero);
        return result;
    }
}
