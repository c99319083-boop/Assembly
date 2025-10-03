// Decompiled with JetBrains decompiler
// Type: AttrOpts
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class AttrOpts
{
  public DateTime date;
  public bool randonage;
  public bool usevotes;

  public void SetDefaultAttrOpts()
  {
    this.date = Game.instance.CurrentDate;
    this.randonage = true;
    this.usevotes = true;
  }
}
