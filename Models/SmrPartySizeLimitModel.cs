using System.Collections.Generic;
using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Party Size (Social) attribute bonus | gate: setting:PartySize | Wrapper: add a factor labelled with the attribute from the party leader's Social to the active model's party size limit
internal class SmrPartySizeLimitModel : PartySizeLimitModel
{
    public override int MinimumNumberOfVillagersAtVillagerParty => BaseModel.MinimumNumberOfVillagersAtVillagerParty;

#if LOWER_THAN_1_5
    public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool includeDescriptions = false)
    {
        ExplainedNumber result = BaseModel.GetPartyMemberSizeLimit(party, includeDescriptions);
#else
    public override ExplainedNumber GetPartyMemberSizeLimit(PartyBase party, bool isCurrentlyAtSea, bool includeDescriptions = false)
    {
        ExplainedNumber result = BaseModel.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);
#endif
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.PartySize, party?.LeaderHero);
        return result;
    }

    public override ExplainedNumber GetPartyPrisonerSizeLimit(PartyBase party, bool includeDescriptions = false) =>
        BaseModel.GetPartyPrisonerSizeLimit(party, includeDescriptions);

    public override ExplainedNumber CalculateGarrisonPartySizeLimit(Settlement settlement, bool includeDescriptions = false) =>
        BaseModel.CalculateGarrisonPartySizeLimit(settlement, includeDescriptions);

    public override int GetClanTierPartySizeEffectForHero(Hero hero) =>
        BaseModel.GetClanTierPartySizeEffectForHero(hero);

    public override int GetNextClanTierPartySizeEffectChangeForHero(Hero hero) =>
        BaseModel.GetNextClanTierPartySizeEffectChangeForHero(hero);

    public override int GetAssumedPartySizeForLordParty(Hero leaderHero, IFaction partyMapFaction, Clan actualClan) =>
        BaseModel.GetAssumedPartySizeForLordParty(leaderHero, partyMapFaction, actualClan);

    public override int GetIdealVillagerPartySize(Village village) =>
        BaseModel.GetIdealVillagerPartySize(village);

    public override TroopRoster FindAppropriateInitialRosterForMobileParty(MobileParty party, PartyTemplateObject partyTemplate) =>
        BaseModel.FindAppropriateInitialRosterForMobileParty(party, partyTemplate);

    public override List<Ship> FindAppropriateInitialShipsForMobileParty(MobileParty party, PartyTemplateObject partyTemplate) =>
        BaseModel.FindAppropriateInitialShipsForMobileParty(party, partyTemplate);
}
