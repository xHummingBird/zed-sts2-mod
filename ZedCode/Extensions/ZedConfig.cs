using BaseLib.Config;

namespace Zed.ZedCode.Extensions;

public sealed class ZedConfig : SimpleModConfig
{
    [ConfigSection("Audio")]
    public static bool EnableCustomBattleMusic { get; set; } = true;

    public static bool EnableCustomVictoryMusic { get; set; } = true;
    
    public static bool EnableVoice { get; set; } = true;
}