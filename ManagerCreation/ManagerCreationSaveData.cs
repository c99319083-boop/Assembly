// Decompiled with JetBrains decompiler
// Type: ManagerCreation.ManagerCreationSaveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace ManagerCreation;

public class ManagerCreationSaveData
{
  public CountryAssociationID NationalityID { get; set; }

  public string SkinColour { get; set; }

  public HeadAssetID HeadID { get; set; }

  public HairAssetID HairID { get; set; }

  public string HairColour { get; set; }

  public FacialHairAssetID FacialHairID { get; set; }

  public string FacialHairColour { get; set; }

  public ShoulderAssetID ShoulderID { get; set; }

  public TorsoAssetID TorsoID { get; set; }

  public LegsAssetID LegsID { get; set; }

  public ShoesAssetID ShoesID { get; set; }

  public ManagerCreationSaveData()
  {
    this.NationalityID = CountryAssociationID.England;
    this.SkinColour = "FFCC99";
    this.HeadID = HeadAssetID.None;
    this.HairID = HairAssetID.None;
    this.HairColour = "5C4033";
    this.FacialHairID = FacialHairAssetID.None;
    this.FacialHairColour = "5C4033";
    this.ShoulderID = ShoulderAssetID.None;
    this.TorsoID = TorsoAssetID.SuitBlazerTieBlack;
    this.LegsID = LegsAssetID.TrousersSuitBlack;
    this.ShoesID = ShoesAssetID.SmartLacedBlack;
  }

  public ManagerCreationSaveData(ManagerCreationSaveData managerData)
  {
    this.NationalityID = managerData.NationalityID;
    this.SkinColour = managerData.SkinColour;
    this.HeadID = managerData.HeadID;
    this.HairID = managerData.HairID;
    this.HairColour = managerData.HairColour;
    this.FacialHairID = managerData.FacialHairID;
    this.FacialHairColour = managerData.FacialHairColour;
    this.ShoulderID = managerData.ShoulderID;
    this.TorsoID = managerData.TorsoID;
    this.LegsID = managerData.LegsID;
    this.ShoesID = managerData.ShoesID;
  }
}
