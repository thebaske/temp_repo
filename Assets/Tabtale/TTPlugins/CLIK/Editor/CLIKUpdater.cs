#if UNITY_ANDROID
using UnityEditor;
using UnityEngine;

namespace Tabtale.TTPlugins.CLIK.Editor
{
    public class CLIKUpdater : MonoBehaviour
    {
        private const string ClikVersionFile = "Assets/Tabtale/TTPlugins/version.txt";
        private const string ClikInstalledVersionFile = "Assets/Tabtale/TTPlugins/installed-version.txt";
        
        [InitializeOnLoadMethod]
        private static void CheckAndSetupClikAndroid()
        {
            if (!System.IO.File.Exists(ClikVersionFile))
            {
                Debug.LogWarning("CLIK version file not found - this means the CLIK package is either not installed or corrupted. Please reinstall CLIK."); 
                return;
            }
            var currentClikVersion = System.IO.File.ReadAllText(ClikVersionFile);
            var persistentVersion = "NA";
            if(System.IO.File.Exists(ClikInstalledVersionFile))
            {
                persistentVersion = System.IO.File.ReadAllText(ClikInstalledVersionFile);
            }
            if(persistentVersion != currentClikVersion)
            {
                Debug.Log("CLIK has been updated to version " + currentClikVersion + ", previous version = " + persistentVersion);
                CLIKConfiguration.ResolveAndroidDependencies();
                CLIKConfiguration.ResolverInvokeAndroidResolve();
                System.IO.File.WriteAllText(ClikInstalledVersionFile, currentClikVersion);
            }
        }
    }
}
#endif
