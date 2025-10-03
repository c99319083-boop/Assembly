// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerShortlist
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerShortlist : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerShortlist playerShortlist = (PlayerShortlist) obj;
    writer.WriteDate(playerShortlist.date);
    writer.writer.Write(playerShortlist.notes);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerShortlist c = new PlayerShortlist();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerShortlist playerShortlist = (PlayerShortlist) c;
    playerShortlist.date = reader.ReadDateTime();
    playerShortlist.notes = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerShortlist()
    : base(typeof (PlayerShortlist))
  {
  }
}
