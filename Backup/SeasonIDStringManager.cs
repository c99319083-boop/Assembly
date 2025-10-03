// Decompiled with JetBrains decompiler
// Type: SeasonIDStringManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class SeasonIDStringManager
{
  internal List<string> seasonIdIndex = new List<string>();

  internal void AddEntry(string _seasonId)
  {
    if (this.seasonIdIndex.Contains(_seasonId))
      return;
    this.seasonIdIndex.Add(_seasonId);
  }

  internal string FindStr(int _Idx) => this.seasonIdIndex[_Idx];

  internal int FindID(string _seasonId)
  {
    int id = 0;
    foreach (string str in this.seasonIdIndex)
    {
      if (!(str == _seasonId))
        ++id;
      else
        break;
    }
    return id;
  }
}
