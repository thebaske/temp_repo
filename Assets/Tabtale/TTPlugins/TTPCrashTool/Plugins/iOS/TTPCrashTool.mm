//
//  TTPCrashTool.mm
//  Unity-iPhone
//
//  Created by TabTale on 10/01/2019.
//

#import "TTPUnityServiceManager.h"

    extern "C" {
        
        void ttpCrashToolAddBreadCrumb(const char* crumb){
            TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
            id<TTPIcrashTool> crashTool = [serviceManager get:@protocol(TTPIcrashTool)];
            if (crashTool != nil){
                [crashTool addBreadCrumb:[[NSString alloc] initWithUTF8String:crumb]];
            }
        }

        void ttpCrashToolSetUserId(const char* userId){
            TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
            id<TTPIcrashTool> crashTool = [serviceManager get:@protocol(TTPIcrashTool)];
            if (crashTool != nil){
                [crashTool setUserId:[[NSString alloc] initWithUTF8String:userId]];
            }
        }

        void ttpCrashToolLogException(const char* log, const char* stackTrace){
            TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
            id<TTPIcrashTool> crashTool = [serviceManager get:@protocol(TTPIcrashTool)];
            if (crashTool != nil){
                [crashTool logException:[[NSString alloc] initWithUTF8String:log]
                            stackTrace:[[NSString alloc] initWithUTF8String:stackTrace]];
            }
        }
    }

