// Decompiled with JetBrains decompiler
// Type: ES2UserType_MatchMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_MatchMessage : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    MatchMessage matchMessage = (MatchMessage) obj;
    writer.Write<FixtureMessage>(matchMessage.FixtureMessage);
    writer.Write<FirstFixtureDetails>(matchMessage.MessageImportantFixture);
    writer.Write<MessageCup>(matchMessage.MessageCup);
    writer.writer.Write((int) matchMessage.CompetitionId);
  }

  public override object Read(ES2Reader reader)
  {
    MatchMessage c = new MatchMessage();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    MatchMessage matchMessage = (MatchMessage) c;
    matchMessage.FixtureMessage = reader.Read<FixtureMessage>();
    matchMessage.MessageImportantFixture = reader.Read<FirstFixtureDetails>();
    matchMessage.MessageCup = reader.Read<MessageCup>();
    matchMessage.CompetitionId = (CompetitionID) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_MatchMessage()
    : base(typeof (MatchMessage))
  {
  }
}
