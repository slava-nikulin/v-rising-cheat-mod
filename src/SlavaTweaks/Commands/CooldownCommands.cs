using SlavaTweaks.Services;
using Unity.Entities;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class CooldownCommands
{
    [Command("s-cd", description: "Toggle cooldown recovery x100", adminOnly: false)]
    public void Cooldown(ChatCommandContext ctx, string mode = "toggle")
    {
        Entity character = ctx.Event.SenderCharacterEntity;

        if (!TryGetServerEntityManager(out EntityManager entityManager))
        {
            ctx.Reply("Server ECS world is not available.");
            return;
        }

        string normalized = mode.Trim().ToLowerInvariant();

        if (normalized is "on" or "1" or "true")
        {
            if (!CooldownService.Enable(entityManager, character))
            {
                ctx.Reply("Character has no AbilityBar_Shared component.");
                return;
            }

            ctx.Reply("Cooldown recovery: x100");
            return;
        }

        if (normalized is "off" or "0" or "false" or "reset")
        {
            if (!CooldownService.Reset(entityManager, character))
            {
                ctx.Reply("Character has no AbilityBar_Shared component.");
                return;
            }

            ctx.Reply("Cooldown recovery reset to defaults.");
            return;
        }

        if (CooldownService.IsEnabled(entityManager, character))
        {
            CooldownService.Reset(entityManager, character);
            ctx.Reply("Cooldown recovery reset to defaults.");
        }
        else
        {
            CooldownService.Enable(entityManager, character);
            ctx.Reply("Cooldown recovery: x100");
        }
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