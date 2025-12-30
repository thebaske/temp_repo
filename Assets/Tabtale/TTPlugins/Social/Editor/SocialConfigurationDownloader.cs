#if !CRAZY_LABS_CLIK
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Tabtale.TTPlugins
{
    [InitializeOnLoad]
    public class SocialConfigurationDownloader
    {
        private const string SOCIAL_URL_ADDITION = "/social/";
        private const string SOCIAL_JSON_FN = "social";

        static SocialConfigurationDownloader()
        {
            TTPMenu.OnDownloadConfigurationCommand += DownloadConfiguration;
        }

        private static void DownloadConfiguration(string domain, string store)
        {
            string url = domain + SOCIAL_URL_ADDITION + store + "/" + PlayerSettings.applicationIdentifier;
            bool result = TTPMenu.DownloadConfiguration(url, SOCIAL_JSON_FN);
            if (!result)
            {
                Debug.LogWarning("SocialConfigurationDownloader:: DownloadConfiguration: failed to download configuration.");
            }

        }
    }
}
#endif