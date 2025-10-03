// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagerCreationManagerCreationSaveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using System;

#nullable disable
public class ES2UserType_ManagerCreationManagerCreationSaveData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagerCreationSaveData creationSaveData = (ManagerCreationSaveData) obj;
    writer.writer.Write((int) creationSaveData.NationalityID);
    writer.writer.Write(creationSaveData.SkinColour);
    writer.writer.Write((int) creationSaveData.HeadID);
    writer.writer.Write((int) creationSaveData.HairID);
    writer.writer.Write(creationSaveData.HairColour);
    writer.writer.Write((int) creationSaveData.FacialHairID);
    writer.writer.Write(creationSaveData.FacialHairColour);
    writer.writer.Write((int) creationSaveData.ShoulderID);
    writer.writer.Write((int) creationSaveData.TorsoID);
    writer.writer.Write((int) creationSaveData.LegsID);
    writer.writer.Write((int) creationSaveData.ShoesID);
  }

  public override object Read(ES2Reader reader)
  {
    ManagerCreationSaveData c = new ManagerCreationSaveData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagerCreationSaveData creationSaveData = (ManagerCreationSaveData) c;
    creationSaveData.NationalityID = (CountryAssociationID) reader.reader.ReadInt32();
    creationSaveData.SkinColour = reader.reader.ReadString();
    creationSaveData.HeadID = (HeadAssetID) reader.reader.ReadInt32();
    creationSaveData.HairID = (HairAssetID) reader.reader.ReadInt32();
    creationSaveData.HairColour = reader.reader.ReadString();
    creationSaveData.FacialHairID = (FacialHairAssetID) reader.reader.ReadInt32();
    creationSaveData.FacialHairColour = reader.reader.ReadString();
    creationSaveData.ShoulderID = (ShoulderAssetID) reader.reader.ReadInt32();
    creationSaveData.TorsoID = (TorsoAssetID) reader.reader.ReadInt32();
    creationSaveData.LegsID = (LegsAssetID) reader.reader.ReadInt32();
    creationSaveData.ShoesID = (ShoesAssetID) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagerCreationManagerCreationSaveData()
    : base(typeof (ManagerCreationSaveData))
  {
  }
}
