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
            var h = new Harmony("dingus.KarmaOnTax");
            h.PatchAll();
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
        /*
                I feel so goddamn stupid after figuring this out bruh
                I tried to modify the TryPayBill method n I was wondering why ts not working
                TryPayBill is the method to DELIVER UR TAXES TO YOUR HOME / PAY FROM BANK ACCOUNT
                NOT THE ACTUAL SYSTEM FOR PAYING OFF TAX BILLS
                im worthless bro 
        */
    }
}
