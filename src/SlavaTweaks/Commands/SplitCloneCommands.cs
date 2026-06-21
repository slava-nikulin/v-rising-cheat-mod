using SlavaTweaks.Services;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class SplitCloneCommands
{
    [Command("s-split", description: "Toggle split stack cloning", adminOnly: false)]
    public void Split(ChatCommandContext ctx, string mode = "toggle")
    {
        bool enabled = mode.Trim().ToLowerInvariant() switch
        {
            "on" => SplitCloneService.Set(true),
            "1" => SplitCloneService.Set(true),
            "true" => SplitCloneService.Set(true),

            "off" => SplitCloneService.Set(false),
            "0" => SplitCloneService.Set(false),
            "false" => SplitCloneService.Set(false),

            _ => SplitCloneService.Toggle()
        };

        ctx.Reply($"Split clone: {(enabled ? "ON" : "OFF")}");
    }
}