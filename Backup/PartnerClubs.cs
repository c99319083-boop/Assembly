// Decompiled with JetBrains decompiler
// Type: PartnerClubs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
internal class PartnerClubs
{
  internal List<short> ClubIdList { get; set; } = new List<short>();

  internal void BuildList(LeagueData leagueData)
  {
    this.ClubIdList = leagueData.LeagueToLeagueTransfer.ClubIdsFrom;
  }

  internal void InsertManagedClubId()
  {
    this.ClubIdList.Shuffle<short>();
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    if (currentManagedClubId == (short) -1)
      return;
    int index = this.ClubIdList.IndexOf(currentManagedClubId);
    if (index == -1)
      return;
    this.ClubIdList.RemoveAt(index);
    this.ClubIdList.Insert(0, currentManagedClubId);
  }

  internal void RemoveClub(short clubId)
  {
    int index = this.ClubIdList.IndexOf(clubId);
    if (index < 0)
      return;
    this.ClubIdList.RemoveAt(index);
  }
}
