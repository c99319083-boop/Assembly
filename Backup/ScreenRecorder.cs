// Decompiled with JetBrains decompiler
// Type: ScreenRecorder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;

#nullable disable
public class ScreenRecorder
{
  private static ScreenRecorder instance;
  public int maxFrames;
  public int frameRate = 30;
  public bool IsRecording;
  private Thread encoderThread;
  private RenderTexture tempRenderTexture;
  private Texture2D tempTexture2D;
  private float captureFrameTime;
  private float lastFrameTime;
  private int frameNumber;
  private int savingFrameNumber;
  private Queue<byte[]> frameQueue;
  private string persistentDataPath;
  private int screenWidth;
  private int screenHeight;
  private bool threadIsProcessing;
  private bool terminateThreadWhenDone;
  public Camera currentCamera;

  public static ScreenRecorder Instance
  {
    get
    {
      if (ScreenRecorder.instance == null)
        ScreenRecorder.instance = new ScreenRecorder();
      return ScreenRecorder.instance;
    }
  }

  public void StartRecording(string path)
  {
    this.persistentDataPath = path;
    if (!Directory.Exists(this.persistentDataPath))
      Directory.CreateDirectory(this.persistentDataPath);
    Screen.SetResolution(1920, 1080, false);
    if ((Object) this.currentCamera == (Object) null)
      this.currentCamera = MatchCameraController.instance.ActiveCamera;
    this.screenWidth = this.currentCamera.pixelWidth;
    this.screenHeight = this.currentCamera.pixelHeight;
    this.tempRenderTexture = new RenderTexture(this.screenWidth, this.screenHeight, 0);
    this.tempTexture2D = new Texture2D(this.screenWidth, this.screenHeight, TextureFormat.RGB24, false);
    this.frameQueue = new Queue<byte[]>();
    this.frameNumber = 0;
    this.savingFrameNumber = 0;
    this.captureFrameTime = 1f / (float) this.frameRate;
    this.lastFrameTime = Time.time;
    if (this.encoderThread != null && (this.threadIsProcessing || this.encoderThread.IsAlive))
    {
      this.threadIsProcessing = false;
      this.encoderThread.Join();
    }
    this.threadIsProcessing = true;
    CameraFrameCapture.AddToCamera(this.currentCamera);
    this.encoderThread = new Thread(new ThreadStart(this.EncodeAndSave));
    this.encoderThread.Start();
    this.IsRecording = true;
  }

  public void StopRecording()
  {
    Application.targetFrameRate = -1;
    this.terminateThreadWhenDone = true;
    this.IsRecording = false;
    Object.Destroy((Object) this.currentCamera.GetComponent<CameraFrameCapture>());
  }

  public void OnRenderImage(RenderTexture source, RenderTexture destination)
  {
    if (this.frameNumber <= this.maxFrames)
    {
      if (source.width != this.screenWidth || source.height != this.screenHeight)
      {
        this.threadIsProcessing = false;
        this.IsRecording = false;
        throw new UnityException("ScreenRecorder render target size has changed!");
      }
      float time = Time.time;
      int num = (int) ((double) time / (double) this.captureFrameTime) - (int) ((double) this.lastFrameTime / (double) this.captureFrameTime);
      if (num > 0)
      {
        Graphics.Blit((Texture) source, this.tempRenderTexture);
        RenderTexture.active = this.tempRenderTexture;
        this.tempTexture2D.ReadPixels(new Rect(0.0f, 0.0f, (float) Screen.width, (float) Screen.height), 0, 0);
        RenderTexture.active = (RenderTexture) null;
      }
      for (int index = 0; index < num && this.frameNumber <= this.maxFrames; ++index)
      {
        this.frameQueue.Enqueue(this.tempTexture2D.GetRawTextureData());
        ++this.frameNumber;
      }
      this.lastFrameTime = time;
    }
    else
    {
      this.terminateThreadWhenDone = true;
      this.IsRecording = false;
    }
    Graphics.Blit((Texture) source, destination);
  }

  private void EncodeAndSave()
  {
    while (this.threadIsProcessing)
    {
      if (this.frameQueue.Count > 0)
      {
        using (FileStream fileStream = new FileStream($"{this.persistentDataPath}/frame{this.savingFrameNumber.ToString()}.bmp", FileMode.Create))
        {
          BitmapEncoder.WriteBitmap((Stream) fileStream, this.screenWidth, this.screenHeight, this.frameQueue.Dequeue());
          fileStream.Close();
        }
        ++this.savingFrameNumber;
      }
      else if (!this.terminateThreadWhenDone)
        Thread.Sleep(1);
      else
        break;
    }
    this.terminateThreadWhenDone = false;
    this.threadIsProcessing = false;
  }
}
