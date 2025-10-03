// Decompiled with JetBrains decompiler
// Type: OnOutgoingLiveBidCompleteEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class OnOutgoingLiveBidCompleteEvent : EventBase
{
  public TransferBid TransferBid { get; }

  public bool WasLastRound { get; }

  public bool UserWonBid
  {
    get => (int) this.TransferBid.ClubBidFromId == (int) Game.GetCurrentUserClubID();
  }

  public OnOutgoingLiveBidCompleteEvent(TransferBid transferBid, bool wasLastRound)
  {
    this.TransferBid = transferBid;
    this.WasLastRound = wasLastRound;
  }
}
