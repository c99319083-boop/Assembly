// Decompiled with JetBrains decompiler
// Type: TransferBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable enable
public class TransferBase
{
  public eType Type { get; set; }

  public DateTime Date { get; set; } = DateTime.MinValue;

  public int PlayerId { get; set; }

  public short ClubBidFromId { get; set; } = -1;

  public short ClubBidToId { get; set; } = -1;

  public int Amount { get; set; }

  public bool IsUndisclosed { get; set; }

  public int Id { get; set; }

  public bool Trace { get; set; }

  internal bool IsLoanToBuyBid => this.Amount > 0;

  internal bool IsLoanActive
  {
    get
    {
      return this.playerData.LoanReturnDate != DateTime.MinValue && this.playerData.LoanReturnDate >= Game.instance.CurrentDate;
    }
  }

  internal bool IsFreeAgent => this.playerData.IsFreeAgent || this.ClubBidFromId == (short) -1;

  internal bool WasFreeAgent => this.ClubBidToId == (short) -1;

  internal bool NotFreeAgent => !this.IsFreeAgent && !this.WasFreeAgent;

  internal bool MovingLeagues
  {
    get => this.NotFreeAgent && this.ClubBidFromData.LeagueID != this.ClubBidToData.LeagueID;
  }

  internal bool MovingAssociations
  {
    get
    {
      return this.NotFreeAgent && this.ClubBidFromData.AssociationId != this.ClubBidToData.AssociationId;
    }
  }

  protected internal void Copy(
  #nullable disable
  TransferBase transferBase)
  {
    this.Type = transferBase.Type;
    this.Date = transferBase.Date;
    this.PlayerId = transferBase.PlayerId;
    this.ClubBidFromId = transferBase.ClubBidFromId;
    this.ClubBidToId = transferBase.ClubBidToId;
    this.Amount = transferBase.Amount;
    this.player = transferBase.player;
    this.Id = transferBase.Id;
    this.Trace = transferBase.Trace;
    this.IsUndisclosed = transferBase.IsUndisclosed;
  }

  private Club clubBidFromData { get; set; }

  public Club ClubBidFromData
  {
    get
    {
      if (this.ClubBidFromId != (short) -1 && this.clubBidFromData == null)
        this.clubBidFromData = Game.instance.g_ClubData[(int) this.ClubBidFromId];
      return this.clubBidFromData;
    }
  }

  private 
  #nullable enable
  Club? clubBidToData { get; set; }

  public Club? ClubBidToData
  {
    get
    {
      if (this.ClubBidToId != (short) -1 && this.clubBidToData == null)
        this.clubBidToData = Game.instance.g_ClubData[(int) this.ClubBidToId];
      return this.clubBidToData;
    }
  }

  public 
  #nullable disable
  string ClubBidFromName => this.ClubBidFromData.Name;

  public string ClubBidToName => this.ClubBidToData.Name;

  public string PlayerName => this.playerData.Name;

  private PlayerData player { get; set; }

  public PlayerData playerData
  {
    get
    {
      if (this.player == null)
        this.player = Game.playerData(this.PlayerId);
      return this.player;
    }
  }

  internal bool IsManagedClubBidFrom
  {
    get => (int) Game.CurrentUserClub.ClubID == (int) this.ClubBidFromId;
  }

  internal bool IsManagedClubBidTo => (int) Game.CurrentUserClub.ClubID == (int) this.ClubBidToId;

  internal bool IsManagedClubInvolved() => this.IsManagedClubBidTo || this.IsManagedClubBidFrom;

  internal void UpdatePlayerId(int playerId)
  {
    this.PlayerId = playerId;
    this.player = Game.playerData(this.PlayerId);
  }
}
