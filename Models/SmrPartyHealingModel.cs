using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Hero Healing Rate (Intelligence) attribute bonus | gate: setting:HeroHealing | Wrapper: add a factor labelled with the attribute from the party leader's Intelligence to the active model's hero healing; prisoners and starving parties are left alone
internal class SmrPartyHealingModel : PartyHealingModel
{
    public override float GetSurgeryChance(PartyBase party) =>
        BaseModel.GetSurgeryChance(party);

    public override float GetSurvivalChance(PartyBase party, CharacterObject character, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase? enemyParty = null) =>
        BaseModel.GetSurvivalChance(party, character, damageType, canDamageKillEvenIfBlunt, enemyParty);

    public override int GetSkillXpFromHealingTroop(PartyBase party) =>
        BaseModel.GetSkillXpFromHealingTroop(party);

    public override ExplainedNumber GetDailyHealingForRegulars(PartyBase partyBase, bool isPrisoner, bool includeDescriptions = false) =>
        BaseModel.GetDailyHealingForRegulars(partyBase, isPrisoner, includeDescriptions);

    public override ExplainedNumber GetDailyHealingHpForHeroes(PartyBase partyBase, bool isPrisoners, bool includeDescriptions = false)
    {
        ExplainedNumber result = BaseModel.GetDailyHealingHpForHeroes(partyBase, isPrisoners, includeDescriptions);
        if (isPrisoners || partyBase == null || !partyBase.IsMobile || result.ResultNumber <= 0f) return result;
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.HeroHealing, partyBase.LeaderHero);
        return result;
    }

#if LOWER_THAN_1_5
    public override int GetHeroesEffectedHealingAmount(Hero hero, float healingRate) =>
        BaseModel.GetHeroesEffectedHealingAmount(hero, healingRate);
#endif

    public override float GetSiegeBombardmentHitSurgeryChance(PartyBase party) =>
        BaseModel.GetSiegeBombardmentHitSurgeryChance(party);

    public override ExplainedNumber GetBattleEndHealingAmount(PartyBase partyBase, Hero hero) =>
        BaseModel.GetBattleEndHealingAmount(partyBase, hero);
}
