// Decompiled with JetBrains decompiler
// Type: ES2UserType_CareerEntryList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CareerEntryList : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CareerEntryList careerEntryList = (CareerEntryList) obj;
    writer.Write<CareerEntry>(careerEntryList.CareerEntries);
  }

  public override object Read(ES2Reader reader)
  {
    CareerEntryList c = new CareerEntryList();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((CareerEntryList) c).CareerEntries = reader.ReadList<CareerEntry>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CareerEntryList()
    : base(typeof (CareerEntryList))
  {
  }
}
