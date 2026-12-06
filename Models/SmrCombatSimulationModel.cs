using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
#if LOWER_THAN_1_5
using TaleWorlds.Library;
#endif

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Simulation Advantage (Cunning) attribute bonus | gate: setting:SimulationAdvantage | Wrapper: every simulated troop hit of the party from the active model is scaled by its leader's Cunning, like a party-wide perk
internal class SmrCombatSimulationModel : CombatSimulationModel
{
#if LOWER_THAN_1_5
    public override ExplainedNumber SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop, PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent battle, float strikerSideMorale, float struckSideMorale)
    {
        ExplainedNumber result = BaseModel.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage, battle, strikerSideMorale, struckSideMorale);
#else
    public override ExplainedNumber SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop, PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent battle, BattleEnvironment battleEnvironment, float strikerSideMorale, float struckSideMorale)
    {
        ExplainedNumber result = BaseModel.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage, battle, battleEnvironment, strikerSideMorale, struckSideMorale);
#endif
        float value = AttributeBonusRules.Value(AttributeBonus.SimulationAdvantage, strikerParty?.LeaderHero);
        if (value > 0f) result.AddFactor(value);
        return result;
    }

    public override ExplainedNumber SimulateHit(Ship strikerShip, Ship struckShip, PartyBase strikerParty, PartyBase struckParty, SiegeEngineType siegeEngine, float strikerAdvantage, MapEvent battle, out int troopCasualties) =>
        BaseModel.SimulateHit(strikerShip, struckShip, strikerParty, struckParty, siegeEngine, strikerAdvantage, battle, out troopCasualties);

    public override (int defenderRounds, int attackerRounds) GetSimulationTicksForBattleRound(MapEvent mapEvent) =>
        BaseModel.GetSimulationTicksForBattleRound(mapEvent);

    public override int GetNumberOfEquipmentsBuilt(Settlement settlement) =>
        BaseModel.GetNumberOfEquipmentsBuilt(settlement);

    public override float GetMaximumSiegeEquipmentProgress(Settlement settlement) =>
        BaseModel.GetMaximumSiegeEquipmentProgress(settlement);

    public override float GetSettlementAdvantage(Settlement settlement) =>
        BaseModel.GetSettlementAdvantage(settlement);

    public override void GetBattleAdvantage(MapEvent mapEvent, out ExplainedNumber defenderAdvantage, out ExplainedNumber attackerAdvantage) =>
        BaseModel.GetBattleAdvantage(mapEvent, out defenderAdvantage, out attackerAdvantage);

    public override float GetShipSiegeEngineHitChance(Ship ship, SiegeEngineType siegeEngineType, BattleSideEnum shipSide) =>
        BaseModel.GetShipSiegeEngineHitChance(ship, siegeEngineType, shipSide);

    public override int GetPursuitRoundCount(MapEvent mapEvent) =>
        BaseModel.GetPursuitRoundCount(mapEvent);

    public override float GetBluntDamageChance(CharacterObject strikerTroop, CharacterObject strikedTroop, PartyBase strikerParty, PartyBase strikedParty, MapEvent mapEvent) =>
        BaseModel.GetBluntDamageChance(strikerTroop, strikedTroop, strikerParty, strikedParty, mapEvent);

    public override CampaignTime GetSimulationTickInterval(MapEvent mapEvent) =>
        BaseModel.GetSimulationTickInterval(mapEvent);

    public override int GetParticipatingTroopCount(MapEventSide mapEventSide) =>
        BaseModel.GetParticipatingTroopCount(mapEventSide);

#if LOWER_THAN_1_5
    public override MBList<(Ship, MapEventParty)> GetSimulationShips(MapEvent mapEvent, MBList<MapEventParty> battleParties) =>
        BaseModel.GetSimulationShips(mapEvent, battleParties);
#else
    public override float GetShipCombatImportance(Ship ship) =>
        BaseModel.GetShipCombatImportance(ship);

    public override float GetShipCombatScore(Ship ship) =>
        BaseModel.GetShipCombatScore(ship);
#endif
}
