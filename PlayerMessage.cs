// Decompiled with JetBrains decompiler
// Type: PlayerMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class PlayerMessage
{
  public int PlayerId { get; set; } = -1;

  public DateTime MessageDate { get; set; }

  public Injury PlayerInjury { get; set; }

  public int StringToUse { get; set; } = -1;

  public TransferBid MessageTransfer { get; set; }

  public LoanBid MessageLoan { get; set; }

  public eBidStatus Status { get; set; }

  public BanMessage MessageBan { get; set; }

  public ContractMessage Contract { get; set; }

  public short ClubID { get; set; } = -1;

  public short ClubID2 { get; set; } = -1;

  public short ClubFromID { get; set; } = -1;

  public short ClubToID { get; set; } = -1;

  public PendingTransfer MessagePendingTransfer { get; set; }

  public float Value { get; set; } = -1f;

  public bool IsConcernType { get; set; }

  public bool IsEventType { get; set; }

  public int EventID { get; set; }

  public PlayerEvent PlayerEvent { get; set; }

  public bool IsOldEventMessage
  {
    get
    {
      if (this.IsEventType)
      {
        foreach (RandomGameEvent pooledEvent in Game.instance.eventSystemController.PooledEvents)
        {
          if (pooledEvent is PlayerEvent playerEvent && this.PlayerId == playerEvent.PlayerID && this.EventID == playerEvent.EventID)
            return false;
        }
      }
      return true;
    }
  }
}
