// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Scouting.FacilitySummaryPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Scouting;

public class FacilitySummaryPanel : MonoBehaviour
{
  private const int BaseAccuracy = 30;
  [SerializeField]
  private TMP_Text scoutsAmount;
  [SerializeField]
  private TMP_Text scoutReturnTime;
  [SerializeField]
  private TMP_Text resultsReturned;
  [SerializeField]
  private TMP_Text selectableNations;
  [SerializeField]
  private TMP_Text selectablePositions;
  [SerializeField]
  private TMP_Text compatibilityAccuracy;
  [SerializeField]
  private TMP_Text potentialAccuracy;

  public void Populate()
  {
    int facilityLevel = Facilities.GetFacilityLevel(Facility.Scouting);
    this.scoutsAmount.SetText("{0}", (float) global::Scouting.GetNoOfScouts(facilityLevel));
    this.selectableNations.SetText("{0}", (float) global::Scouting.GetNationsSelectable(facilityLevel));
    this.selectablePositions.SetText("{0}", (float) global::Scouting.GetPositionsSelectable(facilityLevel));
    this.resultsReturned.SetText("{0}", (float) global::Scouting.GetResultsAmount(facilityLevel));
    int num = 30 + facilityLevel * 5;
    this.compatibilityAccuracy.SetText("{0}%", (float) num);
    this.potentialAccuracy.SetText("{0}%", (float) num);
    this.scoutReturnTime.SetText(Translation.SingularReplace("number-of-days", global::Scouting.GetScoutReportReturnTime(facilityLevel).ToString()));
  }
}
