using BepInEx;
using HarmonyLib;

namespace PulsarSkipIntro
{
    [BepInPlugin("com.pulsar.skipintro", "Pulsar Skip Intro", "1.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            Logger.LogInfo("Pulsar Skip Intro loaded successfully.");
            new Harmony("com.pulsar.skipintro").PatchAll();
        }
    }

    [HarmonyPatch(typeof(PLIntro), "Update")]
    internal class SkipPatch
    {
        private static readonly AccessTools.FieldRef<PLIntro, bool> m_LevelLoadRequestMade =
            AccessTools.FieldRefAccess<PLIntro, bool>("LevelLoadRequestMade");

        private static readonly AccessTools.FieldRef<PLGlobal, bool> m_SteamCloudSyncComplete =
            AccessTools.FieldRefAccess<PLGlobal, bool>("InitialSteamCloudSyncComplete_AIData");

        private static bool IsSystemReady =>
            PLGlobal.Instance != null &&
            PLNetworkManager.Instance != null &&
            PLLocalize.Instance != null &&
            PLUIMainMenu.Instance != null &&
            PLUIPawnAppearanceMenu.Instance != null &&
            PLLocalize.LanguageVersionCurrent > 0f &&
            m_SteamCloudSyncComplete(PLGlobal.Instance);

        static bool Prefix(PLIntro __instance)
        {
            if (m_LevelLoadRequestMade(__instance))
                return false;

            if (!IsSystemReady)
                return true;

            m_LevelLoadRequestMade(__instance) = true;
            PLGlobal.IntroFinished = true;

            if (PLLoader.Instance != null)
                PLLoader.Instance.LoadThis(new PLLoadRequest(PLGlobal.MainMenuLevelID));

            return false;
        }
    }
}