using SkillMasteryRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Clan Income (Intelligence) attribute bonus | gate: setting:ClanIncome | Wrapper: add a share of the active model's income-only total, labelled with the attribute, from the clan leader's Intelligence, in both the income and the gold change
internal class SmrClanFinanceModel : ClanFinanceModel
{
    public override int PartyGoldLowerThreshold => BaseModel.PartyGoldLowerThreshold;

    public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        float value = BonusValue(clan);
        // Income before the base call: with applyWithdrawals the base call empties the towns' and villages' accumulated gold.
        // The base result already holds the expenses, so the share is taken from the income alone.
        float income = value > 0f ? BaseModel.CalculateClanIncome(clan).ResultNumber : 0f;
        ExplainedNumber result = BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
        AddBonus(ref result, value, income);
        return result;
    }

    public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false)
    {
        ExplainedNumber result = BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);
        AddBonus(ref result, BonusValue(clan), result.ResultNumber);
        return result;
    }

    public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false, bool applyWithdrawals = false, bool includeDetails = false) =>
        BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);

    public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town, bool applyWithdrawals = false) =>
        BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);

    public override int CalculateTownIncomeFromProjects(Town town) =>
        BaseModel.CalculateTownIncomeFromProjects(town);

    public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals) =>
        BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);

    public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false) =>
        BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);

    public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan) =>
        BaseModel.CalculateOwnerIncomeFromCaravan(caravan);

    public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop) =>
        BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);

    public override float RevenueSmoothenFraction() =>
        BaseModel.RevenueSmoothenFraction();

    private static float BonusValue(Clan clan) =>
        clan == null || clan.IsEliminated ? 0f : AttributeBonusRules.Value(AttributeBonus.ClanIncome, clan.Leader);

    private static void AddBonus(ref ExplainedNumber goldChange, float value, float income)
    {
        if (value <= 0f || income <= 0f) return;
        goldChange.Add(income * value, AttributeBonusRules.AttributeOf(AttributeBonus.ClanIncome).Name);
    }
}
