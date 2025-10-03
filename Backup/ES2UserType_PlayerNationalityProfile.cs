// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerNationalityProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerNationalityProfile : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerNationalityProfile nationalityProfile = (PlayerNationalityProfile) obj;
    writer.Write<CountryAssociationID, int>(nationalityProfile.nationalityCount);
    writer.Write<CountryAssociationID>(nationalityProfile.nationalityList);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerNationalityProfile c = new PlayerNationalityProfile();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerNationalityProfile nationalityProfile = (PlayerNationalityProfile) c;
    nationalityProfile.nationalityCount = reader.ReadDictionary<CountryAssociationID, int>();
    nationalityProfile.nationalityList = reader.ReadList<CountryAssociationID>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerNationalityProfile()
    : base(typeof (PlayerNationalityProfile))
  {
  }
}
