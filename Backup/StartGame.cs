// Decompiled with JetBrains decompiler
// Type: StartGame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class StartGame : MonoBehaviour
{
  private static bool runOnce;

  private void Awake()
  {
    Application.targetFrameRate = 60;
    Input.multiTouchEnabled = false;
    Physics2D.simulationMode = SimulationMode2D.Script;
    if (!StartGame.runOnce)
    {
      NotificationController.Instance.RequestPermission();
      NotificationController.Instance.ScheduleNotificationsForFirstTime();
      StartGame.runOnce = true;
    }
    DataPackController.ConfigureFromRemoteConfig();
  }

  private void Start() => PlayerConcernsDebugger.CreateIfMissing();
}
