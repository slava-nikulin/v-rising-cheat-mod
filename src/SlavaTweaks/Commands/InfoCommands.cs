using ProjectM;
using Unity.Entities;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class InfoCommands
{
    [Command("s-info", description: "Print current player entity info", adminOnly: false)]
    public void Info(ChatCommandContext ctx)
    {
        Entity character = ctx.Event.SenderCharacterEntity;
        Entity user = ctx.Event.SenderUserEntity;

        ctx.Reply($"Character Entity: {FormatEntity(character)}");
        ctx.Reply($"User Entity: {FormatEntity(user)}");

        if (!TryGetServerEntityManager(out EntityManager entityManager))
        {
            ctx.Reply("Server ECS world is not available.");
            return;
        }

        if (entityManager.HasComponent<PlayerCharacter>(character))
        {
            PlayerCharacter playerCharacter = entityManager.GetComponentData<PlayerCharacter>(character);

            ctx.Reply($"PlayerCharacter: yes");
            ctx.Reply($"Name: {playerCharacter.Name}");
            ctx.Reply($"PlayerCharacter.UserEntity: {FormatEntity(playerCharacter.UserEntity)}");
        }
        else
        {
            ctx.Reply("PlayerCharacter: no");
        }

        if (entityManager.HasComponent<Health>(character))
        {
            Health health = entityManager.GetComponentData<Health>(character);

            ctx.Reply($"Health: {health.Value}/{health.MaxHealth._Value}");
            ctx.Reply($"MaxRecoveryHealth: {health.MaxRecoveryHealth}");
            ctx.Reply($"IsDead: {health.IsDead}");
        }
        else
        {
            ctx.Reply("Health: no component");
        }

        if (entityManager.HasComponent<Movement>(character))
        {
            Movement movement = entityManager.GetComponentData<Movement>(character);

            ctx.Reply($"Movement.Speed: {movement.Speed._Value}");
            ctx.Reply($"AbilityCastSpeedMultiplier: {movement.AbilityCastSpeedMultiplier}");
        }
        else
        {
            ctx.Reply("Movement: no component");
        }
    }

    private static string FormatEntity(Entity entity)
    {
        return $"{entity.Index}:{entity.Version}";
    }

    private static bool TryGetServerEntityManager(out EntityManager entityManager)
    {
        foreach (World world in World.s_AllWorlds)
        {
            if (world.Name == "Server")
            {
                entityManager = world.EntityManager;
                return true;
            }
        }

        entityManager = default;
        return false;
    }
}
