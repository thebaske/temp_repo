//
//  TTPUnityInterstitials.m
//  Unity-iPhone
//
//  Created by Tabtale on 17/12/2018.
//

#import <Foundation/Foundation.h>
#import "TTPUnityServiceManager.h"
#import <TT_Plugins_Core/TTPIpushNotifications.h>

extern "C" {

    void ttpNotificationRequestPermission()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIpushNotifications> pushNotificationsService = [serviceManager get:@protocol(TTPIpushNotifications)];

        if (pushNotificationsService != nil) {
            [pushNotificationsService requestPermission];
        }
    }
    
    void ttpNotificationHasUserAuthorizedPermission()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIpushNotifications> pushNotificationsService = [serviceManager get:@protocol(TTPIpushNotifications)];

        if (pushNotificationsService != nil) {
            [pushNotificationsService hasUserAuthorizedPermission];
        }
    }
}
