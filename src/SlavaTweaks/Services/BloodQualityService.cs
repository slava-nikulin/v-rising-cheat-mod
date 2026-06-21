namespace SlavaTweaks.Services;

public static class BloodQualityService
{
    public const double ScanIntervalSeconds = 1.0;

    public static bool Enabled { get; private set; }

    public static bool Set(bool enabled)
    {
        Enabled = enabled;
        return Enabled;
    }

    public static bool Toggle()
    {
        Enabled = !Enabled;
        return Enabled;
    }
}
