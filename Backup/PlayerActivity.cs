// Decompiled with JetBrains decompiler
// Type: PlayerActivity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerActivity
{
  internal int BidsFrom { get; set; }

  internal int BidsTo { get; set; }

  internal int TransfersFrom { get; set; }

  internal int TransfersTo { get; set; }

  internal void Reset() => this.BidsFrom = this.BidsTo = this.TransfersFrom = this.TransfersTo = 0;
}
