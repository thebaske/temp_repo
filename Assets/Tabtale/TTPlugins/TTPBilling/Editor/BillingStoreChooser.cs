#if UNITY_ANDROID && UIAP_INSTALLED && TTP_BILLING && UNITY_PURCHASING

using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.Purchasing;

namespace Tabtale.TTPlugins
{
    public class BillingStoreChooser : IPreprocessBuildWithReport
    {
        public int callbackOrder { get; }

        public void OnPreprocessBuild(BuildReport report)
        {
#if TTP_ANDROID_STORE_AMAZON
            Debug.Log("BillingStoreChooser::Setting Amazon App Store as target store");
            UnityPurchasingEditor.TargetAndroidStore(AppStore.AmazonAppStore);
#else
            Debug.Log("BillingStoreChooser::Setting Google Play as target store");
            UnityPurchasingEditor.TargetAndroidStore(AppStore.GooglePlay);
#endif
        }
    }
}

#endif