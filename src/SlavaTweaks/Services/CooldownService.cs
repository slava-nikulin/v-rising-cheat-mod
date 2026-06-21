using ProjectM;
using Unity.Entities;

namespace SlavaTweaks.Services;

public static class CooldownService
{
    public const float CooldownMultiplier = 100f;
    public const float AttackSpeed = 10f;

    public const float DefaultCooldownRecoveryRate = 0f;
    public const float DefaultPrimaryCooldownRecoveryRate = 0f;
    public const float DefaultTravelCooldownRecoveryRate = 0f;
    public const float DefaultFeedCooldownRecoveryRate = 0f;
    public const float DefaultWeaponCooldownRecoveryRate = 0f;
    public const float DefaultSpellCooldownRecoveryRate = 0f;
    public const float DefaultUltimateCooldownRecoveryRate = 0f;

    public const float DefaultAbilityAttackSpeed = 1f;
    public const float DefaultPrimaryAttackSpeed = 1f;

    public static bool Enable(EntityManager entityManager, Entity character)
    {
        if (!entityManager.HasComponent<AbilityBar_Shared>(character))
        {
            return false;
        }

        AbilityBar_Shared abilityBar = entityManager.GetComponentData<AbilityBar_Shared>(character);

        abilityBar.CooldownRecoveryRate._Value = CooldownMultiplier;
        // abilityBar.PrimaryAttackSpeed._Value = AttackSpeed;

        entityManager.SetComponentData(character, abilityBar);
        return true;
    }

    public static bool Reset(EntityManager entityManager, Entity character)
    {
        if (!entityManager.HasComponent<AbilityBar_Shared>(character))
        {
            return false;
        }

        AbilityBar_Shared abilityBar = entityManager.GetComponentData<AbilityBar_Shared>(character);

        abilityBar.CooldownRecoveryRate._Value = DefaultCooldownRecoveryRate;
        // abilityBar.PrimaryCooldownRecoveryRate._Value = DefaultPrimaryCooldownRecoveryRate;
        // abilityBar.TravelCooldownRecoveryRate._Value = DefaultTravelCooldownRecoveryRate;
        // abilityBar.FeedCooldownRecoveryRate._Value = DefaultFeedCooldownRecoveryRate;
        // abilityBar.WeaponCooldownRecoveryRate._Value = DefaultWeaponCooldownRecoveryRate;
        // abilityBar.SpellCooldownRecoveryRate._Value = DefaultSpellCooldownRecoveryRate;
        // abilityBar.UltimateCooldownRecoveryRate._Value = DefaultUltimateCooldownRecoveryRate;

        // abilityBar.AbilityAttackSpeed._Value = DefaultAbilityAttackSpeed;
        // abilityBar.PrimaryAttackSpeed._Value = DefaultPrimaryAttackSpeed;

        entityManager.SetComponentData(character, abilityBar);
        return true;
    }

    public static bool IsEnabled(EntityManager entityManager, Entity character)
    {
        if (!entityManager.HasComponent<AbilityBar_Shared>(character))
        {
            return false;
        }

        AbilityBar_Shared abilityBar = entityManager.GetComponentData<AbilityBar_Shared>(character);

        return abilityBar.CooldownRecoveryRate._Value > DefaultCooldownRecoveryRate;
    }
}