// Decompiled with JetBrains decompiler
// Type: PlayerNationalityChance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class PlayerNationalityChance
{
  public List<int[]> list;

  public PlayerNationalityChance() => this.list = new List<int[]>();

  public void Add(int[] val) => this.list.Add(val);

  public List<int[]> Get() => this.list;
}
