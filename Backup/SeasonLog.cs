// Decompiled with JetBrains decompiler
// Type: SeasonLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class SeasonLog
{
  public string SeasonID { get; set; }

  public List<PromotionLog> Leagues { get; set; } = new List<PromotionLog>();

  public List<short> CupWinnersClubIds { get; set; } = new List<short>();

  public Dictionary<int, short> CupRunnersUpClubIds { get; set; } = new Dictionary<int, short>();

  public Dictionary<int, int> MatchBan { get; set; } = new Dictionary<int, int>();

  public SeasonLog()
    : this(CountryAssociationID.NoAssociation, (string) null)
  {
  }

  public SeasonLog(CountryAssociationID associd, string seasonid)
  {
    foreach (eLeagueDataId key in Game.instance.g_LeagueData.Keys)
    {
      if (Game.instance.g_LeagueData[key].AssociationID == associd)
        this.Leagues.Add(new PromotionLog());
    }
    this.SeasonID = seasonid;
  }
}
