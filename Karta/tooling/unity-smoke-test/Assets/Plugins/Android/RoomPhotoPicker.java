package com.jalsafamily.roomphoto;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.ImageDecoder;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;

/** One user-selected image; no storage permission and no network. */
public final class RoomPhotoPicker {
    private static volatile String result = null;
    private static boolean busy = false;
    public static synchronized boolean open(final Activity activity) {
        if (busy || activity == null) return false;
        busy = true; result = null;
        activity.runOnUiThread(() -> {
            try {
                Picker fragment = new Picker();
                activity.getFragmentManager().beginTransaction().add(fragment,"jalsa-photo-picker").commitAllowingStateLoss();
            } catch (Exception error) { finish("ERROR"); }
        });
        return true;
    }
    private static synchronized void finish(String value) { result=value; busy=false; }
    public static synchronized String takeResult() { String value=result; result=null; return value; }

    public static final class Picker extends Fragment {
        private static final int PICK=41042;
        private boolean requested;
        @Override public void onCreate(Bundle state) {
            super.onCreate(state);
            requested=state!=null && state.getBoolean("requested");
        }
        @Override public void onSaveInstanceState(Bundle state) {
            super.onSaveInstanceState(state);state.putBoolean("requested",requested);
        }
        @Override public void onResume() {
            super.onResume();if(requested)return;requested=true;
            try {
                if(Build.VERSION.SDK_INT>=33) {
                    Intent photo=new Intent("android.provider.action.PICK_IMAGES").setType("image/*");
                    try {startActivityForResult(photo,PICK);return;}catch(android.content.ActivityNotFoundException ignored){}
                }
                Intent doc=new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType("image/*");
                doc.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);startActivityForResult(doc,PICK);
            } catch(Exception e){finish("ERROR");remove();}
        }
        @Override public void onActivityResult(int request,int code,Intent data) {
            super.onActivityResult(request,code,data);if(request!=PICK)return;
            if(code!=Activity.RESULT_OK||data==null||data.getData()==null){finish("CANCEL");remove();return;}
            final Activity activity=getActivity();final Uri uri=data.getData();
            if(activity==null){finish("ERROR");remove();return;}
            new Thread(() -> {
                Bitmap bitmap=null;File output=null;
                try {
                    if(Build.VERSION.SDK_INT>=28){
                        bitmap=ImageDecoder.decodeBitmap(ImageDecoder.createSource(activity.getContentResolver(),uri),(decoder,info,source)->{
                            int w=info.getSize().getWidth(),h=info.getSize().getHeight();double factor=Math.min(1.0,2048.0/Math.max(w,h));
                            decoder.setTargetSize(Math.max(1,(int)(w*factor)),Math.max(1,(int)(h*factor)));decoder.setAllocator(ImageDecoder.ALLOCATOR_SOFTWARE);
                        });
                    } else {
                        BitmapFactory.Options opts=new BitmapFactory.Options();opts.inJustDecodeBounds=true;
                        try(InputStream in=activity.getContentResolver().openInputStream(uri)){BitmapFactory.decodeStream(in,null,opts);}
                        if(opts.outWidth<=0||opts.outHeight<=0)throw new IllegalArgumentException("Invalid image");
                        opts.inJustDecodeBounds=false;opts.inSampleSize=1;
                        while(Math.max(opts.outWidth,opts.outHeight)/opts.inSampleSize>2048)opts.inSampleSize*=2;
                        try(InputStream in=activity.getContentResolver().openInputStream(uri)){bitmap=BitmapFactory.decodeStream(in,null,opts);}
                    }
                    if(bitmap==null)throw new IllegalArgumentException("Invalid image");
                    output=File.createTempFile("jalsa-room-photo-",".jpg",activity.getCacheDir());
                    try(FileOutputStream out=new FileOutputStream(output)){if(!bitmap.compress(Bitmap.CompressFormat.JPEG,94,out))throw new IllegalStateException("Encoding failed");}
                    finish(output.getAbsolutePath());
                }catch(Exception|OutOfMemoryError e){if(output!=null)output.delete();finish("ERROR");}
                finally {if(bitmap!=null)bitmap.recycle();activity.runOnUiThread(this::remove);}
            },"jalsa-room-photo").start();
        }
        private void remove(){if(isAdded())getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();}
    }
}
