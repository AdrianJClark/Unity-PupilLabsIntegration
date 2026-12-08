/*
 *  UVCCamera
 *  library and sample to access to UVC web camera on non-rooted Android device
 *
 * Copyright (c) 2014-2017 saki t_saki@serenegiant.com
 *
 *  Licensed under the Apache License, Version 2.0 (the "License");
 *  you may not use this file except in compliance with the License.
 *   You may obtain a copy of the License at
 *
 *      http://www.apache.org/licenses/LICENSE-2.0
 *
 *   Unless required by applicable law or agreed to in writing, software
 *   distributed under the License is distributed on an "AS IS" BASIS,
 *   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *   See the License for the specific language governing permissions and
 *   limitations under the License.
 *
 *  All files in the folder are under this Apache License, Version 2.0.
 *  Files in the libjpeg-turbo, libusb, libuvc, rapidjson folder
 *  may have a different license, see the respective files.
 */

package com.pupillabs.pupil;

import android.app.Activity;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.hardware.usb.UsbDevice;
import android.os.Bundle;
import android.util.Log;
import android.view.SurfaceView;
import android.widget.CompoundButton;
import android.widget.ImageView;
import android.widget.Toast;
import android.widget.ToggleButton;

import com.chaquo.python.PyObject;
import com.chaquo.python.Python;
import com.chaquo.python.android.AndroidPlatform;

import java.io.IOException;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

import org.opencv.android.OpenCVLoader;
import org.opencv.android.Utils;
import org.opencv.core.Mat;
import org.opencv.core.MatOfByte;
import org.opencv.core.Point;
import org.opencv.core.Scalar;
import org.opencv.imgcodecs.Imgcodecs;
import org.opencv.imgproc.Imgproc;
import org.opencv.core.CvType;
import org.opencv.core.Core;

import com.unity3d.player.UnityPlayerGameActivity;

/**
 * Show side by side view from two camera.
 * You cane record video images from both camera, but secondarily started recording can not record
 * audio because of limitation of Android AudioRecord(only one instance of AudioRecord is available
 * on the device) now.
 */
public final class MainActivity extends UnityPlayerGameActivity {

	private static final boolean DEBUG = true;	// FIXME set false when production
	private static final String TAG = "MainActivity";

	// for accessing USB and USB camera
	public static USBMonitor mUSBMonitor;

	PyObject pupilLabs_pythonModule;

	ExecutorService executor;

	Mat mat;

	@Override
	protected void onCreate(final Bundle savedInstanceState) {
		super.onCreate(savedInstanceState);

		mUSBMonitor = new USBMonitor(this, mOnDeviceConnectListener);

		if (OpenCVLoader.initLocal()) {
			Log.i("OpenCV", "OpenCV loaded successfully");
		} else {
			Log.e("OpenCV", "OpenCV initialization failed!");
		}

		mat = new Mat(240, 320, CvType.CV_8UC3);
		executor = Executors.newSingleThreadExecutor();
	}

	public byte[] drawEllipse(int imageWidth, int imageHeight, byte[] imageData, double centerX, double centerY, double axesX, double axesY, double angle) {

		mat.put(0, 0, imageData);
		
		Mat flipMat = new Mat();
		Core.flip(mat, flipMat, 0);
		Imgproc.ellipse(flipMat,
				new Point(centerX, centerY),
				new org.opencv.core.Size(axesX, axesY),
				angle,
				0,
				360,
				new Scalar(255, 0, 255, 255)
		);

		Core.flip(flipMat, mat, 0);
		byte[] modifiedPixels = new byte[imageData.length];
        mat.get(0, 0, modifiedPixels);
		return modifiedPixels;
	}

	@Override
	protected void onStart() {
		super.onStart();
		mUSBMonitor.register();

		executor.execute(() -> {
			if (!Python.isStarted()) {
				Python.start(new AndroidPlatform(this));
			}

			Python python = Python.getInstance();
			List<PyObject> sysargv = python.getModule("sys").get("argv").asList();
			sysargv.clear();
			sysargv.add(PyObject.fromJava("main.py"));
			sysargv.add(PyObject.fromJava("service"));

			pupilLabs_pythonModule = python.getModule("main"); // Points to process_image.py

			pupilLabs_pythonModule.callAttr("launch");

		});
	}

	@Override
	protected void onStop() {
		mUSBMonitor.unregister();
		super.onStop();
	}

	@Override
	protected void onDestroy() {
		if (mUSBMonitor != null) {
			mUSBMonitor.destroy();
			mUSBMonitor = null;
		}
		super.onDestroy();
	}

	private final USBMonitor.OnDeviceConnectListener mOnDeviceConnectListener = new USBMonitor.OnDeviceConnectListener() {
		@Override
		public void onAttach(final UsbDevice device) {
			Log.w(TAG, "onAttach:" + device);
			Toast.makeText(MainActivity.this, "USB_DEVICE_ATTACHED", Toast.LENGTH_SHORT).show();
		}

		@Override
		public void onConnect(final UsbDevice device, final USBMonitor.UsbControlBlock ctrlBlock, final boolean createNew) {
			Log.w(TAG, "onConnect:" + device);
		}


		@Override
		public void onDisconnect(final UsbDevice device, final USBMonitor.UsbControlBlock ctrlBlock) {
			Log.w(TAG, "onDisconnect:" + device);
		}

		@Override
		public void onDettach(final UsbDevice device) {
			if (DEBUG) Log.v(TAG, "onDettach:" + device);
			Toast.makeText(MainActivity.this, "USB_DEVICE_DETACHED", Toast.LENGTH_SHORT).show();
		}

		@Override
		public void onCancel(final UsbDevice device) {
			if (DEBUG) Log.v(TAG, "onCancel: " + device);
		}
	};


}
