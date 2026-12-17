using BaseLib.Config;

namespace Three_Kingdoms.Scripts;

public sealed class ThreeKingdomsConfig : SimpleModConfig
{
    [ConfigHoverTip]
    public static bool EnableEvents { get; set; } = false;
}
