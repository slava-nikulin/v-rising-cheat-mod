using SlavaTweaks.Services;
using VampireCommandFramework;

namespace SlavaTweaks.Commands;

public class BloodQualityCommands
{
    [Command("s-blood", description: "Toggle forcing consumable mob blood quality to 100%", adminOnly: false)]
    public void Blood(ChatCommandContext ctx, string mode = "toggle")
    {
        bool enabled = mode.Trim().ToLowerInvariant() switch
        {
            "on" => BloodQualityService.Set(true),
            "1" => BloodQualityService.Set(true),
            "true" => BloodQualityService.Set(true),

            "off" => BloodQualityService.Set(false),
            "0" => BloodQualityService.Set(false),
            "false" => BloodQualityService.Set(false),

            _ => BloodQualityService.Toggle()
        };

        string state = enabled ? "ON" : "OFF";
        Plugin.Logger?.LogInfo($"[BloodQuality] Blood quality 100%: {state}");
        ctx.Reply($"Blood quality 100%: {state}");
    }
}
