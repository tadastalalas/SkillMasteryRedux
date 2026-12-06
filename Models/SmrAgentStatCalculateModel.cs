using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using SkillMasteryRedux.Core;
using SkillMasteryRedux.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SkillMasteryRedux.Models;

// SMR-FEATURE: Draw Speed (Vigor), Accuracy, Reload Speed, Weapon Handling (Control), Aim Stability and Movement Speed (Endurance) attribute bonuses | gate: setting:<each bonus> | Wrapper: the active model (Sandbox or War Sails) recalculates the hero's driven properties in UpdateAgentStats; scale them afterwards
internal class SmrAgentStatCalculateModel : AgentStatCalculateModel
{
    private const int DrawSpeedSlot = 0;
    private const int AccuracySlot = 1;
    private const int ReloadSpeedSlot = 2;
    private const int WeaponHandlingSlot = 3;
    private const int AimStabilitySlot = 4;
    private const int MovementSpeedSlot = 5;
    private const int SlotCount = 6;

    // Value written by this wrapper per property. The base model does not rewrite every property on every call (weapon stats only
    // for the wielded weapon), so a value still equal to what was written last time already carries the bonus and is left alone.
    private static readonly ConditionalWeakTable<AgentDrivenProperties, float[]> Written = new();

    // Tournaments set the AI level multiplier on the live model (this wrapper) through non-virtual SetAILevelMultiplier, but the
    // base model reads its own private copy; hand ours down before each call that reads it.
    // String target: private field, same in 1.4.7, 1.4.8 and 1.5.7 (re-verify in dnSpy on game updates).
    private static readonly AccessTools.FieldRef<AgentStatCalculateModel, float>? AILevelMultiplier = CreateAILevelMultiplierRef();

    public override void InitializeAgentStats(Agent agent, Equipment spawnEquipment, AgentDrivenProperties agentDrivenProperties, AgentBuildData agentBuildData)
    {
        SyncAILevelMultiplier();
        BaseModel.InitializeAgentStats(agent, spawnEquipment, agentDrivenProperties, agentBuildData);
    }

    public override void InitializeMissionEquipment(Agent agent) =>
        BaseModel.InitializeMissionEquipment(agent);

    public override void InitializeAgentStatsAfterDeploymentFinished(Agent agent) =>
        BaseModel.InitializeAgentStatsAfterDeploymentFinished(agent);

    public override void InitializeMissionEquipmentAfterDeploymentFinished(Agent agent) =>
        BaseModel.InitializeMissionEquipmentAfterDeploymentFinished(agent);

    public override void UpdateAgentStats(Agent agent, AgentDrivenProperties agentDrivenProperties)
    {
        SyncAILevelMultiplier();
        BaseModel.UpdateAgentStats(agent, agentDrivenProperties);
        ApplyBonuses(agent, agentDrivenProperties);
    }

    public override float GetDifficultyModifier() =>
        BaseModel.GetDifficultyModifier();

    public override bool CanAgentRideMount(Agent agent, Agent targetMount) =>
        BaseModel.CanAgentRideMount(agent, targetMount);

    public override bool HasHeavyArmor(Agent agent) =>
        BaseModel.HasHeavyArmor(agent);

    public override float GetEffectiveArmorEncumbrance(Agent agent, Equipment equipment) =>
        BaseModel.GetEffectiveArmorEncumbrance(agent, equipment);

    public override float GetEffectiveMaxHealth(Agent agent) =>
        BaseModel.GetEffectiveMaxHealth(agent);

    public override float GetEnvironmentSpeedFactor(Agent agent) =>
        BaseModel.GetEnvironmentSpeedFactor(agent);

    public override float GetWeaponInaccuracy(Agent agent, WeaponComponentData weapon, int weaponSkill) =>
        BaseModel.GetWeaponInaccuracy(agent, weapon, weaponSkill);

    public override float GetDetachmentCostMultiplierOfAgent(Agent agent, IDetachment detachment) =>
        BaseModel.GetDetachmentCostMultiplierOfAgent(agent, detachment);

    public override float GetInteractionDistance(Agent agent) =>
        BaseModel.GetInteractionDistance(agent);

    public override float GetMaxCameraZoom(Agent agent) =>
        BaseModel.GetMaxCameraZoom(agent);

    public override int GetEffectiveSkill(Agent agent, SkillObject skill) =>
        BaseModel.GetEffectiveSkill(agent, skill);

    public override int GetEffectiveSkillForWeapon(Agent agent, WeaponComponentData weapon) =>
        BaseModel.GetEffectiveSkillForWeapon(agent, weapon);

    public override float GetWeaponDamageMultiplier(Agent agent, WeaponComponentData weapon) =>
        BaseModel.GetWeaponDamageMultiplier(agent, weapon);

    public override float GetEquipmentStealthBonus(Agent agent) =>
        BaseModel.GetEquipmentStealthBonus(agent);

    public override float GetSneakAttackMultiplier(Agent agent, WeaponComponentData weapon) =>
        BaseModel.GetSneakAttackMultiplier(agent, weapon);

    public override float GetKnockBackResistance(Agent agent) =>
        BaseModel.GetKnockBackResistance(agent);

    public override float GetKnockDownResistance(Agent agent, StrikeType strikeType = StrikeType.Invalid) =>
        BaseModel.GetKnockDownResistance(agent, strikeType);

    public override float GetDismountResistance(Agent agent) =>
        BaseModel.GetDismountResistance(agent);

    public override float GetBreatheHoldMaxDuration(Agent agent, float baseBreatheHoldMaxDuration) =>
        BaseModel.GetBreatheHoldMaxDuration(agent, baseBreatheHoldMaxDuration);

    public override string GetMissionDebugInfoForAgent(Agent agent) =>
        BaseModel.GetMissionDebugInfoForAgent(agent);

    private static void ApplyBonuses(Agent agent, AgentDrivenProperties agentDrivenProperties)
    {
        if (agent == null || agentDrivenProperties == null || !agent.IsHuman || !AttributeBonusRules.IsEnabled) return;
        Hero? hero = AttributeBonusRules.HeroOf(agent);
        if (hero == null) return;
        float[] written = Written.GetValue(agentDrivenProperties, _ => new float[SlotCount]);
        AgentDrivenProperties p = agentDrivenProperties;

        float value = AttributeBonusRules.Value(AttributeBonus.DrawSpeed, hero);
        if (value > 0f && IsRewritten(p.ThrustOrRangedReadySpeedMultiplier, written, DrawSpeedSlot))
            p.ThrustOrRangedReadySpeedMultiplier = written[DrawSpeedSlot] = p.ThrustOrRangedReadySpeedMultiplier * (1f + value);

        value = AttributeBonusRules.Value(AttributeBonus.Accuracy, hero);
        if (value > 0f && IsRewritten(p.WeaponInaccuracy, written, AccuracySlot))
            p.WeaponInaccuracy = written[AccuracySlot] = p.WeaponInaccuracy / (1f + value);

        value = AttributeBonusRules.Value(AttributeBonus.ReloadSpeed, hero);
        if (value > 0f && IsRewritten(p.ReloadSpeed, written, ReloadSpeedSlot))
            p.ReloadSpeed = written[ReloadSpeedSlot] = p.ReloadSpeed * (1f + value);

        value = AttributeBonusRules.Value(AttributeBonus.WeaponHandling, hero);
        if (value > 0f && IsRewritten(p.HandlingMultiplier, written, WeaponHandlingSlot))
            p.HandlingMultiplier = written[WeaponHandlingSlot] = p.HandlingMultiplier * (1f + value);

        // The shaking starts later and reaches full strength later by the same time, so the base model's ramp keeps its length.
        value = AttributeBonusRules.Value(AttributeBonus.AimStability, hero);
        if (value > 0f && IsRewritten(p.WeaponUnsteadyBeginTime, written, AimStabilitySlot))
        {
            float delay = p.WeaponUnsteadyBeginTime * value;
            p.WeaponUnsteadyBeginTime = written[AimStabilitySlot] = p.WeaponUnsteadyBeginTime + delay;
            p.WeaponUnsteadyEndTime += delay;
        }

        value = AttributeBonusRules.Value(AttributeBonus.MovementSpeed, hero);
        if (value > 0f && IsRewritten(p.MaxSpeedMultiplier, written, MovementSpeedSlot))
            p.MaxSpeedMultiplier = written[MovementSpeedSlot] = p.MaxSpeedMultiplier * (1f + value);
    }

    private static bool IsRewritten(float current, float[] written, int slot) => current != written[slot];

    private void SyncAILevelMultiplier()
    {
        if (AILevelMultiplier == null) return;
        AILevelMultiplier(BaseModel) = AILevelMultiplier(this);
    }

    private static AccessTools.FieldRef<AgentStatCalculateModel, float>? CreateAILevelMultiplierRef()
    {
        try
        {
            return AccessTools.FieldRefAccess<AgentStatCalculateModel, float>("_AILevelMultiplier");
        }
        catch (Exception e)
        {
            SmrLog.WarnOnce("SmrAgentStatCalculateModel.AILevelMultiplier", $"AgentStatCalculateModel._AILevelMultiplier not found; tournament AI difficulty ramp is not passed to the base model: {e.Message}");
            return null;
        }
    }
}
