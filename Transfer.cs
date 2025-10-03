// Decompiled with JetBrains decompiler
// Type: Transfer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class Transfer : TransferBase
{
  public string SeasonId { get; set; } = "";

  public Transfer()
  {
  }

  public Transfer(TransferBase transferBase) => this.Copy(transferBase);

  public Transfer(TransferHistoryRec transferSQL)
  {
    this.ClubBidFromId = transferSQL.ToClubId;
    this.ClubBidToId = transferSQL.FromClubId;
    this.PlayerId = transferSQL.PlayerId;
    this.SeasonId = transferSQL.SeasonId;
    this.Type = (eType) transferSQL.TransferType;
    this.Amount = transferSQL.Amount;
    this.Date = transferSQL.Date;
    if (transferSQL.FromAssociationId != CountryAssociationID.NoAssociation)
      return;
    this.IsUndisclosed = true;
  }

  internal bool IsPaidTransfer => this.Amount > 0 && this.Type == eType.Transfer;

  internal bool IsTransfer => this.IsPaidTransfer || this.Type == eType.Loan;

  public void PersistSQL() => Game.instance.sqLiteService.AddHistoryItem(this);

  internal void Create()
  {
    if (this.Amount > 0)
      this.SeasonId = Season.GetCurrentSeasonID();
    this.Date = Game.instance.CurrentDate;
    if (this.Type == eType.LoanReturn)
    {
      this.playerData.LastTransferDate = DateTime.MinValue;
    }
    else
    {
      if (this.ClubBidFromId != (short) -1)
        this.ClubBidFromData.LastTransferInDate = this.Date;
      if (this.Type != eType.Respawn && this.ClubBidToId != (short) -1)
        this.ClubBidToData.LastTransferOutDate = this.Date;
      this.playerData.LastTransferDate = this.Date;
    }
    int type = (int) this.Type;
  }
}
