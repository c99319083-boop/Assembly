// Decompiled with JetBrains decompiler
// Type: ReporterMessageReceiver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ReporterMessageReceiver : MonoBehaviour
{
  private Reporter reporter;

  private void Start() => this.reporter = this.gameObject.GetComponent<Reporter>();

  private void OnPreStart()
  {
    if ((Object) this.reporter == (Object) null)
      this.reporter = this.gameObject.GetComponent<Reporter>();
    this.reporter.size = Screen.width >= 1000 ? new Vector2(48f, 48f) : new Vector2(32f, 32f);
    this.reporter.UserData = "Put user date here like his account to know which user is playing on this device";
  }

  private void OnHideReporter()
  {
  }

  private void OnShowReporter()
  {
  }

  private void OnLog(Reporter.Log log)
  {
  }
}
