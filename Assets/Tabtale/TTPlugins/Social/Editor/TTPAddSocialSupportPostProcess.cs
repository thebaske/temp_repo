#if UNITY_IOS && CRAZY_LABS_CLIK && TTP_SOCIAL
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace Tabtale.TTPlugins
{
    public class TTPAddSocialSupportPostProcess
    {
        [PostProcessBuild(40040)]
        public static void OnPostProcessBuild(BuildTarget buildTarget, string buildPath)
        {
            Debug.Log("TTPAddSocialSupportPostProcess::");
            
#if CRAZY_LABS_CLIK
            var social = TTPUtils.ReadStreamingAssetsFile("ttp/configurations/social.json");
            if (string.IsNullOrEmpty(social))
            {
                Debug.Log("TTPAddSocialSupportPostProcess:OnPostProcessBuild: social.json is null or empty returning and not adding the capability");
                return;
            }

            var configuration = TTPJson.Deserialize(social) as Dictionary<string, object>;
            if (configuration == null)
            {
                Debug.Log("TTPAddSocialSupportPostProcess:OnPostProcessBuild: social.json json serialization failed, please check your json structure, returning and not adding the capability");
                return;
            }

            if (!configuration.ContainsKey("included") ||
                configuration["included"] is not bool
               )
            {
                Debug.Log("TTPAddSocialSupportPostProcess:OnPostProcessBuild: social.json does not contain key included, value is null or is not bool of objects, returning and not adding the capability");
                return ;
            }

            bool included = (bool)configuration["included"];
            if (!included)
            {
                Debug.Log("TTPAddSocialSupportPostProcess:OnPostProcessBuild: social.json included false, returning and not adding the capability");
                return;
            }
            Debug.Log("TTPAddSocialSupportPostProcess:OnPostProcessBuild: will try to add the game center capability");
#endif
            
            AddGameCenterCapability(buildPath);
        }
        
        static void AddGameCenterCapability(string buildPath)
        {
            string projPath = PBXProject.GetPBXProjectPath(buildPath);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);
        
            string targetGuid = proj.GetUnityMainTargetGuid();

            string entitlementsFileName = PlayerSettings.productName + ".entitlements";
            AddEntitlementsFile(buildPath, proj, targetGuid);

            proj.AddCapability(targetGuid, PBXCapabilityType.GameCenter, entitlementsFileName);

            proj.WriteToFile(projPath);

            Debug.Log("TTPAddSocialPostProcess::Social capability added to Xcode project");
        }
        
        static void AddEntitlementsFile(string buildPath, PBXProject proj, string targetGuid)
        {
            string entitlementsFileName = PlayerSettings.productName + ".entitlements";
            string entitlementsPath = Path.Combine(buildPath, entitlementsFileName);
        
            PlistDocument entitlements = new PlistDocument();
            if (File.Exists(entitlementsPath))
            {
                entitlements.ReadFromFile(entitlementsPath);
            }
            
            PlistElementDict rootDict = entitlements.root;
            
            rootDict.SetBoolean("com.apple.developer.game-center", true);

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