using MegaCrit.Sts2.Core.Commands;

namespace Zed.ZedCode.Extensions;

public static class AudioHelper
{
    private static readonly Random rng = new Random();

    private static readonly string[] attackSfx =
    {
        "res://Zed/sounds/attack_1.wav",
        "res://Zed/sounds/attack_2.wav",
        "res://Zed/sounds/attack_3.wav",
    };
    
    private static readonly string[] damagedSfx =
    {
        "res://Zed/sounds/hit_high_1.wav",
        "res://Zed/sounds/hit_low_1.wav",
        "res://Zed/sounds/hit_low_2.wav",
    };

    private static readonly string[] victorySfx =
    {
        "res://Zed/sounds/win_1.wav",
        "res://Zed/sounds/win_2.wav",
        "res://Zed/sounds/win_3.wav",
        "res://Zed/sounds/win_4.wav",
    };

    private static readonly string[] gameoverSfx =
    {
        "res://Zed/sounds/gameover_1.wav"
    };
    
    private static readonly string[] phraseSfx =
    {
        "res://Zed/sounds/phrase_1.wav",
        "res://Zed/sounds/phrase_2.wav",
        "res://Zed/sounds/phrase_3.wav",
        "res://Zed/sounds/phrase_4.wav",
        "res://Zed/sounds/phrase_5.wav",
        "res://Zed/sounds/phrase_7.wav",
        "res://Zed/sounds/phrase_8.wav",
        "res://Zed/sounds/phrase_9.wav",
    };
    
    private static readonly string[] transformSfx =
    {
        "res://Zed/sounds/transform_1.wav",
        "res://Zed/sounds/transform_2.wav",
    };
    
    public static void PlayRandomAttack()
    {
        PlayRandom(attackSfx);
    }
    
    public static void PlayRandomTransform()
    {
        PlayRandom(transformSfx);
    }

    public static void PlayRandomPhrase()
    {
        PlayRandom(phraseSfx);
    }
    
    public static void PlayRandomDamaged()
    {
        PlayRandom(damagedSfx);
    }

    public static void PlayRandomGameover()
    {
        PlayRandom(gameoverSfx);
    }
    
    public static void PlayRandomVictory()
    {
        PlayRandom(victorySfx);
    }

    public static void PlayRandom(string[] pool)
    {
        if (!ZedConfig.EnableVoice)
            return;
        int index = rng.Next(pool.Length);
        SfxCmd.Play(pool[index], 0.7f);
    }
}
