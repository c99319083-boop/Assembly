// Decompiled with JetBrains decompiler
// Type: ES2UserType_ContinentalRound
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ContinentalRound : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ContinentalRound continentalRound = (ContinentalRound) obj;
    writer.writer.Write(continentalRound.NumTeams);
    writer.writer.Write(continentalRound.NumLegs);
    writer.writer.Write(continentalRound.RoundName);
    writer.Write<DateTime>(continentalRound.FixtureWeekNums);
  }

  public override object Read(ES2Reader reader)
  {
    ContinentalRound c = new ContinentalRound();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ContinentalRound continentalRound = (ContinentalRound) c;
    continentalRound.NumTeams = reader.reader.ReadByte();
    continentalRound.NumLegs = reader.reader.ReadByte();
    continentalRound.RoundName = reader.reader.ReadString();
    continentalRound.FixtureWeekNums = reader.ReadList<DateTime>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ContinentalRound()
    : base(typeof (ContinentalRound))
  {
  }
}
