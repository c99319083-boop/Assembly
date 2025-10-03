// Decompiled with JetBrains decompiler
// Type: TransfersDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class TransfersDebug
{
  public Dictionary<eLeagueDataId, WeeklyActivity> ActivityList { get; set; } = new Dictionary<eLeagueDataId, WeeklyActivity>();

  internal void TransferBidMade(PlayerData playerData, short ClubId)
  {
    eLeagueDataId leagueDataId1 = Club.GetLeagueDataId(ClubId);
    if (!this.ActivityList.ContainsKey(leagueDataId1))
      this.ActivityList.Add(leagueDataId1, new WeeklyActivity());
    ++this.ActivityList[leagueDataId1].Transfers.BidsFrom;
    eLeagueDataId leagueDataId2 = playerData.LeagueDataId;
    if (!this.ActivityList.ContainsKey(leagueDataId2))
      this.ActivityList.Add(leagueDataId2, new WeeklyActivity());
    ++this.ActivityList[leagueDataId2].Transfers.BidsTo;
  }

  internal void LoanBidMade(PlayerData playerData, short ClubId)
  {
    eLeagueDataId leagueDataId1 = Club.GetLeagueDataId(ClubId);
    if (!this.ActivityList.ContainsKey(leagueDataId1))
      this.ActivityList.Add(leagueDataId1, new WeeklyActivity());
    ++this.ActivityList[leagueDataId1].Loans.BidsFrom;
    if (!playerData.HasClub)
      return;
    eLeagueDataId leagueDataId2 = playerData.LeagueDataId;
    if (!this.ActivityList.ContainsKey(leagueDataId2))
      this.ActivityList.Add(leagueDataId2, new WeeklyActivity());
    ++this.ActivityList[leagueDataId2].Loans.BidsTo;
  }

  internal void TransferMade(PlayerData playerData, short ClubId)
  {
    eLeagueDataId leagueDataId1 = Club.GetLeagueDataId(ClubId);
    if (!this.ActivityList.ContainsKey(leagueDataId1))
      this.ActivityList.Add(leagueDataId1, new WeeklyActivity());
    ++this.ActivityList[leagueDataId1].Transfers.TransfersFrom;
    eLeagueDataId leagueDataId2 = playerData.LeagueDataId;
    if (!this.ActivityList.ContainsKey(leagueDataId2))
      this.ActivityList.Add(leagueDataId2, new WeeklyActivity());
    ++this.ActivityList[leagueDataId2].Transfers.TransfersTo;
  }

  internal void LoanMade(PlayerData playerData, short ClubId)
  {
    eLeagueDataId leagueDataId1 = Club.GetLeagueDataId(ClubId);
    if (!this.ActivityList.ContainsKey(leagueDataId1))
      this.ActivityList.Add(leagueDataId1, new WeeklyActivity());
    ++this.ActivityList[leagueDataId1].Loans.TransfersFrom;
    eLeagueDataId leagueDataId2 = playerData.LeagueDataId;
    if (!this.ActivityList.ContainsKey(leagueDataId2))
      this.ActivityList.Add(leagueDataId2, new WeeklyActivity());
    ++this.ActivityList[leagueDataId2].Loans.TransfersTo;
  }

  internal void RespawnAllocated(short ClubId)
  {
    eLeagueDataId leagueDataId = Club.GetLeagueDataId(ClubId);
    if (!this.ActivityList.ContainsKey(leagueDataId))
      this.ActivityList.Add(leagueDataId, new WeeklyActivity());
    ++this.ActivityList[leagueDataId].RespawnsAllocated;
  }

  internal void UpdateDb()
  {
  }
}
