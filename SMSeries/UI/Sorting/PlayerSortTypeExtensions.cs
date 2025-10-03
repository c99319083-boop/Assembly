// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Sorting.PlayerSortTypeExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.UI.Sorting;

public static class PlayerSortTypeExtensions
{
  public static bool DefaultSortAscending(this PlayerSortType playerSortType)
  {
    bool flag;
    switch (playerSortType)
    {
      case PlayerSortType.Position:
      case PlayerSortType.ShirtNumber:
      case PlayerSortType.Nationality:
      case PlayerSortType.PlayerName:
      case PlayerSortType.SquadStatus:
      case PlayerSortType.ContractExpiry:
      case PlayerSortType.ClubFrom:
      case PlayerSortType.ClubTo:
      case PlayerSortType.ClubName:
      case PlayerSortType.Date:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }
}
