#import <AVFoundation/AVFoundation.h>

extern "C" {
    // Возвращает 1, если фонарик включён, иначе 0
    int _IsTorchOn() {
        AVCaptureDevice *device = [AVCaptureDevice defaultDeviceWithMediaType:AVMediaTypeVideo];
        if (!device || !device.hasTorch) return 0;
        return (device.torchMode == AVCaptureTorchModeOn) ? 1 : 0;
    }

    // Проверка, доступен ли фонарик (есть ли камера с вспышкой)
    int _IsTorchAvailable() {
        AVCaptureDevice *device = [AVCaptureDevice defaultDeviceWithMediaType:AVMediaTypeVideo];
        return (device && device.hasTorch) ? 1 : 0;
    }
}