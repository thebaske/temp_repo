//
//  TTPUnityInterstitials.m
//  Unity-iPhone
//
//  Created by Tabtale on 17/12/2018.
//

#import <Foundation/Foundation.h>
#import "TTPUnityServiceManager.h"
#import <TT_Plugins_Core/TTPIsocial.h>

extern "C" {

    NSString* ttpSocialConvertToNSString(const char* string)
    {
        if(string == NULL)
            return nil;
        else
            return [NSString stringWithUTF8String:string];
    }
    
    // Connect to Game Center
    
    void ttpSocialSignIn(BOOL force)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService signIn:force];
        }
    }
    
    void ttpSocialSignOut()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService signOut];
        }
    }
    
    BOOL ttpSocialIsSignedIn()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            return [socialService isSignedIn];
        }
        return false;
    }
    
    BOOL ttpSocialShouldShowSignInButton()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            return [socialService shouldShowSigninButton];
        }
        return false;
    }
    
    // Leaderboards
    
    void ttpSocialSetPlayerScore(long score, const char* leaderboardId)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService setPlayerScore:score leaderboardId:ttpSocialConvertToNSString(leaderboardId)];
        }
    }

    void ttpSocialShowLeaderboard(const char* leaderboardId)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService showLeaderboard:ttpSocialConvertToNSString(leaderboardId)];
        }
    }
    
    // Achievements
    
    void ttpSocialReportProgress(const char* achievementId, double progress)
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService reportProgress:ttpSocialConvertToNSString(achievementId) progress:progress];
        }
    }
    
    void ttpSocialShowAchievements()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService showAchievements];
        }
    }
    
    void ttpSocialResetAllAchievements()
    {
        TTPServiceManager *serviceManager = [TTPUnityServiceManager sharedInstance];
        id<TTPIsocial> socialService = [serviceManager get:@protocol(TTPIsocial)];
        if(socialService != nil){
            [socialService resetAllAchievements];
        }
    }
}
