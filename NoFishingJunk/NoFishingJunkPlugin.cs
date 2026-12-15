using System.Linq;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace NoFishingJunk;

[BepInAutoPlugin(id: "alphalul.NoFishingJunk", name: "NoFishingJunk", version: "1.0.0")]
public partial class NoFishingJunkPlugin : BaseUnityPlugin
{
    private readonly Harmony _harmony = new(Id);
    private void Awake()
    {
        _harmony.PatchAll();
    }
}

[HarmonyPatch]
internal class Patches
{
    [HarmonyPatch(typeof(ReelbugSource), nameof(ReelbugSource.Awake))]
    [HarmonyPostfix]
    private static void ReelBugSource_AwakePostfix(ReelbugSource __instance)
    {
        ReelbugGroup.ReelbugProbability[] reelbugsArray = __instance.reelbugGroup.reelbugGroup
            .Where(p => p.Reelbug.catchDifficulty != Reelbug.CatchDifficulty.Junk).ToArray();
        if (reelbugsArray.Length == 0) return;
        __instance.reelbugGroup.reelbugGroup = reelbugsArray;
    }
}
