package com.AlivarEntertainment.Ratverse; // Замените на ваш package, например com.AlivarEntertainment.Ratverse

import android.content.ContentValues;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.provider.MediaStore;
import android.util.Log;

import java.io.File;
import java.io.FileOutputStream;
import java.io.OutputStream;

public class PhotoSaver {
    private static final String TAG = "PhotoSaver";

    // Сохранить массив байтов PNG в галерею
    public static boolean saveImageToGallery(Context context, byte[] data, String fileName, String folderName) {
        try {
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
                return saveToMediaStore(context, data, fileName, folderName);
            } else {
                return saveToExternalStorage(context, data, fileName, folderName);
            }
        } catch (Exception e) {
            Log.e(TAG, "saveImageToGallery error: " + e.getMessage());
            return false;
        }
    }

    // Android 10+ : используем MediaStore
    private static boolean saveToMediaStore(Context context, byte[] data, String fileName, String folderName) throws Exception {
        ContentValues values = new ContentValues();
        values.put(MediaStore.Images.Media.DISPLAY_NAME, fileName);
        values.put(MediaStore.Images.Media.MIME_TYPE, "image/png");
        values.put(MediaStore.Images.Media.RELATIVE_PATH, Environment.DIRECTORY_PICTURES + File.separator + folderName);

        Uri uri = context.getContentResolver().insert(MediaStore.Images.Media.EXTERNAL_CONTENT_URI, values);
        if (uri == null) {
            return false;
        }

        OutputStream out = context.getContentResolver().openOutputStream(uri);
        if (out == null) {
            return false;
        }
        out.write(data);
        out.close();
        return true;
    }

    // Android 9 и ниже : сохраняем в общедоступную папку и сканируем
    private static boolean saveToExternalStorage(Context context, byte[] data, String fileName, String folderName) throws Exception {
        File picturesDir = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_PICTURES);
        File appDir = new File(picturesDir, folderName);
        if (!appDir.exists()) {
            appDir.mkdirs();
        }
        File file = new File(appDir, fileName);
        FileOutputStream fos = new FileOutputStream(file);
        fos.write(data);
        fos.close();

        // Сканируем файл, чтобы он появился в галерее
        android.media.MediaScannerConnection.scanFile(
            context,
            new String[]{file.getAbsolutePath()},
            new String[]{"image/png"},
            null
        );
        return true;
    }
}