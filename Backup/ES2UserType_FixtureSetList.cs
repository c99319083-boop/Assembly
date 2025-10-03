// Decompiled with JetBrains decompiler
// Type: ES2UserType_FixtureSetList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_FixtureSetList : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    FixtureSetList fixtureSetList = (FixtureSetList) obj;
    writer.Write<FixtureSet>(fixtureSetList.List);
  }

  public override object Read(ES2Reader reader)
  {
    FixtureSetList c = new FixtureSetList();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((FixtureSetList) c).List = reader.ReadList<FixtureSet>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_FixtureSetList()
    : base(typeof (FixtureSetList))
  {
  }
}
