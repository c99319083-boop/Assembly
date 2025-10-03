// Decompiled with JetBrains decompiler
// Type: TeamCohesion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
public class TeamCohesion
{
  public cTactics Tactics { get; }

  public TeamCohesion(cTactics tactics) => this.Tactics = tactics;

  public double StartingLineUpCohesion
  {
    get
    {
      double num = 0.0;
      for (int index = 0; index < this.Tactics.lineUp.Length && index < 11; ++index)
      {
        PlayerData playerData = Game.playerData(this.Tactics.lineUp[index]);
        num += (double) playerData.TeamCohesion.Total;
      }
      return Math.Round(num / 11.0);
    }
  }
}
