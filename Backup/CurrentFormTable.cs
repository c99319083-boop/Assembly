// Decompiled with JetBrains decompiler
// Type: CurrentFormTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class CurrentFormTable
{
  public List<CurrentFormTableItem> CurrentFormTableItems { get; } = new List<CurrentFormTableItem>();

  public void Add(LeagueTableItem leagueTableItem)
  {
    this.CurrentFormTableItems.Add(new CurrentFormTableItem()
    {
      ClubId = leagueTableItem.ClubId,
      Points = leagueTableItem.PointsFromLast6Games
    });
  }

  public void SortTable()
  {
    int count = this.CurrentFormTableItems.Count;
    for (int index1 = 0; index1 < count; ++index1)
    {
      for (int index2 = 0; index2 < count - 1; ++index2)
      {
        if (this.Sort(this.CurrentFormTableItems[index2 + 1], this.CurrentFormTableItems[index2]))
        {
          List<CurrentFormTableItem> currentFormTableItems1 = this.CurrentFormTableItems;
          int index3 = index2 + 1;
          List<CurrentFormTableItem> currentFormTableItems2 = this.CurrentFormTableItems;
          int num = index2;
          CurrentFormTableItem currentFormTableItem1 = this.CurrentFormTableItems[index2];
          CurrentFormTableItem currentFormTableItem2 = this.CurrentFormTableItems[index2 + 1];
          CurrentFormTableItem currentFormTableItem3;
          currentFormTableItems1[index3] = currentFormTableItem3 = currentFormTableItem1;
          int index4 = num;
          CurrentFormTableItem currentFormTableItem4;
          currentFormTableItem3 = currentFormTableItem4 = currentFormTableItem2;
          currentFormTableItems2[index4] = currentFormTableItem4;
        }
      }
    }
  }

  private bool Sort(
    CurrentFormTableItem currentFormTableItemClubA,
    CurrentFormTableItem currentFormTableItemClubB)
  {
    if ((int) currentFormTableItemClubA.Points != (int) currentFormTableItemClubB.Points)
      return (int) currentFormTableItemClubB.Points - (int) currentFormTableItemClubA.Points < 0;
    return string.Compare(Game.instance.g_ClubData[(int) currentFormTableItemClubA.ClubId].Name, Game.instance.g_ClubData[(int) currentFormTableItemClubB.ClubId].Name) != 1;
  }
}
