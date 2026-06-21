using SlavaTweaks.Services;
using Unity.Entities;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class GodCommands
{
    [Command("s-god", description: "Toggle damage ignore mode", adminOnly: false)]
    public void God(ChatCommandContext ctx, string mode = "toggle")
    {
        Entity character = ctx.Event.SenderCharacterEntity;

        bool enabled = mode.Trim().ToLowerInvariant() switch
        {
            "on" => GodService.Set(character, true),
            "1" => GodService.Set(character, true),
            "true" => GodService.Set(character, true),

            "off" => GodService.Set(character, false),
            "0" => GodService.Set(character, false),
            "false" => GodService.Set(character, false),

            _ => GodService.Toggle(character)
        };

        ctx.Reply($"God mode: {(enabled ? "ON" : "OFF")}");
    }
}