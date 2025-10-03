// Decompiled with JetBrains decompiler
// Type: ScheduleIterator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;

#nullable disable
public class ScheduleIterator
{
  private FixtureSetList fixtureSetList;
  private DateTime startingAt = DateTime.MinValue;

  public ScheduleIterator(FixtureSetList fixtureSetList) => this.fixtureSetList = fixtureSetList;

  public ScheduleIterator(FixtureSetList fixtureSetList, DateTime startingAt)
  {
    this.fixtureSetList = fixtureSetList;
    this.startingAt = startingAt;
  }

  public IEnumerable GetNextFixture()
  {
    for (int i = 0; i < this.fixtureSetList.List.Count; ++i)
    {
      if (!(this.fixtureSetList.List[i].Date < this.startingAt))
      {
        for (int j = 0; j < this.fixtureSetList.List[i].Fixtures.Count; ++j)
          yield return (object) this.fixtureSetList.List[i].Fixtures[j];
      }
    }
  }
}
