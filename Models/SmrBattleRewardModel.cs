using System.Collections.Generic;
using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Renown from Victories (Cunning), Morale from Victories (Cunning) and Influence from Victories (Intelligence) attribute bonuses | gate: setting:VictoryRenown / setting:VictoryMorale / setting:VictoryInfluence | Wrapper: add a factor labelled with the attribute from the winning party leader to the active model's reward
internal class SmrBattleRewardModel : BattleRewardModel
{
    public override float GetBannerLootChanceFromDefeatedHero(Hero defeatedHero) =>
        BaseModel.GetBannerLootChanceFromDefeatedHero(defeatedHero);

    public override ItemObject GetBannerRewardForWinningMapEvent(MapEvent mapEvent) =>
        BaseModel.GetBannerRewardForWinningMapEvent(mapEvent);

    public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero) =>
        BaseModel.GetPlayerGainedRelationAmount(mapEvent, hero);

    public override ExplainedNumber CalculateRenownGain(PartyBase winnerParty, float renownValueOfBattle, float contributionShare, float battleSizeMultiplier, bool isNavalBattle)
    {
        ExplainedNumber result = BaseModel.CalculateRenownGain(winnerParty, renownValueOfBattle, contributionShare, battleSizeMultiplier, isNavalBattle);
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.VictoryRenown, winnerParty?.LeaderHero);
        return result;
    }

    public override ExplainedNumber CalculateMoraleGainVictory(PartyBase winnerParty, float renownValueOfBattle, float contributionShare, bool isNavalBattle)
    {
        ExplainedNumber result = BaseModel.CalculateMoraleGainVictory(winnerParty, renownValueOfBattle, contributionShare, isNavalBattle);
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.VictoryMorale, winnerParty?.LeaderHero);
        return result;
    }

    public override ExplainedNumber CalculateInfluenceGain(PartyBase winnerParty, float influenceValueOfBattle, float contributionShare, float battleSizeMultiplier, bool isNavalBattle)
    {
        ExplainedNumber result = BaseModel.CalculateInfluenceGain(winnerParty, influenceValueOfBattle, contributionShare, battleSizeMultiplier, isNavalBattle);
        AttributeBonusRules.AddFactor(ref result, AttributeBonus.VictoryInfluence, winnerParty?.LeaderHero);
        return result;
    }

    public override float CalculateMoraleChangeOnRoundVictory(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner) =>
        BaseModel.CalculateMoraleChangeOnRoundVictory(party, partySide, roundWinner);

    public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero) =>
        BaseModel.CalculateGoldLossAfterDefeat(partyLeaderHero);

    public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue) =>
        BaseModel.GetLootedItemFromTroop(character, targetValue);

    public override float GetExpectedLootedItemValueFromCasualty(Hero winnerPartyLeaderHero, CharacterObject casualtyCharacter) =>
        BaseModel.GetExpectedLootedItemValueFromCasualty(winnerPartyLeaderHero, casualtyCharacter);

    public override int CalculatePlunderedGoldAmountFromDefeatedParty(PartyBase defeatedParty) =>
        BaseModel.CalculatePlunderedGoldAmountFromDefeatedParty(defeatedParty);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.GetLootGoldChances(winnerParties);

    public override float GetMainPartyMemberScatterChance() =>
        BaseModel.GetMainPartyMemberScatterChance();

    public override float GetAITradePenalty() =>
        BaseModel.GetAITradePenalty();

    public override void GetCaptureMemberChancesForWinnerParties(MapEvent mapEvent, MBReadOnlyList<MapEventParty> winnerParties, out MBList<KeyValuePair<MapEventParty, float>> woundedMemberChances, out MBList<KeyValuePair<MapEventParty, float>> healthyMemberChances) =>
        BaseModel.GetCaptureMemberChancesForWinnerParties(mapEvent, winnerParties, out woundedMemberChances, out healthyMemberChances);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement) =>
        BaseModel.GetLootPrisonerChances(winnerParties, prisonerElement);

    public override MBList<KeyValuePair<MapEventParty, float>> GetLootItemChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty) =>
        BaseModel.GetLootItemChancesForWinnerParties(winnerParties, defeatedParty);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootCasualtyChances(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty) =>
        BaseModel.GetLootCasualtyChances(winnerParties, defeatedParty);

    public override float CalculateShipDamageAfterDefeat(Ship ship) =>
        BaseModel.CalculateShipDamageAfterDefeat(ship);

    public override MBReadOnlyList<KeyValuePair<Ship, MapEventParty>> DistributeDefeatedPartyShipsAmongWinners(MapEvent mapEvent, MBReadOnlyList<Ship> shipsToLoot, MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.DistributeDefeatedPartyShipsAmongWinners(mapEvent, shipsToLoot, winnerParties);

    public override float GetSunkenShipMoraleEffect(PartyBase shipOwner, Ship ship) =>
        BaseModel.GetSunkenShipMoraleEffect(shipOwner, ship);

    public override float GetShipSiegeEngineHitMoraleEffect(Ship ship, SiegeEngineType siegeEngineType) =>
        BaseModel.GetShipSiegeEngineHitMoraleEffect(ship, siegeEngineType);

    public override Figurehead GetFigureheadLoot(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty) =>
        BaseModel.GetFigureheadLoot(winnerParties, defeatedParty);

    public override MBReadOnlyList<MapEventParty> GetWinnerPartiesThatCanPlunderGoldFromShips(MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.GetWinnerPartiesThatCanPlunderGoldFromShips(winnerParties);

    public override bool CanTroopBeTakenPrisoner(CharacterObject troop) =>
        BaseModel.CanTroopBeTakenPrisoner(troop);
}
