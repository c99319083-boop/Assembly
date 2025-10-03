// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ManagerData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagerData managerData = (ManagerData) obj;
    writer.writer.Write(managerData.Id);
    writer.writer.Write(managerData.Forename);
    writer.writer.Write(managerData.Surname);
    writer.writer.Write((int) managerData.CountryDataId);
    writer.WriteDate(managerData.DateOfBirth);
    writer.writer.Write(managerData.photoFileName.UrlId);
    writer.writer.Write(managerData.photoFileName.FileName);
    writer.writer.Write(managerData.ClubId);
    writer.writer.Write(managerData.ManagerDataId);
    writer.writer.Write(managerData.Rating);
    writer.Write<CareerEntryList>(managerData.CareerHistory);
    writer.writer.Write(managerData.HasMediaSpeculation);
    writer.writer.Write(managerData.HasBoardMessage);
    writer.writer.Write(managerData.RetireThisSeason);
    writer.writer.Write(managerData.ResignThisSeason);
    writer.writer.Write((int) managerData.Status);
    writer.writer.Write(managerData.GamesInTrouble);
    writer.writer.Write(managerData.BoardConfidence);
    writer.writer.Write(managerData.InTroubleConfidence);
  }

  public override object Read(ES2Reader reader)
  {
    ManagerData c = new ManagerData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagerData managerData = (ManagerData) c;
    managerData.Id = reader.reader.ReadInt32();
    managerData.Forename = reader.reader.ReadString();
    managerData.Surname = reader.reader.ReadString();
    managerData.CountryDataId = (CountryAssociationID) reader.reader.ReadInt32();
    managerData.DateOfBirth = reader.ReadDateTime();
    managerData.photoFileName.UrlId = reader.reader.ReadInt32();
    managerData.photoFileName.FileName = reader.reader.ReadString();
    managerData.ClubId = reader.reader.ReadInt16();
    managerData.ManagerDataId = reader.reader.ReadInt32();
    managerData.Rating = reader.reader.ReadByte();
    managerData.CareerHistory = reader.Read<CareerEntryList>();
    managerData.HasMediaSpeculation = reader.reader.ReadBoolean();
    managerData.HasBoardMessage = reader.reader.ReadBoolean();
    managerData.RetireThisSeason = reader.reader.ReadBoolean();
    managerData.ResignThisSeason = reader.reader.ReadBoolean();
    managerData.Status = (ManagerStatus) reader.reader.ReadInt32();
    managerData.GamesInTrouble = reader.reader.ReadInt32();
    managerData.BoardConfidence = reader.reader.ReadByte();
    managerData.InTroubleConfidence = reader.reader.ReadByte();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagerData()
    : base(typeof (ManagerData))
  {
  }
}
