// Decompiled with JetBrains decompiler
// Type: ES2UserType_AttributeSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_AttributeSearch : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    AttributeSearch attributeSearch = (AttributeSearch) obj;
    writer.writer.Write(attributeSearch.attributeID);
    writer.writer.Write(attributeSearch.maximumValue);
    writer.writer.Write(attributeSearch.minimumValue);
  }

  public override object Read(ES2Reader reader)
  {
    AttributeSearch c = new AttributeSearch();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    AttributeSearch attributeSearch = (AttributeSearch) c;
    attributeSearch.attributeID = reader.reader.ReadInt32();
    attributeSearch.maximumValue = reader.reader.ReadInt32();
    attributeSearch.minimumValue = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_AttributeSearch()
    : base(typeof (AttributeSearch))
  {
  }
}
