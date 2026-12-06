using System;
using UnityEngine;
using System.Runtime.InteropServices;
using AOT;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
//using UnityEngine.iOS;
using System.IO;
using UnityEngine.Android;
using NUnit.Framework;



public class AndroidCamera : MonoBehaviour
{
#if UNITY_IOS && !UNITY_EDITOR
    const string dllName = "__Internal";
#else
    const string dllName = "UnityPlugin";
#endif


    public UnityEngine.UI.RawImage rawImageL, rawImageR;

    private void Awake()
    {
        Debug.Log("(******************* a");
        Permission.RequestUserPermission(Permission.Camera);//.RequestUserPermissio Permission.Camera);
        Debug.Log("(******************* b");
        Permission.RequestUserPermission("android.permission.usb");
        Debug.Log("(******************* c");
    }

    void Start()
    {
    }


    public void ClickLeft()
    {
        // Define the full package name and class path
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        //using (AndroidJavaObject javaObj = new AndroidJavaObject("com.serenegiant.usbcameratest0.MainActivity"))
        {
            AndroidJavaObject javaObj = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

            javaObj.Call("runOnUiThread", new AndroidJavaRunnable(() =>
            {

                // Call the method. Android will look up the true runtime instance (your MainActivity)
                //javaObj.Call("onClick");
                // Call static method with arguments and capture the return value
                //javaObj.Call("onCreate");
                //javaObj.Call("onStart");
                //javaObj.Call("onClick");
                Debug.LogWarning("ONCLICK");
                javaObj.Call("onClickL");
                /*AndroidJavaObject ctrlBlock = javaObj.Call<AndroidJavaObject>("onClick");
                vid = ctrlBlock.Call<int>("getVenderId");
                pid = ctrlBlock.Call<int>("getProductId");
                fileDesc = ctrlBlock.Call<int>("getFileDescriptor");
                busNum = ctrlBlock.Call<int>("getBusNum");
                devNum = ctrlBlock.Call<int>("getDevNum");
                devName = ctrlBlock.Call<string>("getDeviceName");
                usbfs = javaObj.Call<string>("getUSBFSName", ctrlBlock);
                //usbfs = 

                Debug.LogWarning("%%%%%%%%%%%%%%%% " + vid + ", " + pid + ", " + fileDesc + ", " + busNum + ", " + devNum + ", " + devName + ":" + usbfs);
                */
                //int result = javaClass.CallStatic<int>("addNumbers", 5, 10);
                //Debug.Log("Result from Java: " + result);
            }));

            //Debug.LogWarning("@@@@@@@@@@@@@@@@@@@: " + Camera.init(usbfs));
        }

        return;
    }

    public void ClickRight()
    {
        // Define the full package name and class path
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        //using (AndroidJavaObject javaObj = new AndroidJavaObject("com.serenegiant.usbcameratest0.MainActivity"))
        {
            AndroidJavaObject javaObj = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

            javaObj.Call("runOnUiThread", new AndroidJavaRunnable(() =>
            {


                // Call the method. Android will look up the true runtime instance (your MainActivity)
                //javaObj.Call("onClick");
                // Call static method with arguments and capture the return value
                //javaObj.Call("onCreate");
                //javaObj.Call("onStart");
                //javaObj.Call("onClick");
                Debug.LogWarning("ONCLICK");
                javaObj.Call("onClickR");
                /*AndroidJavaObject ctrlBlock = javaObj.Call<AndroidJavaObject>("onClick");
                vid = ctrlBlock.Call<int>("getVenderId");
                pid = ctrlBlock.Call<int>("getProductId");
                fileDesc = ctrlBlock.Call<int>("getFileDescriptor");
                busNum = ctrlBlock.Call<int>("getBusNum");
                devNum = ctrlBlock.Call<int>("getDevNum");
                devName = ctrlBlock.Call<string>("getDeviceName");
                usbfs = javaObj.Call<string>("getUSBFSName", ctrlBlock);
                //usbfs = 

                Debug.LogWarning("%%%%%%%%%%%%%%%% " + vid + ", " + pid + ", " + fileDesc + ", " + busNum + ", " + devNum + ", " + devName + ":" + usbfs);
                */
                //int result = javaClass.CallStatic<int>("addNumbers", 5, 10);
                //Debug.Log("Result from Java: " + result);
            }));

            //Debug.LogWarning("@@@@@@@@@@@@@@@@@@@: " + Camera.init(usbfs));
        }

        return;

    }

    void Update()
    {

    }
}