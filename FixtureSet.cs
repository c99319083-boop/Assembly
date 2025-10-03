// Decompiled with JetBrains decompiler
// Type: FixtureSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class FixtureSet
{
  public DateTime Date { get; set; }

  public List<Fixture> Fixtures { get; set; } = new List<Fixture>();

  public bool ContainsGameFor(short clubid)
  {
    bool flag = false;
    foreach (Fixture fixture in this.Fixtures)
    {
      if (fixture.IsPlayed && fixture.IsForSpecificTeam(clubid))
      {
        flag = true;
        break;
      }
    }
    return flag;
  }
}
