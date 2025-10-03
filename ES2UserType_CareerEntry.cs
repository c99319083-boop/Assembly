// Decompiled with JetBrains decompiler
// Type: ES2UserType_CareerEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CareerEntry : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CareerEntry careerEntry = (CareerEntry) obj;
    writer.writer.Write(careerEntry.ClubId);
    writer.WriteDate(careerEntry.StartDate);
    writer.WriteDate(careerEntry.EndDate);
    writer.Write<string, SeasonHistory>(careerEntry.seasonHistory);
  }

  public override object Read(ES2Reader reader)
  {
    CareerEntry c = new CareerEntry();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CareerEntry careerEntry = (CareerEntry) c;
    careerEntry.ClubId = reader.reader.ReadInt16();
    careerEntry.StartDate = reader.ReadDateTime();
    careerEntry.EndDate = reader.ReadDateTime();
    careerEntry.seasonHistory = reader.ReadDictionary<string, SeasonHistory>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CareerEntry()
    : base(typeof (CareerEntry))
  {
  }
}
