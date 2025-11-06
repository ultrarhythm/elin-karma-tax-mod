using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace karmaMod
{
    [BepInPlugin("dingus.KarmaOnTax", "Get karma for paying tax", "1.0")]
    public class Plugin : BaseUnityPlugin
    {

        internal static new ManualLogSource Logger;
        private void Start()
        {
            Logger = base.Logger;
            Logger.LogInfo("karmahaxx loaded");
            Logger.LogInfo("Attempting patch...");
            try
            {
                var h = new Harmony("dingus.KarmaOnTax");
                h.PatchAll();
                Logger.LogInfo("Patch successful!");
            }
            catch (Exception ex)
            {
                Logger.LogInfo($"Patch failed: {ex}");
            }
        }
    }

    [HarmonyPatch]
    internal class patchTaxes
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(InvOwnerDeliver), nameof(InvOwnerDeliver.PayBill))]
        internal static void giveKarma()
        {
            EClass.player.ModKarma(20);
        }
    }
}
