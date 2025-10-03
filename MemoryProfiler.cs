// Decompiled with JetBrains decompiler
// Type: MemoryProfiler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class MemoryProfiler : MonoBehaviour
{
  private static MemoryProfiler instance;
  private string _statsText;

  public static MemoryProfiler Instance => MemoryProfiler.instance;

  private void Awake()
  {
    if ((Object) MemoryProfiler.instance == (Object) null)
    {
      MemoryProfiler.instance = this;
      Object.DontDestroyOnLoad((Object) this.gameObject);
    }
    else
      Object.Destroy((Object) this.gameObject);
  }

  public string GetStatsText() => this._statsText;
}
