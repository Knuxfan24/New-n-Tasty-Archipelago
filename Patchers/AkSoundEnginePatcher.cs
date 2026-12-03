using System;
using static Ear2;

namespace NNT_Archipealgo.Patchers
{
    internal class AkSoundEnginePatcher
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(AkSoundEngine), "PostEvent", new Type[] { typeof(string), typeof(GameObject) })]
        static void GenocideLaugh(ref string in_pszEventName)
        {
            // If we're calling for Abe's "Oops" event and we're doing a genocide run, then swap it for the laugh event.
            if (in_pszEventName == "Play_vox_abe_oops")
                if ((long)Plugin.slotData["genocide"] != 0)
                    in_pszEventName = "Play_vox_abe_laugh";
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(Ear2), "PostWord", new Type[] { typeof(Word), typeof(Transform) })]
        static void GenocideLaugh(ref Word eWordSpoken)
        {
            // If we're calling for Abe's "Oops" event and we're doing a genocide run, then swap it for the laugh event.
            if (eWordSpoken == Word.AbeOops)
                if ((long)Plugin.slotData["genocide"] != 0)
                    eWordSpoken = Word.AbeLaugh;
        }
    }
}
