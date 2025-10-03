// Decompiled with JetBrains decompiler
// Type: ES2UserType_FixtureSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FixtureSet : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FixtureSet fixtureSet = (FixtureSet) obj;
    writer.WriteDate(fixtureSet.Date);
    writer.Write<Fixture>(fixtureSet.Fixtures);
  }

  public override object Read(ES2Reader reader)
  {
    FixtureSet c = new FixtureSet();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    FixtureSet fixtureSet = (FixtureSet) c;
    fixtureSet.Date = reader.ReadDateTime();
    fixtureSet.Fixtures = reader.ReadList<Fixture>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FixtureSet()
    : base(typeof (FixtureSet))
  {
  }
}
