using AOT;
using MessagePack;
using NetMQ;
using NetMQ.Sockets;
using NUnit.Framework;
using System;
using System.Collections.Generic;
//using UnityEngine.iOS;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UIElements;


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

    Texture2D textureL, textureR;
    AndroidJavaObject androidActivity;
    void Start()
    {
        textureL = new Texture2D(320, 240, TextureFormat.RGB24, false);
        textureR = new Texture2D(320, 240, TextureFormat.RGB24, false);
        androidActivity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
//        androidActivity = AndroidApplication.currentActivity;
    }

    Thread m_UpdatePositionThread;
    public void ClickLeft()
    {
        m_UpdatePositionThread = new Thread(UpdatePosition);
        m_UpdatePositionThread.Start();

        return;
    }

    StbImageSharp.ImageResult image0 = null;
    StbImageSharp.ImageResult image1 = null;
    void Update()
    {
        if (image0 != null)
        {
            textureL.LoadRawTextureData(image0.Data);
            textureL.Apply();
            rawImageL.texture = textureL;
        }

        if (image1 != null)
        {
            textureR.LoadRawTextureData(image1.Data);
            textureR.Apply();
            rawImageR.texture = textureR;
        }
    }

    public void UpdatePosition()
    {
        AndroidJNI.AttachCurrentThread();
        try
        {
            String ip = "127.0.0.1";
            String port = "50019";

            String subscribePort = string.Empty;

            using (var client = new RequestSocket("tcp://" + ip + ":" + port))  // connect
            {
                client.SendFrame("SUB_PORT");
                subscribePort = client.ReceiveFrameString();
                Debug.Log("SubPort:" + subscribePort);
            }

            if (!string.IsNullOrEmpty(subscribePort)) {
                using (var subClient = new SubscriberSocket("tcp://" + ip + ":" + subscribePort))
                {
                    subClient.Subscribe("frame.");
                    subClient.Subscribe("pupil.");

                    while (true)
                    {
                        NetMQMessage message = subClient.ReceiveMultipartMessage();
                        string topic = message[0].ConvertToString();
                        if (topic.StartsWith("frame.eye.0"))
                        {
                            //Dictionary<object, object> payload = MessagePackSerializer.Deserialize<Dictionary<object, object>>(message[1].ToByteArray());
                            image0 = Mochineko.StbImageSharpForUnity.ImageDecoder.DecodeImage(message[2].ToByteArray());
                        }
                        else if (topic.StartsWith("frame.eye.1"))
                        {
                            //Dictionary<object, object> payload = MessagePackSerializer.Deserialize<Dictionary<object, object>>(message[1].ToByteArray());
                            image1 = Mochineko.StbImageSharpForUnity.ImageDecoder.DecodeImage(message[2].ToByteArray());
                        }
                        else if (topic.StartsWith("pupil.0")) {
                            if (image0 != null) {
                                Dictionary<object, object> payload = MessagePackSerializer.Deserialize<Dictionary<object, object>>(message[1].ToByteArray());
                                Dictionary<object, object> ellipse = (payload["ellipse"]) as Dictionary<object, object>;
                                object[] center = ellipse["center"] as object[];
                                object[] axes = ellipse["axes"] as object[];
                                object angle = ellipse["angle"];

                                sbyte[] signedData = new sbyte[image0.Data.Length];
                                Buffer.BlockCopy(image0.Data, 0, signedData, 0, image0.Data.Length);
                                
                                sbyte[] processedData = androidActivity.Call<sbyte[]>("drawEllipse", image0.Width, image0.Height, signedData, center[0], center[1], axes[0], axes[1], angle);
                                Buffer.BlockCopy(processedData, 0, image0.Data, 0, processedData.Length);
                            }
                            
                        }
                        else if (topic.StartsWith("pupil.1"))
                        {
                            if (image1 != null)
                            {
                                Dictionary<object, object> payload = MessagePackSerializer.Deserialize<Dictionary<object, object>>(message[1].ToByteArray());
                                Dictionary<object, object> ellipse = (payload["ellipse"]) as Dictionary<object, object>;
                                object[] center = ellipse["center"] as object[];
                                object[] axes = ellipse["axes"] as object[];
                                object angle = ellipse["angle"];

                                sbyte[] signedData = new sbyte[image1.Data.Length];
                                Buffer.BlockCopy(image1.Data, 0, signedData, 0, image1.Data.Length);

                                sbyte[] processedData = androidActivity.Call<sbyte[]>("drawEllipse", image1.Width, image1.Height, signedData, center[0], center[1], axes[0], axes[1], angle);
                                Buffer.BlockCopy(processedData, 0, image1.Data, 0, processedData.Length);
                            }

                        }
                        //msg.
                        Thread.Sleep(1);
                    }
                }
            /*while (true)
            {
                // Send a message from the client socket
                client.SendFrame("cube1");

                // Receive the response from the client socket
                string m2 = client.ReceiveFrameString();

                String[] pos = m2.Split(',');
                m_x = double.Parse(pos[0]);
                m_y = double.Parse(pos[1]);
                m_z = double.Parse(pos[2]);

                Thread.Sleep(50);
            }*/

        }
        }
        catch (ThreadInterruptedException)
        {
            Debug.Log("Closing out of the cube thread.");
        }
        AndroidJNI.DetachCurrentThread();
    }

    public void ClickRight()
    {
        

        return;

    }

}