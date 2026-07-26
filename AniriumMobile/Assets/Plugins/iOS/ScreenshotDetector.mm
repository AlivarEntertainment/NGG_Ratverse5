#import <UIKit/UIKit.h>

static BOOL screenshotTaken = NO;

@interface ScreenshotObserver : NSObject
@end

@implementation ScreenshotObserver
+ (void)load {
    [[NSNotificationCenter defaultCenter] addObserver:self
                                             selector:@selector(userDidTakeScreenshot:)
                                                 name:UIApplicationUserDidTakeScreenshotNotification
                                               object:nil];
}
+ (void)userDidTakeScreenshot:(NSNotification *)notification {
    screenshotTaken = YES;
}
@end

extern "C" {
    bool _WasScreenshotTaken() {
        bool result = screenshotTaken;
        screenshotTaken = NO; // сброс флага после чтения
        return result;
    }
}