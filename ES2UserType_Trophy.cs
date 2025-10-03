// Decompiled with JetBrains decompiler
// Type: ES2UserType_Trophy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Trophy : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Trophy trophy = (Trophy) obj;
    writer.writer.Write(trophy.TrophyID);
    writer.writer.Write(trophy.TrophyImagePath);
    writer.writer.Write(trophy.TimesWon);
    writer.Write<string>(trophy.SeasonsWon);
    writer.writer.Write((int) trophy.Type);
    writer.writer.Write((int) trophy.CompID);
  }

  public override object Read(ES2Reader reader)
  {
    Trophy c = new Trophy();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Trophy trophy = (Trophy) c;
    trophy.TrophyID = reader.reader.ReadString();
    trophy.TrophyImagePath = reader.reader.ReadString();
    trophy.TimesWon = reader.reader.ReadInt32();
    trophy.SeasonsWon = reader.ReadList<string>();
    trophy.Type = (Trophy.TrophyType) reader.reader.ReadInt32();
    trophy.CompID = (CompetitionID) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Trophy()
    : base(typeof (Trophy))
  {
  }
}
