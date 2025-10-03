// Decompiled with JetBrains decompiler
// Type: ES2UserType_ContinentalSeasonLogDictionary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ContinentalSeasonLogDictionary : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ContinentalSeasonLogDictionary seasonLogDictionary = (ContinentalSeasonLogDictionary) obj;
    writer.Write<string, short>(seasonLogDictionary.Dictionary);
  }

  public override object Read(ES2Reader reader)
  {
    ContinentalSeasonLogDictionary c = new ContinentalSeasonLogDictionary();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ((ContinentalSeasonLogDictionary) c).Dictionary = reader.ReadDictionary<string, short>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ContinentalSeasonLogDictionary()
    : base(typeof (ContinentalSeasonLogDictionary))
  {
  }
}
