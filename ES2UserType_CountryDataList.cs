// Decompiled with JetBrains decompiler
// Type: ES2UserType_CountryDataList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CountryDataList : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CountryDataList countryDataList = (CountryDataList) obj;
    writer.writer.Write(countryDataList.Count() - 4);
    for (int index = 4; index < countryDataList.Count(); ++index)
      writer.Write<CountryData>(countryDataList.Values[index]);
  }

  public override object Read(ES2Reader reader)
  {
    CountryDataList c = new CountryDataList();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CountryDataList countryDataList = (CountryDataList) c;
    int count = reader.reader.ReadInt32();
    countryDataList.SetSize(count);
    while (count-- > 0)
      countryDataList.Add(reader.Read<CountryData>());
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CountryDataList()
    : base(typeof (CountryDataList))
  {
  }
}
