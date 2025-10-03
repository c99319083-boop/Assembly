// Decompiled with JetBrains decompiler
// Type: ScoutPlayerRatingEstimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ScoutPlayerRatingEstimation : PlayerRatingEstimation
{
  protected override int MinRange => FacilitiesConfig.SCOUTING_REPORT_MIN_RANGE;

  protected override int MaxRange => FacilitiesConfig.SCOUTING_REPORT_MAX_RANGE;

  protected override int MinAccuracy => FacilitiesConfig.SCOUTING_REPORT_MIN_ACCURACY;

  protected override int MaxAccuracy => FacilitiesConfig.SCOUTING_REPORT_MAX_ACCURACY;

  protected override Facility FacilityID => Facility.Scouting;
}
