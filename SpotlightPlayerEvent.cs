// Decompiled with JetBrains decompiler
// Type: SpotlightPlayerEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SpotlightPlayerEvent : PlayerEvent
{
  public override int TriggerChance { get; } = Game.CurrentUserClubAssociation.isTransferWindowOpen ? 100 : 0;

  protected override string EventStringIdentifier { get; } = "spotlightplayer";

  public SpotlightPlayerEvent()
  {
    if (EventSystemController.EventAlreadyExists(19) || !this.ShouldTrigger(this.TriggerChance))
      return;
    this.EventName = "Spotlight Player Event";
    this.EventID = 19;
    this.TimeOutDate = Game.instance.CurrentDate.AddDays(7.0);
    this.Player = this.AssignPlayer(new Func<List<PlayerData>>(((PlayerEvent) this).SetTriggerConditions));
    if (this.Player == null)
      return;
    this.CreateNodes();
    this.CommenceEvent();
  }

  public SpotlightPlayerEvent(RandomGameEvent randomGameEvent)
  {
    this.RestoreBaseValues(randomGameEvent);
    this.Player = Game.playerData(randomGameEvent.Int1);
  }

  protected override List<PlayerData> SetTriggerConditions()
  {
    List<PlayerData> spotlightPlayers = new List<PlayerData>();
    TransfersController.instance.BigPlayers.PlayersList.List.ForEach((Action<int>) (x => spotlightPlayers.Add(Game.playerData(x))));
    return spotlightPlayers.Where<PlayerData>((Func<PlayerData, bool>) (x => !PlayerEvent.AlreadyHasThisEvent(EventTypes.SpotlightPlayer, x.Id))).ToList<PlayerData>();
  }

  public override void CreateNodes()
  {
    this.Nodes = new List<Node>()
    {
      (Node) new SpotlightPlayerEvent.EntryNode(this)
    };
  }

  public override void CommenceEvent()
  {
    base.CommenceEvent();
    EventsMessageManager.PlayerEventSpotlightPlayerEntry(this.Player.Id, (PlayerEvent) this, Game.instance.RandomRange(0, 2));
  }

  public void PurchasePlayer()
  {
    SpotlightController.Instance.SignPlayer(this.Player, SpotlightController.PlayerSignType.Spotlight);
  }

  internal enum SpotlightPlayerNode
  {
    Entry,
  }

  internal class EntryNode : OptionsNode
  {
    private SpotlightPlayerEvent Parent { get; }

    public EntryNode(SpotlightPlayerEvent gameEvent)
    {
      this.NodeID = 0;
      this.Parent = gameEvent;
      this.TriggerType = RandomGameEvent.TriggerPoint.NewDay;
    }

    public override void Execute()
    {
      if (this.HasTimedOut(this.Parent.TimeOutDate))
        this.ChosenOption = 2;
      switch (this.ChosenOption)
      {
        case 0:
          this.PurchasePlayer();
          break;
        case 1:
          this.RejectOffer();
          break;
        case 2:
          this.Ignored();
          break;
      }
    }

    private void PurchasePlayer()
    {
      InboxScreen.UpdateMessage(this.Parent.EventMessage, "Player will be informed of your acceptance", this.GetOptionTextFromChosenOption(), true);
      this.Parent.PurchasePlayer();
      this.Parent.ConcludeEvent();
    }

    private void RejectOffer()
    {
      InboxScreen.UpdateMessage(this.Parent.EventMessage, "Player will be informed of your rejection", this.GetOptionTextFromChosenOption(), true);
      this.Parent.ConcludeEvent();
    }

    public override void Ignored() => this.Parent.ConcludeEvent();
  }
}
