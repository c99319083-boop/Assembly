// Decompiled with JetBrains decompiler
// Type: TacticsMatchStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class TacticsMatchStats : MonoBehaviour
{
  public static GameObject StatsPanel;

  private void OnEnable()
  {
    if (!this.gameObject.activeInHierarchy)
      return;
    if (this.transform.childCount > 0)
      Object.Destroy((Object) this.transform.GetChild(0).gameObject);
    Object.Instantiate<GameObject>(TacticsMatchStats.StatsPanel, this.transform, false);
  }
}
