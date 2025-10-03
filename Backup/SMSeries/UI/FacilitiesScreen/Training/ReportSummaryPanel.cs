// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Training.ReportSummaryPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Training;

public class ReportSummaryPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text improvedValue;
  [SerializeField]
  private TMP_Text decliningValue;
  [SerializeField]
  private TMP_Text peakValue;
  [SerializeField]
  private TMP_Text injuredValue;
  [SerializeField]
  private TMP_Text fitnessValue;
  [SerializeField]
  private TMP_Text capacityDescription;
  [SerializeField]
  private TMP_Text capacityValue;
  [SerializeField]
  private TMP_Text nextTrainingValue;
  private TrainingReportSummary summary;

  private void Awake() => this.DrawSummary();

  private void DrawSummary()
  {
    this.summary = Game.instance.g_trainingManager.LastReportSummary;
    this.PopulateImprovement();
    this.PopulatePeak();
    this.PopulateDecline();
    this.PopulateInjured();
    this.PopulateCapacity();
    this.PopulateFitness();
    this.PopulateNextTraining();
  }

  private void PopulateImprovement()
  {
    if (this.summary.ImprovedPlayersAmount > 0)
    {
      this.improvedValue.SetText("{0}", (float) this.summary.ImprovedPlayersAmount);
      this.improvedValue.color = (Color) Constants.green;
    }
    else
    {
      this.improvedValue.SetText("-");
      this.improvedValue.color = Color.white;
    }
  }

  private void PopulatePeak()
  {
    if (this.summary.PlayersAtPeakAmount > 0)
      this.peakValue.SetText("{0}", (float) this.summary.PlayersAtPeakAmount);
    else
      this.peakValue.SetText("-");
  }

  private void PopulateDecline()
  {
    if (this.summary.PlayersPastPeakAmount > 0)
    {
      this.decliningValue.SetText("{0}", (float) this.summary.PlayersPastPeakAmount);
      this.decliningValue.color = (Color) Constants.red;
    }
    else
    {
      this.decliningValue.SetText("-");
      this.decliningValue.color = Color.white;
    }
  }

  private void PopulateInjured()
  {
    if (this.summary.InjuredPlayers > 0)
    {
      this.injuredValue.SetText("{0}", (float) this.summary.InjuredPlayers);
      this.injuredValue.color = (Color) Constants.red;
    }
    else
    {
      this.injuredValue.SetText("-");
      this.injuredValue.color = Color.white;
    }
  }

  private void PopulateCapacity()
  {
    this.capacityDescription.SetText(Translation.SingularReplace("training-over-capacity-penalty-desc", global::Training.GetCapacityDecrease().ToString() + "%"));
    int numPlayers = Game.CurrentUserClubData.NumPlayers;
    int forNonStarUpgrade = Facilities.GetValueForNonStarUpgrade((byte) 1, Facilities.GetFacilityLevel(Facility.Training));
    this.capacityValue.SetText("{0}/{1}", (float) numPlayers, (float) forNonStarUpgrade);
    if (numPlayers > forNonStarUpgrade)
      this.capacityValue.color = (Color) Constants.red;
    else
      this.capacityValue.color = Color.white;
  }

  private void PopulateFitness()
  {
    int fitnessIncrease = this.summary.FitnessIncrease;
    if (fitnessIncrease > 0)
    {
      this.fitnessValue.SetText("+{0}%", (float) fitnessIncrease);
      this.fitnessValue.color = Color.green;
    }
    else
    {
      this.fitnessValue.SetText("-");
      this.fitnessValue.color = Color.white;
    }
  }

  private void PopulateNextTraining()
  {
    this.nextTrainingValue.SetText(Translation.SingularReplace("number-of-days", Game.instance.g_trainingManager.DaysUntilNextTraining.ToString()));
  }
}
