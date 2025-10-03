// Decompiled with JetBrains decompiler
// Type: TransferHistoryRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class TransferHistoryRec
{
  public int TransferType { get; set; }

  public string SeasonId { get; set; }

  public DateTime Date { get; set; }

  public int PlayerId { get; set; }

  public CountryAssociationID FromAssociationId { get; set; }

  public short FromClubId { get; set; }

  public short ToClubId { get; set; }

  public int Amount { get; set; }

  public TransferHistoryRec()
  {
  }

  public TransferHistoryRec(Transfer transfer) => this.Add(transfer);

  public void Add(Transfer transfer)
  {
    this.FromClubId = transfer.ClubBidToId;
    this.ToClubId = transfer.ClubBidFromId;
    this.PlayerId = transfer.PlayerId;
    this.TransferType = (int) transfer.Type;
    this.Amount = transfer.Amount;
    this.SeasonId = transfer.SeasonId;
    if (this.SeasonId == "")
      this.SeasonId = Season.GetCurrentSeasonID();
    this.Date = transfer.Date;
    this.FromAssociationId = this.FromClubId == (short) -1 ? CountryAssociationID.NoAssociation : Game.clubData(this.FromClubId).AssociationId;
    if (!transfer.IsUndisclosed)
      return;
    this.FromAssociationId = CountryAssociationID.NoAssociation;
  }
}
