// Decompiled with JetBrains decompiler
// Type: LeagueToLeagueTransferList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LeagueToLeagueTransferList
{
  public System.Collections.Generic.List<LeagueToLeagueTransfer> List = new System.Collections.Generic.List<LeagueToLeagueTransfer>();

  public System.Collections.Generic.List<LeagueData> LeaguesFrom
  {
    get
    {
      System.Collections.Generic.List<LeagueData> leaguesFrom = new System.Collections.Generic.List<LeagueData>();
      foreach (LeagueToLeagueTransfer toLeagueTransfer in this.List)
        leaguesFrom.Add(toLeagueTransfer.LeagueFrom);
      return leaguesFrom;
    }
  }

  public System.Collections.Generic.List<Club> ClubsFrom
  {
    get
    {
      System.Collections.Generic.List<Club> clubsFrom = new System.Collections.Generic.List<Club>();
      foreach (LeagueToLeagueTransfer toLeagueTransfer in this.List)
        clubsFrom.AddRange((IEnumerable<Club>) toLeagueTransfer.LeagueFrom.Clubs);
      return clubsFrom;
    }
  }

  public System.Collections.Generic.List<short> ClubIdsFrom
  {
    get
    {
      System.Collections.Generic.List<short> clubIdsFrom = new System.Collections.Generic.List<short>();
      foreach (LeagueToLeagueTransfer toLeagueTransfer in this.List)
      {
        if (Game.instance.g_LeagueData.ContainsKey(toLeagueTransfer.LeagueFromId))
          clubIdsFrom.AddRange((IEnumerable<short>) toLeagueTransfer.LeagueFrom.ClubIdList);
      }
      return clubIdsFrom;
    }
  }

  public bool IsLeagueValidTransferPartner(eLeagueDataId leagueId)
  {
    bool flag = false;
    foreach (LeagueToLeagueTransfer toLeagueTransfer in this.List)
    {
      if (toLeagueTransfer.LeagueFromId == leagueId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }
}
