// Decompiled with JetBrains decompiler
// Type: ES2UserType_CupData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CupData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CupData cupData = (CupData) obj;
    writer.writer.Write(cupData.CupDataID);
    writer.writer.Write(cupData.Name);
    writer.writer.Write(cupData.LogoFilename);
    writer.Write<int>(cupData.stadiumID);
    writer.writer.Write((int) cupData.CountryID);
    writer.writer.Write((int) cupData.SubType);
    writer.writer.Write(cupData.CupOrderIndex);
    writer.Write<short, short>(cupData.Honours);
    writer.Write<short>(cupData.Entrants);
  }

  public override object Read(ES2Reader reader)
  {
    CupData c = new CupData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CupData cupData = (CupData) c;
    cupData.CupDataID = reader.reader.ReadInt16();
    cupData.Name = reader.reader.ReadString();
    cupData.LogoFilename = reader.reader.ReadString();
    cupData.stadiumID = reader.ReadList<int>();
    cupData.CountryID = (CountryAssociationID) reader.reader.ReadInt32();
    cupData.SubType = (CupTypeID) reader.reader.ReadInt32();
    cupData.CupOrderIndex = reader.reader.ReadInt32();
    cupData.Honours = reader.ReadDictionary<short, short>();
    cupData.Entrants = reader.ReadList<short>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CupData()
    : base(typeof (CupData))
  {
  }
}
