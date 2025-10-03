// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerMessage : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerMessage playerMessage = (PlayerMessage) obj;
    writer.writer.Write(playerMessage.PlayerId);
    writer.writer.Write(playerMessage.ClubID);
    writer.writer.Write(playerMessage.ClubID2);
    writer.writer.Write(playerMessage.Value);
    writer.writer.Write(playerMessage.IsConcernType);
    writer.writer.Write(playerMessage.IsEventType);
    writer.writer.Write(playerMessage.EventID);
    writer.writer.Write(playerMessage.ClubFromID);
    writer.writer.Write(playerMessage.ClubToID);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerMessage c = new PlayerMessage();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerMessage playerMessage = (PlayerMessage) c;
    playerMessage.PlayerId = reader.reader.ReadInt32();
    playerMessage.ClubID = reader.reader.ReadInt16();
    playerMessage.ClubID2 = reader.reader.ReadInt16();
    playerMessage.Value = reader.reader.ReadSingle();
    playerMessage.IsConcernType = reader.reader.ReadBoolean();
    playerMessage.IsEventType = reader.reader.ReadBoolean();
    playerMessage.EventID = reader.reader.ReadInt32();
    playerMessage.ClubFromID = reader.reader.ReadInt16();
    playerMessage.ClubToID = reader.reader.ReadInt16();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerMessage()
    : base(typeof (PlayerMessage))
  {
  }
}
