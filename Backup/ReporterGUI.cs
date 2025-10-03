// Decompiled with JetBrains decompiler
// Type: ReporterGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ReporterGUI : MonoBehaviour
{
  private Reporter reporter;

  private void Awake() => this.reporter = this.gameObject.GetComponent<Reporter>();

  private void OnGUI() => this.reporter.OnGUIDraw();
}
