// Decompiled with JetBrains decompiler
// Type: Turn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class Turn
{
  public DateTime Date { get; set; }

  public List<global::Fixture> Fixture { get; set; } = new List<global::Fixture>();

  public string RoundName { get; set; } = string.Empty;

  public int NumFixtures => this.Fixture.Count;

  public Turn()
  {
  }

  public Turn(DateTime date, string roundName)
  {
    this.Date = date;
    this.RoundName = roundName;
  }

  public Turn(string roundName) => this.RoundName = roundName;

  public bool AllFixturesPlayed
  {
    get
    {
      bool allFixturesPlayed = true;
      foreach (global::Fixture fixture in this.Fixture)
      {
        if (!fixture.IsPlayed)
        {
          allFixturesPlayed = false;
          break;
        }
      }
      return allFixturesPlayed;
    }
  }
}
