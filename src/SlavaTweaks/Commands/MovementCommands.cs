using SlavaTweaks.Services;
using Unity.Entities;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class MovementCommands
{
    [Command("s-speed", description: "Set movement speed multiplier; use 1 to restore", adminOnly: false)]
    public void SetSpeed(ChatCommandContext ctx, float multiplier)
    {
        if (multiplier <= 0f || multiplier > 10f)
        {
            ctx.Reply("Multiplier must be > 0 and <= 10.");
            return;
        }

        Entity character = ctx.Event.SenderCharacterEntity;
        SpeedResult result = MovementSpeedService.SetSpeed(character, multiplier);
        ctx.Reply(result.Message);
    }
}
