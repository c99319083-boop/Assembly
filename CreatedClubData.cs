// Decompiled with JetBrains decompiler
// Type: CreatedClubData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class CreatedClubData
{
  public const string DefaultBadgeName = "SM23CaCBadgeDefault";
  public string ClubName = "";
  public string ClubAbbrName = "";
  public string BadgeName = "";
  public string StadiumName = "";
  public CreateClubKitData HomeKit = new CreateClubKitData();
  public CreateClubKitData AwayKit = new CreateClubKitData();
  public CreateClubBadgeData BadgeData = new CreateClubBadgeData();

  public CreatedClubData()
  {
  }

  public CreatedClubData(CreatedClubData data)
  {
    this.ClubName = data.ClubName;
    this.ClubAbbrName = data.ClubAbbrName;
    this.BadgeName = CreateClub.CacBadgeSaveImagePath;
    this.StadiumName = data.StadiumName;
    this.HomeKit = data.HomeKit;
    this.AwayKit = data.AwayKit;
    this.BadgeData = data.BadgeData;
  }
}
