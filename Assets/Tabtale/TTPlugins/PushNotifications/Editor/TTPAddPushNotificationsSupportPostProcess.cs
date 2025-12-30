#if UNITY_IOS && TTP_PUSH_NOTIFICATIONS
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace Tabtale.TTPlugins
{
    public class TTPAddPushNotificationsSupportPostProcess
    {
        [PostProcessBuild(40041)]
        public static void OnPostProcessBuild(BuildTarget buildTarget, string buildPath)
        {
            Debug.Log("TTPAddPushNotificationsSupportPostProcess::");
            
#if CRAZY_LABS_CLIK
            var pushNotifications = TTPUtils.ReadStreamingAssetsFile("ttp/configurations/pushNotifications.json");
            if (string.IsNullOrEmpty(pushNotifications))
            {
                Debug.Log("TTPAddPushNotificationsSupportPostProcess:OnPostProcessBuild: pushNotifications.json is null or empty returning and not adding the capability");
                return;
            }

            var configuration = TTPJson.Deserialize(pushNotifications) as Dictionary<string, object>;
            if (configuration == null)
            {
                Debug.Log("TTPAddPushNotificationsSupportPostProcess:OnPostProcessBuild: pushNotifications.json json serialization failed, please check your json structure, returning and not adding the capability");
                return;
            }

            if (!configuration.ContainsKey("included") ||
                configuration["included"] is not bool
               )
            {
                Debug.Log("TTPAddPushNotificationsSupportPostProcess:OnPostProcessBuild: pushNotifications.json does not contain key included, value is null or is not bool of objects, returning and not adding the capability");
                return ;
            }

            bool included = (bool)configuration["included"];
            if (!included)
            {
                Debug.Log("TTPAddPushNotificationsSupportPostProcess:OnPostProcessBuild: pushNotifications.json included false, returning and not adding the capability");
                return;
            }
            Debug.Log("TTPAddPushNotificationsSupportPostProcess:OnPostProcessBuild: will try to add the push notifications capability");
#endif
            
            AddPushNotificationCapability(buildPath);
        }
        
        static void AddPushNotificationCapability(string buildPath)
        {
            string projPath = PBXProject.GetPBXProjectPath(buildPath);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);
        
            string targetGuid = proj.GetUnityMainTargetGuid();

            string entitlementsFileName = PlayerSettings.productName + ".entitlements";
            AddEntitlementsFile(buildPath, proj, targetGuid);

            proj.AddCapability(targetGuid, PBXCapabilityType.GameCenter, entitlementsFileName);

            proj.WriteToFile(projPath);

            Debug.Log("TTPAddPushNotificationsSupportPostProcess::Push Notifications capability added to Xcode project");
        }
        
        static void AddEntitlementsFile(string buildPath, PBXProject proj, string targetGuid)
        {
            string entitlementsFileName = PlayerSettings.productName + ".entitlements";
            string entitlementsPath = Path.Combine(buildPath, entitlementsFileName);

            // Read existing entitlements if present instead of overwriting
            PlistDocument entitlements = new PlistDocument();
            if (File.Exists(entitlementsPath))
            {
                entitlements.ReadFromFile(entitlementsPath);
            }

            PlistElementDict rootDict = entitlements.root;

            rootDict.SetString("aps-environment", "production");

            entitlements.WriteToFile(entitlementsPath);

            // Ensure the entitlements file is added to the project only once
            string entitlementsFileGuid = proj.FindFileGuidByProjectPath(entitlementsFileName);
            if (string.IsNullOrEmpty(entitlementsFileGuid))
            {
                entitlementsFileGuid = proj.AddFile(entitlementsFileName, entitlementsFileName);
            }

            // Ensure CODE_SIGN_ENTITLEMENTS points to the shared entitlements file (no duplicates)
            proj.SetBuildProperty(targetGuid, "CODE_SIGN_ENTITLEMENTS", entitlementsFileName);
        }
    }
}
#endif