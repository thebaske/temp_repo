#if TTP_SOCIAL
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Scripting;
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Tabtale.TTPlugins
{
    /// <summary>
    /// This class provides storing score and achivements in Apple Game Center and Google Play Games
    /// </summary>
    public class TTPSocial
    {
        private static SocialNotConnectedCanvas _notConnectedCanvas;

        private static event System.Action<bool> _onSignIn;

        private static event System.Action _onSignOut;

        /// <summary>
        /// Sign in Apple Game Center or Google Play Games service
        /// </summary>
        /// <param name="force">Forcing signing in to the service</param>
        /// <param name="onSignInAction">Callback for results of sign in</param>
        public static void SignIn(bool force, System.Action<bool> onSignInAction) {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::SignIn: Amazon STUB");
            return;
#endif
            if (TTPCore.IsConnectedToTheInternet())
            {
                _onSignIn = onSignInAction;
                if (Impl != null)
                    Impl.SignIn(force);
                else if (_onSignIn != null)
                    _onSignIn.Invoke(false);
            }
            else if (force)
            {
                InformNoInternet();
            }

        }

        /// <summary>
        /// Sign out Apple Game Center or Google Play Games service
        /// </summary>
        /// <param name="onSignOutAction">Callback for tracking results of sign in</param>
        public static void SignOut(System.Action onSignOutAction) {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::SignOut: Amazon STUB");
            return;
#endif
            if (TTPCore.IsConnectedToTheInternet())
            {
                _onSignOut = onSignOutAction;
                if (Impl != null)
                    Impl.SignOut();
                else if (_onSignOut != null)
                    _onSignOut.Invoke();
            }
            else
            {
                InformNoInternet();
            }
        }

        /// <summary>
        /// Define that user is signed in
        /// </summary>
        /// <returns>True - if user is signed in</returns>
        public static bool IsSignedIn()
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::IsSignedIn: Amazon STUB");
            return false;
#endif
            if(Impl != null)
            {
                return Impl.IsSignedIn();
            }
            return false;
        }

        /// <summary>
        /// Define that signin button should be shown
        /// </summary>
        /// <returns>True - if signin button should be shown</returns>
        public static bool ShouldShowSignInButton()
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::ShouldShowSignInButton: Amazon STUB");
            return false;
#endif
            if (Impl != null)
                return Impl.ShouldShowSignInButton();
            return false;
        }

        /// <summary>
        /// Store plater score on the leaderboard
        /// </summary>
        /// <param name="score">Current game score value</param>
        /// <param name="leaderboardId">Leaderboard ID</param>
        public static void SetPlayerScore(long score, string leaderboardId)
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::SetPlayerScore: Amazon STUB");
            return;
#endif
            if(Impl != null)
                Impl.SetPlayerScore(score, leaderboardId);
        }

        /// <summary>
        /// Show leaderboard view 
        /// </summary>
        /// <param name="leaderboardId">Leaderboard ID</param>
        public static void ShowLeaderboard(string leaderboardId) 
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::ShowLeaderboard: Amazon STUB");
            return;
#endif
            if (Impl != null)
            {
                if (!TTPCore.IsConnectedToTheInternet() && !IsSignedIn())
                {
                    InformNoInternet();
                }
                else
                {
                    Impl.ShowLeaderboard(leaderboardId);
                }
            }
        }

        /// <summary>
        /// Store game progress for achievement
        /// </summary>
        /// <param name="achievementId">Achievement ID</param>
        /// <param name="progress">Current game progress</param>
        public static void ReportProgress(string achievementId, double progress) 
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::ReportProgress: Amazon STUB");
            return;
#endif
            if (Impl != null)
                Impl.ReportProgress(achievementId, progress);
        }

        /// <summary>
        /// Show achievements view
        /// </summary>
        public static void ShowAchievements() 
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::ShowAchievements: Amazon STUB");
            return;
#endif
            if (Impl != null)
            {
                if (!TTPCore.IsConnectedToTheInternet() && !IsSignedIn())
                {
                    InformNoInternet();
                }
                else
                {
                    Impl.ShowAchievements();
                }
            }
        }

        /// <summary>
        /// Remove all achievements
        /// </summary>
        public static void ResetAllAchievements()
        {
#if UNITY_ANDROID && TTP_ANDROID_STORE_AMAZON
            Debug.Log("TTPSocial::ResetAllAchievements: Amazon STUB");
            return;
#endif
            if (Impl != null)
                Impl.ResetAllAchievements();
        }

        static void InformNoInternet()
        {
            Debug.Log("TTPSocial::InformNoInternet:");
            UnityEngine.Object noConnectionCanvasResource = Resources.Load("SocialNotConnectedCanvas");
            if (noConnectionCanvasResource != null)
            {
                GameObject go = (GameObject)UnityEngine.Object.Instantiate(noConnectionCanvasResource);
                _notConnectedCanvas = go.GetComponent<SocialNotConnectedCanvas>();
            }
        }
        
        [Preserve]
        static bool HandleAndroidBackPressed()
        {
            bool handled = false;
            if (_notConnectedCanvas != null)
            {
                _notConnectedCanvas.OnClickClose();
                handled = true;
            }
            return handled;
        }

        private interface ITTPSocial
        {
            void SignIn(bool force);
            void SignOut();
            bool IsSignedIn();
            bool ShouldShowSignInButton();
            void SetPlayerScore(long score, string leaderboardId);
            void ShowLeaderboard(string leaderboardId);
            void ReportProgress(string achievementId, double progress);
            void ShowAchievements();
            void ResetAllAchievements();
        }

        private static ITTPSocial _impl;
        private static ITTPSocial Impl
        {
            get
            {
                if (_impl == null)
                {
                    if (TTPCore.DevMode)
                    {
                        _impl = new EditorImpl();
                    }
                    else if (UnityEngine.Application.platform == UnityEngine.RuntimePlatform.Android || 
                        UnityEngine.Application.platform == UnityEngine.RuntimePlatform.IPhonePlayer)
                    {
#if UNITY_ANDROID
                        _impl = new AndroidImpl();
#endif
#if UNITY_IOS && !TTP_DEV_MODE
                        _impl = new IosImpl();
#endif

                    }
                    else
                    {
#if UNITY_EDITOR
                        _impl = new EditorImpl();
#endif
                    }
                }
                if (_impl == null)
                {
                    Debug.LogError("TTPSocial::Impl: failed to create native impl");
                }
                return _impl;
            }
        }

#if UNITY_ANDROID
        private class AndroidImpl : ITTPSocial
        {
            private const string SERVICE_GET_METHOD = "getSocial";

            private AndroidJavaObject _serviceJavaObject;
            private AndroidJavaObject ServiceJavaObject
            {
                get
                {
                    if (_serviceJavaObject == null)
                    {
                        _serviceJavaObject = ((TTPCore.ITTPCoreInternal)TTPCore.Impl).GetServiceJavaObject(SERVICE_GET_METHOD);
                    }
                    if (_serviceJavaObject == null)
                        Debug.LogError("TTPSocial::AndroidImpl: failed to get native instance.");
                    return _serviceJavaObject;
                }
            }

            public bool IsSignedIn()
            {
                if (ServiceJavaObject != null)
                {
                    return ServiceJavaObject.Call<bool>("isSignedIn");
                }
                return false;
            }

            public void ReportProgress(string achievementId, double progress)
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("reportProgress", new object[] { achievementId, progress });
            }

            public void SetPlayerScore(long score, string leaderboardId)
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("setPlayerScore", new object[] { score, leaderboardId });
            }

            public bool ShouldShowSignInButton()
            {
                if (ServiceJavaObject != null)
                {
                    return ServiceJavaObject.Call<bool>("shouldShowSignInButton");
                }
                return false;
            }

            public void ShowAchievements()
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("showAchievements");
            }

            public void ShowLeaderboard(string leaderboardId)
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("showLeaderboard", new object[] { leaderboardId });
            }

            public void SignIn(bool force)
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("signIn", new object[] { force });
            }

            public void SignOut()
            {
                if (ServiceJavaObject != null)
                    ServiceJavaObject.Call("signOut");
            }

            public void ResetAllAchievements()
            {
                Debug.LogError("TTPSocial::AndroidImpl: ResetAllAchievements not implemented.");
            }
        }
#endif
#if UNITY_IOS && !TTP_DEV_MODE
        private class IosImpl : ITTPSocial
        {
            // Connect to Game Center

            [DllImport("__Internal")]
            private static extern void ttpSocialSignIn(bool force);

            [DllImport("__Internal")]
            private static extern void ttpSocialSignOut();

            [DllImport("__Internal")]
            private static extern bool ttpSocialIsSignedIn();

            [DllImport("__Internal")]
            private static extern bool ttpSocialShouldShowSignInButton();

            public void SignIn(bool force)
            {
                Debug.Log("TTPSocial::IosImpl:SignIn:force=" + force);
                ttpSocialSignIn(force);
            }

            public void SignOut()
            {
                Debug.Log("TTPSocial::IosImpl:SignOut:");
                ttpSocialSignOut();
            }
            
            public bool IsSignedIn()
            {
                Debug.Log("TTPSocial::IosImpl:IsSignedIn:");
                return ttpSocialIsSignedIn();
            }

            public bool ShouldShowSignInButton()
            {
                Debug.Log("TTPSocial::IosImpl:ShouldShowSignInButton:");
                return ttpSocialShouldShowSignInButton();
            }

            // Leaderboards

            [DllImport("__Internal")]
            private static extern void ttpSocialSetPlayerScore(long score, string leaderboardId);

            [DllImport("__Internal")]
            private static extern void ttpSocialShowLeaderboard(string leaderboardId);

            public void SetPlayerScore(long score, string leaderboardId)
            {
                Debug.Log("TTPSocial::IosImpl:SetPlayerScore:leaderboardId=" + leaderboardId);
                ttpSocialSetPlayerScore(score, leaderboardId);
            }

            public void ShowLeaderboard(string leaderboardId)
            {
                Debug.Log("TTPSocial::IosImpl:ShowLeaderboard:leaderboardId=" + leaderboardId);
                ttpSocialShowLeaderboard(leaderboardId);
            }

            // Achievements

            [DllImport("__Internal")]
            private static extern void ttpSocialReportProgress(string achievementId, double progress);

            [DllImport("__Internal")]
            private static extern void ttpSocialShowAchievements();

            [DllImport("__Internal")]
            private static extern void ttpSocialResetAllAchievements();

            public void ReportProgress(string achievementId, double progress)
            {
                Debug.Log("TTPSocial::IosImpl:ReportProgress:achievementId=" + achievementId);
                ttpSocialReportProgress(achievementId, progress);
            }

            public void ShowAchievements()
            {
                Debug.Log("TTPSocial::IosImpl:ShowAchievements:");
                ttpSocialShowAchievements();
            }

            public void ResetAllAchievements()
            {
                Debug.Log("TTPSocial::IosImpl:ResetAllAchievements:");
                ttpSocialResetAllAchievements();
            }

        }
#endif
        //#if UNITY_EDITOR
        private class EditorImpl : ITTPSocial
        {
            public bool IsSignedIn()
            {
                return false;
            }

            public void ReportProgress(string achievementId, double progress)
            {

            }

            public void SetPlayerScore(long score, string leaderboardId)
            {

            }

            public bool ShouldShowSignInButton()
            {
                return true;
            }

            public void ShowAchievements()
            {

            }

            public void ResetAllAchievements()
            {

            }

            public void ShowLeaderboard(string leaderboardId)
            {

            }

            public void SignIn(bool force)
            {
                if (_onSignIn != null)
                    _onSignIn.Invoke(false);
            }

            public void SignOut()
            {
                if (_onSignOut != null)
                    _onSignOut.Invoke();
            }
        }
        //#endif

        /// <summary>
        /// This class provides notifications about changes using events. 
        /// Add this class as a unity component for compatibility with SendUnityMessage.
        /// </summary>
        [Preserve]
        public class SocialDelegate : MonoBehaviour
        {

            public void OnSocialSignInSuccess(string message)
            {
                if(_onSignIn != null)
                    _onSignIn.Invoke(true);
            }

            public void OnSocialSignInFail(string message)
            {
                if(_onSignIn != null)
                    _onSignIn.Invoke(false);
            }

            public void OnSocialSignOut(string message)
            {
                if(_onSignOut != null)
                    _onSignOut.Invoke();
            }
        }
    }
}
#endif