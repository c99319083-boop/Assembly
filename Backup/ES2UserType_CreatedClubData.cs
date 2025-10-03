// Decompiled with JetBrains decompiler
// Type: ES2UserType_CreatedClubData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CreatedClubData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CreatedClubData createdClubData = (CreatedClubData) obj;
    writer.writer.Write(createdClubData.ClubName);
    writer.writer.Write(createdClubData.ClubAbbrName);
    writer.writer.Write(createdClubData.BadgeName);
    writer.writer.Write(createdClubData.StadiumName);
    writer.Write<CreateClubKitData>(createdClubData.HomeKit);
    writer.Write<CreateClubKitData>(createdClubData.AwayKit);
    writer.Write<CreateClubBadgeData>(createdClubData.BadgeData);
  }

  public override object Read(ES2Reader reader)
  {
    CreatedClubData c = new CreatedClubData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CreatedClubData createdClubData = (CreatedClubData) c;
    createdClubData.ClubName = reader.reader.ReadString();
    createdClubData.ClubAbbrName = reader.reader.ReadString();
    createdClubData.BadgeName = reader.reader.ReadString();
    createdClubData.StadiumName = reader.reader.ReadString();
    createdClubData.HomeKit = reader.Read<CreateClubKitData>();
    createdClubData.AwayKit = reader.Read<CreateClubKitData>();
    createdClubData.BadgeData = reader.Read<CreateClubBadgeData>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CreatedClubData()
    : base(typeof (CreatedClubData))
  {
  }
}
