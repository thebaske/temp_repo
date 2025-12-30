#if TTP_APPSFLYER
using System.Collections.Generic;
using UnityEngine;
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
    /// This class provides logging to AppsFlyer service
    /// </summary>
	public class TTPAppsFlyer
	{
		/// <summary>
		/// Event fired only the first time when we get the attribution data from the MMP, and only if the media source is not organic.
		/// Parameters: TTPAttributionData object which contains campaignId, mediaSource and campaignName.
		/// </summary>
		public static event System.Action<TTPAttributionData> OnInstallAttribution;

		/// <summary>
		/// Returns object of type TTPAttributionData which contains the campaignId, campaignName and the media source.
		/// The campaignId, campaignName and the mediaSource are returned only in case the mediaSource is not organic, otherwise they will be "NA"
		/// </summary>
		/// <returns></returns>
		public static TTPAttributionData GetAttributionData()
		{
			TTPLogger.Log("TTPAppsFlyer::GetAttributionData:");
			if (Impl != null)
				return Impl.GetAttributionData();
			return new TTPAttributionData();
		}

		private static IAppsFlyer _impl;
		private static IAppsFlyer Impl
		{
			get
			{
				if (_impl == null)
				{
					if (TTPCore.IncludedServices != null && !TTPCore.IncludedServices.appsFlyer)
					{
						_impl = new EditorImpl();
					}
					else if (TTPCore.DevMode)
                    {
                        _impl = new EditorImpl();
                    }
                    else if (UnityEngine.Application.platform == UnityEngine.RuntimePlatform.Android ||
						UnityEngine.Application.platform == UnityEngine.RuntimePlatform.IPhonePlayer)
					{
#if UNITY_ANDROID
						_impl = new AndroidImpl ();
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
					Debug.LogError("TTPAppsFlyer::Impl: failed to create native impl");
				}
				return _impl;
			}
		}

		/// <summary>
        /// Log events to AppsFlyer
        /// </summary>
        /// <param name="eventName">Name of event</param>
        /// <param name="eventParams">Parameters dictionary logging with event</param>
		public static void LogEvent(string eventName, IDictionary<string, object> eventParams)
		{
			TTPLogger.Log("TTPAppsFlyer::LogEvent:eventName=" + eventName);
			if (Impl != null)
				Impl.LogEvent(eventName, eventParams);
		}

		/// <summary>
		/// Private interface for methods
		/// </summary>
		private interface IAppsFlyer
		{
			void LogEvent (string eventName, IDictionary<string, object> eventParams);
			TTPAttributionData GetAttributionData();
		}



#if UNITY_IOS && !TTP_DEV_MODE

		private class IosImpl : IAppsFlyer
		{
			[DllImport("__Internal")]
			private static extern void ttpAppsFlyerLogEvent(string eventName, string eventParamsJson);

			[DllImport("__Internal")]
			private static extern string ttpGetAppsFlyerAttributionData();

			public void LogEvent(string eventName, IDictionary<string, object> eventParams)
			{
				ttpAppsFlyerLogEvent(eventName, eventParams != null ? TTPJson.Serialize(eventParams) : "{}");
			}

			public TTPAttributionData GetAttributionData()
			{
				var json = ttpGetAppsFlyerAttributionData();
				if (string.IsNullOrEmpty(json)) return new TTPAttributionData();
				return JsonUtilityWrapper.FromJson<TTPAttributionData>(json);
			}
		}

#endif



#if UNITY_ANDROID
		private class AndroidImpl : IAppsFlyer
		{
			private const string SERVICE_GET_METHOD = "getAppsFlyer";

			private AndroidJavaObject _serivceJavaObject;

			private AndroidJavaObject ServiceJavaObject
			{
				get
				{
					if (_serivceJavaObject == null)
					{
						_serivceJavaObject = ((TTPCore.ITTPCoreInternal)TTPCore.Impl).GetServiceJavaObject(SERVICE_GET_METHOD);
					}
					if (_serivceJavaObject == null) {
						Debug.LogError ("TTPAppsFlyer::AndroidImpl: failed to get AppsFlyer Tool native instance.");
					}
					return _serivceJavaObject;
				}
			}


			// methods for the native 

			public void LogEvent(string eventName, IDictionary<string, object> eventParams)
			{
				if (ServiceJavaObject != null)
				{
					ServiceJavaObject.Call("logEvent", eventName, eventParams != null ? TTPJson.Serialize(eventParams) : "{}");
				}
			}

			public TTPAttributionData GetAttributionData()
			{
				if (ServiceJavaObject != null)
				{
					string attributionJson = ServiceJavaObject.Call<string>("getAppsFlyerAttributionData");
					if (string.IsNullOrEmpty(attributionJson)) return new TTPAttributionData();
					return JsonUtilityWrapper.FromJson<TTPAttributionData>(attributionJson);
				}
				return new TTPAttributionData();
			}
		}

#endif


        //#if UNITY_EDITOR

        private class EditorImpl : IAppsFlyer
		{
			public void LogEvent (string eventName, IDictionary<string, object> eventParams)
			{
				string paramsStr = "";
				if(eventParams != null && eventParams.Count > 0)
				{
					paramsStr = TTPJson.Serialize(eventParams);
				}
				Debug.Log("TTPAppsFlyer::EditorImpl::LogEvent: eventName: " + eventName + "\neventParams: " + paramsStr);
			}

			public TTPAttributionData GetAttributionData()
			{
				return new TTPAttributionData();
			}
		}
        
        //#endif
        
        [Preserve]
        public class AppsFlyerDelegate : MonoBehaviour
        {
	        public void AppsFlyerInstallationReceived(string message)
	        {
		        Debug.Log("TTPAppsFlyer::AppsFlyerInstallationReceived: message=" + message);
		        if (OnInstallAttribution != null && message != null)
		        {
			        TTPAttributionData installationMessage = JsonUtilityWrapper.FromJson<TTPAttributionData>(message);
			        OnInstallAttribution.Invoke(installationMessage);
		        }
		        else
		        {
			        Debug.Log("TTPAppsFlyer::AppsFlyerInstallationReceived: No listeners for OnInstallAttribution event. Message: " + message + ". Please subscribe to this event before TTPCore.Init to receive installation ID updates.");
		        }
	        }
        }
	}
}
#endif