// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalPlayer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalPlayer internationalPlayer = (InternationalPlayer) obj;
    writer.writer.Write(internationalPlayer.ID);
    writer.Write<InternationalCareerStats>(internationalPlayer.InternationalCareerStats);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalPlayer c = new InternationalPlayer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalPlayer internationalPlayer = (InternationalPlayer) c;
    internationalPlayer.ID = reader.reader.ReadInt32();
    internationalPlayer.InternationalCareerStats = reader.Read<InternationalCareerStats>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalPlayer()
    : base(typeof (InternationalPlayer))
  {
  }
}
