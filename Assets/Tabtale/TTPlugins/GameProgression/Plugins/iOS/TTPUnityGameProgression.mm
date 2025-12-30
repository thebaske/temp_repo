//
//  TTPUnityGameProgression.m
//  Unity-iPhone
//
//  Created by Tabtale on 15/01/2019.
//

#import <Foundation/Foundation.h>
#import "TTPUnityServiceManager.h"
#import <TT_Plugins_Core/TTPICpeEventManager.h>

extern "C" {
    
    void ttpPopUpMgrSetLevel(int level)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIpopupMgr> popUpMgr = [serviceManager get:@protocol(TTPIpopupMgr)];
        if (popUpMgr != nil) {
            [popUpMgr setLevel:level];
        }
    }

    void ttpSetMissionCompletedId(const char* missionId)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPICpeEventManager> cpeEventManager = [serviceManager get:@protocol(TTPICpeEventManager)];
        NSString *idString = [NSString stringWithUTF8String:missionId];
        NSNumber *idNumber = @([idString integerValue]);

        if (cpeEventManager != nil) {
            [cpeEventManager setLevel:idNumber];
        }
    }
    
}
