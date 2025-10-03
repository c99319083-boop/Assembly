// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Sorting.TransferSortInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.Sorting;

public class TransferSortInfo : PlayerSortInfo
{
  public string PlayerClub { get; }

  public string ClubFrom { get; }

  public string ClubTo { get; }

  public int Fee { get; }

  public DateTime Date { get; }

  public TransferSortInfo(PlayerData PlayerData, Transfer transfer)
    : base(PlayerData)
  {
    this.PlayerClub = PlayerData.ClubId != (short) -1 ? PlayerData.ClubData.Name : Translation.GetText("free-agent");
    this.ClubFrom = transfer.ClubBidToId != (short) -1 ? transfer.ClubBidToName : Translation.GetText("free-agent");
    this.ClubTo = transfer.ClubBidFromId != (short) -1 ? transfer.ClubBidFromName : Translation.GetText("free-agent");
    this.Fee = transfer.Amount;
    this.Date = transfer.Date;
  }

  public static void SortClubFrom<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      TransferSortInfo sortInfo1 = (TransferSortInfo) a.SortInfo;
      TransferSortInfo sortInfo2 = (TransferSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo2.ClubFrom.CompareTo(sortInfo1.ClubFrom) : sortInfo1.ClubFrom.CompareTo(sortInfo2.ClubFrom);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortClubTo<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      TransferSortInfo sortInfo1 = (TransferSortInfo) a.SortInfo;
      TransferSortInfo sortInfo2 = (TransferSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo2.ClubTo.CompareTo(sortInfo1.ClubTo) : sortInfo1.ClubTo.CompareTo(sortInfo2.ClubTo);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortFee<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      TransferSortInfo sortInfo1 = (TransferSortInfo) a.SortInfo;
      TransferSortInfo sortInfo2 = (TransferSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo2.Fee.CompareTo(sortInfo1.Fee) : sortInfo1.Fee.CompareTo(sortInfo2.Fee);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortDate<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      TransferSortInfo sortInfo1 = (TransferSortInfo) a.SortInfo;
      TransferSortInfo sortInfo2 = (TransferSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo2.Date.CompareTo(sortInfo1.Date) : sortInfo1.Date.CompareTo(sortInfo2.Date);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }
}
