#import <UIKit/UIKit.h>

extern "C" void _SaveImageToGallery(const unsigned char* imageBytes, int length)
{
    NSData *data = [NSData dataWithBytes:imageBytes length:length];
    UIImage *image = [UIImage imageWithData:data];
    if (image != nil) {
        UIImageWriteToSavedPhotosAlbum(image, nil, nil, nil);
    } else {
        NSLog(@"[PhotoSaver] Failed to create UIImage from data");
    }
}