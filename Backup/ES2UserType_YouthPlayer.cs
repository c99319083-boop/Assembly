// Decompiled with JetBrains decompiler
// Type: ES2UserType_YouthPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_YouthPlayer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    YouthPlayer youthPlayer = (YouthPlayer) obj;
    writer.Write<PlayerData>(youthPlayer.PlayerData);
    writer.WriteDate(youthPlayer.AvailableToSignDate);
  }

  public override object Read(ES2Reader reader)
  {
    YouthPlayer c = new YouthPlayer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    YouthPlayer youthPlayer = (YouthPlayer) c;
    youthPlayer.PlayerData = reader.Read<PlayerData>();
    youthPlayer.AvailableToSignDate = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_YouthPlayer()
    : base(typeof (YouthPlayer))
  {
  }
}
