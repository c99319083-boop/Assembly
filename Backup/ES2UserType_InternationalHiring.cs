// Decompiled with JetBrains decompiler
// Type: ES2UserType_InternationalHiring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_InternationalHiring : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    InternationalHiring internationalHiring = (InternationalHiring) obj;
    writer.writer.Write((int) internationalHiring.CountryID);
    writer.Write<int>(internationalHiring.ManagerCandidates);
    writer.WriteDate(internationalHiring.StartDate);
    writer.WriteDate(internationalHiring.LastSearch);
    writer.writer.Write(internationalHiring.HasMediaMessage);
  }

  public override object Read(ES2Reader reader)
  {
    InternationalHiring c = new InternationalHiring();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    InternationalHiring internationalHiring = (InternationalHiring) c;
    internationalHiring.CountryID = (CountryAssociationID) reader.reader.ReadInt32();
    internationalHiring.ManagerCandidates = reader.ReadList<int>();
    internationalHiring.StartDate = reader.ReadDateTime();
    internationalHiring.LastSearch = reader.ReadDateTime();
    internationalHiring.HasMediaMessage = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_InternationalHiring()
    : base(typeof (InternationalHiring))
  {
  }
}
