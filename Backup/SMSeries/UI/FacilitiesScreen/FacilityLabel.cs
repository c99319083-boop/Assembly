// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.FacilityLabel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class FacilityLabel : MonoBehaviour
{
  [SerializeField]
  private Button button;
  [SerializeField]
  private ProgressionBar rating;
  [SerializeField]
  private Facility facility;

  private void Awake() => this.button.onClick.AddListener(new UnityAction(this.OnClickFacility));

  private void OnEnable()
  {
    this.rating.Populate(0.0f, (float) Facilities.GetFacilityLevel(this.facility), 10f);
  }

  private void OnClickFacility() => global::UI.GetInstance().Facilities3D.FacilityClick(this.GetSection());

  private FacilitySection.Type GetSection()
  {
    FacilitySection.Type section;
    switch (this.facility)
    {
      case Facility.ClubZone:
        section = FacilitySection.Type.CLUB_ZONE;
        break;
      case Facility.YouthAcademy:
        section = FacilitySection.Type.YOUTH_ACADEMY;
        break;
      case Facility.Training:
        section = FacilitySection.Type.TRAINING;
        break;
      case Facility.Scouting:
        section = FacilitySection.Type.SCOUTING;
        break;
      default:
        section = FacilitySection.Type.OVERVIEW;
        break;
    }
    return section;
  }
}
