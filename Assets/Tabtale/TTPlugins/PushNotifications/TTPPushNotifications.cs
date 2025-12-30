#if TTP_PUSH_NOTIFICATIONS
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

namespace Tabtale.TTPlugins 
{
    public class TTPPushNotifications 
    {
        private const string POST_NOTIFICATIONS_PERMISSION_NAME = "android.permission.POST_NOTIFICATIONS";
        
        public static event System.Action PermissionDeniedCallback;
        public static event System.Action PermissionGrantedCallback;
        
        public static event System.Action<string> PushNotificationUsedCallback;
        
        private static System.Action<bool> _onCompletionCallback;
        
		private static void PermissionDenied(string permissionName) 
		{
    		Debug.Log("TTPPushNotifications::OnPermissionDenied: Permission denied for " + permissionName);
		    if (_onCompletionCallback != null)
		    {
			    _onCompletionCallback.Invoke(false);
			    _onCompletionCallback = null;
		    }
		    else if (PermissionDeniedCallback != null)
		    {
			    PermissionDeniedCallback();
		    }
		}

		private static void PermissionGranted(string permissionName)
		{
    		Debug.Log("TTPPushNotifications::OnPermissionGranted: Permission granted for " + permissionName);
		    if (_onCompletionCallback != null)
		    {
			    _onCompletionCallback.Invoke(true);
			    _onCompletionCallback = null;
		    }
		    else if (PermissionGrantedCallback != null)
		    {
			    PermissionGrantedCallback();
		    }
		}

		private static void PermissionDeniedAndDontAskAgain(string permissionName)
		{
    		Debug.Log("TTPPushNotifications::OnPermissionDeniedAndDontAskAgain: Permission denied and don't ask again for " + permissionName);
		    if (PermissionDeniedCallback != null)
		    {
			    PermissionDeniedCallback();
		    }
		}

#if UNITY_IOS && !UNITY_EDITOR && !TTP_DEV_MODE
    	[DllImport("__Internal")]
    	private static extern void ttpNotificationHasUserAuthorizedPermission();
    
    	[DllImport("__Internal")]
    	private static extern void ttpNotificationRequestPermission();
#endif
        
        public static void HasUserAuthorizedPermission(System.Action<bool> onCompletion)
        {
	        Debug.Log("TTPPushNotifications::HasUserAuthorizedPermission: ");
#if UNITY_ANDROID && !UNITY_EDITOR
            onCompletion.Invoke(Permission.HasUserAuthorizedPermission(POST_NOTIFICATIONS_PERMISSION_NAME));
#elif UNITY_IOS && !UNITY_EDITOR && !TTP_DEV_MODE
			_onCompletionCallback = onCompletion;
            ttpNotificationHasUserAuthorizedPermission();
#else
	        Debug.Log("TTPPushNotifications::HasUserAuthorizedPermission:No permission check needed in editor or TTP_DEV_MODE");
	        onCompletion.Invoke(true);
#endif
        }

        public static void AskPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(POST_NOTIFICATIONS_PERMISSION_NAME))
            {
                Debug.Log("TTPPushNotifications: User has already authorized permission for push notifications.");
                PermissionGranted("Push Notifications");
                return;
            }

            var callbacks = new PermissionCallbacks();
            callbacks.PermissionDenied += PermissionDenied;
            callbacks.PermissionGranted += PermissionGranted;
            callbacks.PermissionDeniedAndDontAskAgain += PermissionDeniedAndDontAskAgain;
            Permission.RequestUserPermission(POST_NOTIFICATIONS_PERMISSION_NAME, callbacks);
#elif UNITY_IOS && !UNITY_EDITOR && !TTP_DEV_MODE
            ttpNotificationRequestPermission();
#endif
        }

        [Preserve]
        public class PushNotificationsDelegate : MonoBehaviour
        {
	        public void OnPermissionGranted()
	        {
		        Debug.Log("PushNotificationsDelegate::OnPermissionGranted: ");
		        PermissionGranted("Push Notifications");
	        }
	        
	        public void OnPermissionDenied()
	        {
		        Debug.Log("PushNotificationsDelegate::OnPermissionDenied: ");
		        PermissionDenied("Push Notifications");
	        }
	        
	        public void OnPushNotificationUsed(string message)
	        {
		        Debug.Log("PushNotificationsDelegate::OnPushNotificationUsed: " + message);
		        if (PushNotificationUsedCallback != null)
		        {
			        PushNotificationUsedCallback.Invoke(message);
		        }
	        }
        }
    }
}
#endif // TTP_ANALYTICS