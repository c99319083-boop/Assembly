// Decompiled with JetBrains decompiler
// Type: Message
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("{TemplateID} - {Date}")]
public class Message
{
  public DateTime Date { get; set; }

  public global::MessageId TemplateID { get; set; }

  public eMessageType Type { get; set; }

  public MessageSubType SubType { get; set; }

  public string title { get; set; } = "";

  public string Text { get; set; } = "";

  public bool Read { get; set; }

  public bool HasResponses { get; set; }

  public List<MessageResponse> MessageResponses { get; set; } = new List<MessageResponse>();

  public ResponseEffectID HighlightedResponse { get; set; }

  public ResponseEffectID SelectedResponse { get; set; }

  public string SponsorName { get; set; } = "";

  public int SponsorId { get; set; } = -1;

  public List<ButtonInfo> ButtonTypes { get; set; } = new List<ButtonInfo>();

  public bool IsFullMatch { get; set; } = true;

  public MessageFilterType FilterType { get; set; }

  public int MessageId { get; set; } = -1;

  public PlayerMessage Player { get; set; } = new PlayerMessage();

  public List<PlayerMessage> Players { get; set; } = new List<PlayerMessage>();

  public ClubMessage Club { get; set; } = new ClubMessage();

  public MatchMessage Match { get; set; } = new MatchMessage();

  public List<MatchMessage> Matches { get; set; } = new List<MatchMessage>();

  public bool IsEventType { get; set; }

  public int EventId { get; set; }

  public bool MessageWithinLastMonth => (Game.instance.CurrentDate - this.Date).Days <= 28;
}
