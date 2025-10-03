// Decompiled with JetBrains decompiler
// Type: ClubStatusConcernData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubStatusConcernData
{
  private const int NumTopPlayers = 5;

  public List<PlayerData> TopPlayers { get; } = new List<PlayerData>();

  public bool WasRelegated { get; private set; }

  public ClubStatusConcernData()
  {
  }

  public ClubStatusConcernData(short clubId) => this.Populate(clubId);

  public void Populate(short clubId)
  {
    this.Reset();
    Club club = Game.clubData(clubId);
    club.squad.SquadTopPlayers.GetPlayers(this.TopPlayers, 5);
    SeasonLog previousSeasonLog = this.GetPreviousSeasonLog(club.AssociationId);
    if (previousSeasonLog == null)
      return;
    this.WasRelegated = this.WasClubRelegated(clubId, previousSeasonLog);
  }

  private void Reset()
  {
    this.TopPlayers.Clear();
    this.WasRelegated = false;
  }

  private SeasonLog GetPreviousSeasonLog(CountryAssociationID assocID)
  {
    string previousSeasonId = Season.GetPreviousSeasonID(Season.GetCurrentSeasonID());
    return Season.SeasonLogExists(assocID, previousSeasonId) ? Season.CreateOrGetSeasonLog(assocID, previousSeasonId) : (SeasonLog) null;
  }

  private bool WasClubRelegated(short clubID, SeasonLog seasonLog)
  {
    foreach (PromotionLog league in seasonLog.Leagues)
    {
      if (((IEnumerable<short>) league.RelegatedClubIds).Contains<short>(clubID))
        return true;
    }
    return false;
  }
}
