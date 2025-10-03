// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.FacilitiesButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class FacilitiesButton : PanelButton
{
  private const int MaxFacilityRating = 10;
  [SerializeField]
  private ProgressionBar facilityRating;
  [SerializeField]
  private TMP_Text capacity;
  [Header("Desktop")]
  [SerializeField]
  private TMP_Text stadiumName;
  [SerializeField]
  private TMP_Text clubZoneRating;
  [SerializeField]
  private TMP_Text trainingRating;
  [SerializeField]
  private TMP_Text scoutingRating;
  [SerializeField]
  private TMP_Text youthRating;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    this.facilityRating.Populate(0.0f, Game.instance.CurrentFacilities.OverallLevelNormalized, 10f);
    this.capacity.SetText(Util.NumberFormatter((float) Club.GetStadiumSize(Game.GetCurrentUserClubID())));
    this.PopulateFacilityRatings();
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(45);

  private void PopulateFacilityRatings()
  {
    this.stadiumName.SetText(StadiumData.GetName((int) Game.CurrentUserClubData.StadiumDataId));
    this.clubZoneRating.SetText("{0}", (float) Facilities.GetFacilityLevel(Facility.ClubZone));
    this.trainingRating.SetText("{0}", (float) Facilities.GetFacilityLevel(Facility.Training));
    this.scoutingRating.SetText("{0}", (float) Facilities.GetFacilityLevel(Facility.Scouting));
    this.youthRating.SetText("{0}", (float) Facilities.GetFacilityLevel(Facility.YouthAcademy));
  }
}
