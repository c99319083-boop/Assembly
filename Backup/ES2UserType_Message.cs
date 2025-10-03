// Decompiled with JetBrains decompiler
// Type: ES2UserType_Message
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Message : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Message message = (Message) obj;
    writer.WriteDate(message.Date);
    writer.writer.Write((int) message.TemplateID);
    writer.writer.Write((int) message.Type);
    writer.writer.Write((int) message.SubType);
    writer.writer.Write(message.title);
    writer.writer.Write(message.Text);
    writer.writer.Write(message.Read);
    writer.Write<PlayerMessage>(message.Player);
    writer.Write<PlayerMessage>(message.Players);
    writer.Write<ClubMessage>(message.Club);
    writer.writer.Write(message.Club.IsEventType);
    writer.writer.Write(message.Club.EventID);
    writer.Write<MatchMessage>(message.Match);
    writer.Write<MatchMessage>(message.Matches);
    writer.writer.Write(message.HasResponses);
    writer.Write<MessageResponse>(message.MessageResponses);
    writer.writer.Write((int) message.HighlightedResponse);
    writer.writer.Write((int) message.SelectedResponse);
    writer.writer.Write(message.SponsorName);
    writer.Write<ButtonInfo>(message.ButtonTypes);
    writer.writer.Write(message.IsFullMatch);
    writer.writer.Write(message.MessageId);
    writer.writer.Write((int) message.FilterType);
    writer.writer.Write(message.SponsorId);
    writer.writer.Write(message.IsEventType);
    writer.writer.Write(message.EventId);
  }

  public override object Read(ES2Reader reader)
  {
    Message c = new Message();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Message message = (Message) c;
    message.Date = reader.ReadDateTime();
    message.TemplateID = (MessageId) reader.reader.ReadInt32();
    message.Type = (eMessageType) reader.reader.ReadInt32();
    message.SubType = (MessageSubType) reader.reader.ReadInt32();
    message.title = reader.reader.ReadString();
    message.Text = reader.reader.ReadString();
    message.Read = reader.reader.ReadBoolean();
    message.Player = reader.Read<PlayerMessage>();
    message.Players = reader.ReadList<PlayerMessage>();
    message.Club = reader.Read<ClubMessage>();
    message.Club.IsEventType = reader.reader.ReadBoolean();
    message.Club.EventID = reader.reader.ReadInt32();
    message.Match = reader.Read<MatchMessage>();
    message.Matches = reader.ReadList<MatchMessage>();
    message.HasResponses = reader.reader.ReadBoolean();
    message.MessageResponses = reader.ReadList<MessageResponse>();
    message.HighlightedResponse = (ResponseEffectID) reader.reader.ReadInt32();
    message.SelectedResponse = (ResponseEffectID) reader.reader.ReadInt32();
    message.SponsorName = reader.reader.ReadString();
    message.ButtonTypes = reader.ReadList<ButtonInfo>();
    message.IsFullMatch = reader.reader.ReadBoolean();
    message.MessageId = reader.reader.ReadInt32();
    message.FilterType = (MessageFilterType) reader.reader.ReadInt32();
    message.SponsorId = reader.reader.ReadInt32();
    message.IsEventType = reader.reader.ReadBoolean();
    message.EventId = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Message()
    : base(typeof (Message))
  {
  }
}
