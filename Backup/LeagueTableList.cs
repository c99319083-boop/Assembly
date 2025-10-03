// Decompiled with JetBrains decompiler
// Type: LeagueTableList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class LeagueTableList
{
  public List<LeagueTableItem> LeagueTableItems { get; set; } = new List<LeagueTableItem>();

  public LeagueTableList()
  {
  }

  public LeagueTableList(List<short> clubIds)
  {
    for (int index = 0; index < clubIds.Count; ++index)
      this.LeagueTableItems.Add(new LeagueTableItem()
      {
        ClubId = clubIds[index]
      });
  }

  private void Reset(List<short> clubIds)
  {
    for (int index = 0; index < clubIds.Count; ++index)
      this.LeagueTableItems[index].Reset(clubIds[index]);
  }

  private bool Sort(LeagueTableItem leagueTableItemClubA, LeagueTableItem leagueTableItemClubB)
  {
    if (leagueTableItemClubA.Points != leagueTableItemClubB.Points)
      return leagueTableItemClubB.Points - leagueTableItemClubA.Points < 0;
    if (leagueTableItemClubA.GoalDifference != leagueTableItemClubB.GoalDifference)
      return leagueTableItemClubB.GoalDifference - leagueTableItemClubA.GoalDifference < 0;
    if ((int) leagueTableItemClubA.GoalsFor != (int) leagueTableItemClubB.GoalsFor)
      return (int) leagueTableItemClubB.GoalsFor - (int) leagueTableItemClubA.GoalsFor < 0;
    return string.Compare(Game.instance.g_ClubData[(int) leagueTableItemClubA.ClubId].Name, Game.instance.g_ClubData[(int) leagueTableItemClubB.ClubId].Name) != 1;
  }

  public void SortLeagueTables()
  {
    int count = this.LeagueTableItems.Count;
    for (int index1 = 0; index1 < count; ++index1)
    {
      for (int index2 = 0; index2 < count - 1; ++index2)
      {
        if (this.Sort(this.LeagueTableItems[index2 + 1], this.LeagueTableItems[index2]))
        {
          List<LeagueTableItem> leagueTableItems1 = this.LeagueTableItems;
          int index3 = index2 + 1;
          List<LeagueTableItem> leagueTableItems2 = this.LeagueTableItems;
          int num = index2;
          LeagueTableItem leagueTableItem1 = this.LeagueTableItems[index2];
          LeagueTableItem leagueTableItem2 = this.LeagueTableItems[index2 + 1];
          LeagueTableItem leagueTableItem3;
          leagueTableItems1[index3] = leagueTableItem3 = leagueTableItem1;
          int index4 = num;
          LeagueTableItem leagueTableItem4;
          leagueTableItem3 = leagueTableItem4 = leagueTableItem2;
          leagueTableItems2[index4] = leagueTableItem4;
        }
      }
    }
  }

  public int LeaguePositionOfClub(short clubId)
  {
    int num = -1;
    for (int index = 0; index < this.LeagueTableItems.Count; ++index)
    {
      if ((int) this.LeagueTableItems[index].ClubId == (int) clubId)
      {
        num = index;
        break;
      }
    }
    return num + 1;
  }

  public void InitForNewSeason(List<short> clubIdList)
  {
    this.Reset(clubIdList);
    this.SortLeagueTables();
  }

  public short ClubIdAtLeaguePosition(int pos) => this.LeagueTableItems[pos].ClubId;

  public LeagueTableItem ItemForClub(short clubId)
  {
    LeagueTableItem leagueTableItem1 = (LeagueTableItem) null;
    foreach (LeagueTableItem leagueTableItem2 in this.LeagueTableItems)
    {
      if ((int) leagueTableItem2.ClubId == (int) clubId)
      {
        leagueTableItem1 = leagueTableItem2;
        break;
      }
    }
    return leagueTableItem1;
  }

  public LeagueTableItem ItemForClubAtLeaguePosition(int pos) => this.LeagueTableItems[pos];

  public global::CurrentFormTable CurrentFormTable()
  {
    global::CurrentFormTable currentFormTable = new global::CurrentFormTable();
    for (int index = 0; index < this.LeagueTableItems.Count; ++index)
      currentFormTable.Add(this.LeagueTableItems[index]);
    currentFormTable.SortTable();
    return currentFormTable;
  }
}
