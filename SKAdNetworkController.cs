// Decompiled with JetBrains decompiler
// Type: SKAdNetworkController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class SKAdNetworkController : MonoBehaviour
{
  public static SKAdNetworkController Instance;

  public void Awake()
  {
    if ((Object) SKAdNetworkController.Instance == (Object) null)
    {
      Object.DontDestroyOnLoad((Object) this.gameObject);
      SKAdNetworkController.Instance = this;
    }
    else
      Object.Destroy((Object) this.gameObject);
    this.ProcessAuthorizationTrackingStatus();
  }

  private void ProcessAuthorizationTrackingStatus()
  {
    CrashReportLogging.LogToConsole("###SkAdNetWorkController(). We're not on IOS! (likely android/unity)");
    InitGameSplashScreen.InitialiseFlag.ATTDone = true;
  }

  public bool IsAbleToTrack()
  {
    CrashReportLogging.LogToConsole("###SkAdNetWorkController.IsAbleToTrack(). Checking to see if we are able to track this event");
    CrashReportLogging.LogToConsole("###SkAdNetWorkController.IsAbleToTrack(). likely returning true due to we are not on IOS.");
    return true;
  }
}
