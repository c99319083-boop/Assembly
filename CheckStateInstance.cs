// Decompiled with JetBrains decompiler
// Type: CheckStateInstance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;

#nullable disable
public class CheckStateInstance
{
  public string DebugData;
  public float timeInMatch;
  public int matchIndex;

  public CheckStateInstance(string data, float time, int index)
  {
    this.DebugData = data;
    this.timeInMatch = time;
    this.matchIndex = index;
  }

  public bool IsValid() => (double) this.timeInMatch > (double) SeController.instance.time - 90.0;
}
