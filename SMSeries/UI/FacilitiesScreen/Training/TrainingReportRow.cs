// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Training.TrainingReportRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Training;

public class TrainingReportRow : MonoBehaviour
{
  [SerializeField]
  private Image playerStateIcon;
  [SerializeField]
  private SMSeries.UI.PlayerPosition playerPosition;
  [SerializeField]
  private Image playerImage;
  [SerializeField]
  private TMP_Text playerName;
  [Header("Rating")]
  [SerializeField]
  private RatingIcon ratingIcon;
  [SerializeField]
  private ProgressionBar currentRatingProgression;
  [SerializeField]
  private ProgressionBar newRatingProgression;
  [SerializeField]
  private TMP_Text ratingChange;
  [SerializeField]
  private GameObject ratingLevelUpIndicator;
  [SerializeField]
  private GameObject ratingLevelUpNextRunIndicator;
  [Header("Fitness")]
  [SerializeField]
  private ProgressionBar fitnessProgression;
  [SerializeField]
  private Image injuredIcon;
  [SerializeField]
  private ProgressionBar projectedFitnessProgression;
  [SerializeField]
  private TMP_Text fitnessChange;
  [Header("Chemistry")]
  [SerializeField]
  private ChemistryIcon chemistry;
  [SerializeField]
  private TMP_Text chemistryChange;
  [Header("Improvement")]
  [SerializeField]
  private Sprite improvingSprite;
  [SerializeField]
  private Color improvingColour;
  [SerializeField]
  private Color neutralColour;
  [SerializeField]
  private Color inDeclineColour;
  [Header("Change Values")]
  [SerializeField]
  private Color projectedChangeColour;
  [SerializeField]
  private Color confirmedChangeColour;
  private PlayerData playerData;
  private bool trainingAvailable;

  public PlayerData PlayerData => this.playerData;

  private void Awake()
  {
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRow));
    DrillDropdownSelectRow.OnDrillOptionSelected += new System.Action(this.PopulateDynamicValues);
  }

  private void OnDestroy()
  {
    DrillDropdownSelectRow.OnDrillOptionSelected -= new System.Action(this.PopulateDynamicValues);
  }

  public void Populate(PlayerData playerData)
  {
    this.playerData = playerData;
    ImageController.GetInstance().LoadImage(playerData.Id, this.playerImage, ImageType.Player);
    this.playerName.SetText(playerData.Name);
    this.playerPosition.Populate(playerData.FavouredPosition());
    this.PopulateDynamicValues();
    this.gameObject.SetActive(true);
  }

  private void PopulateDynamicValues()
  {
    this.trainingAvailable = Game.instance.g_trainingManager.IsTrainingAvailable();
    this.SetPlayerRating();
    this.SetPlayerCohesion();
    this.SetPlayerFitness();
  }

  private void SetPlayerRating()
  {
    this.ratingLevelUpIndicator.SetActive(false);
    this.ratingLevelUpNextRunIndicator.SetActive(false);
    if (!this.playerData.IsInjured)
      this.PopulateNonInjuredPlayer();
    else
      this.PopulateInjuredPlayer();
    this.ratingIcon.Populate((float) this.playerData.DisplayRatingPrecise.FloorToDecimalPoint(1));
  }

  public void SetPlayerLevelledUp() => this.ratingLevelUpIndicator.SetActive(true);

  private void OnClickRow()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.playerData.Id);
  }

  private void PopulateNonInjuredPlayer()
  {
    double d1;
    double d2;
    if (this.trainingAvailable)
    {
      d1 = this.playerData.DisplayRatingPrecise;
      d2 = this.playerData.DisplayRatingAfterTraining;
    }
    else
    {
      d1 = this.playerData.StatusInfo.PreTrainingRating;
      d2 = this.playerData.DisplayRatingPrecise;
    }
    double targetValue1 = d1 - Math.Truncate(d1);
    double targetValue2 = d2 - Math.Truncate(d2);
    bool flag = d2 != d1 && !this.playerData.InDecline;
    this.ratingChange.SetText("+{0:0.00}", (float) (d2 - d1));
    this.ratingChange.gameObject.SetActive(flag);
    this.currentRatingProgression.Populate(0.0f, (float) targetValue1, 1f);
    this.newRatingProgression.Populate(0.0f, (float) targetValue2, 1f);
    this.playerStateIcon.enabled = !this.playerData.InDecline && d1 < d2;
    this.ratingChange.fontStyle = this.trainingAvailable ? FontStyles.Italic : FontStyles.Normal;
    this.ratingChange.color = this.trainingAvailable ? this.projectedChangeColour : this.confirmedChangeColour;
    this.ratingLevelUpNextRunIndicator.SetActive(this.playerData.WillLevelUpNextTraining);
    if (this.playerData.WillLevelUpNextTraining)
      this.newRatingProgression.SetMaxValue();
    if (!this.playerData.InDecline)
      return;
    this.currentRatingProgression.SetBarColour(this.inDeclineColour);
  }

  private void PopulateInjuredPlayer()
  {
    double displayRatingPrecise = this.playerData.DisplayRatingPrecise;
    this.playerStateIcon.enabled = false;
    this.currentRatingProgression.Populate(0.0f, (float) (displayRatingPrecise - Math.Truncate(displayRatingPrecise)), 1f);
    this.newRatingProgression.gameObject.SetActive(false);
    this.ratingChange.gameObject.SetActive(false);
  }

  private void SetPlayerFitness()
  {
    this.fitnessProgression.Populate(0.0f, (float) this.playerData.Fitness, 100f);
    this.injuredIcon.enabled = this.playerData.IsInjured;
    if (this.playerData.IsInjured)
      return;
    this.currentRatingProgression.SetBarColour(App.instance.getColourForFitnessText((float) this.playerData.Fitness));
    float num;
    if (this.trainingAvailable)
    {
      int fitness = (int) this.playerData.Fitness;
      num = (float) ((int) this.playerData.GetProjectedFitnessIncrease() - fitness);
    }
    else
      num = (float) ((int) this.playerData.Fitness - (int) this.playerData.StatusInfo.PreTrainingFitness);
    this.fitnessChange.SetText("+{0}%", num);
    this.projectedFitnessProgression.Populate(0.0f, (float) this.playerData.Fitness + num, 100f);
    this.fitnessChange.fontStyle = this.trainingAvailable ? FontStyles.Italic : FontStyles.Normal;
    this.fitnessChange.color = this.trainingAvailable ? this.projectedChangeColour : this.confirmedChangeColour;
    this.fitnessChange.gameObject.SetActive((double) num > 0.0);
  }

  private void SetPlayerCohesion()
  {
    PlayerTeamCohesion teamCohesion = this.playerData.TeamCohesion;
    this.chemistry.Populate(teamCohesion.Total);
    float num1;
    if (this.trainingAvailable)
    {
      num1 = (float) teamCohesion.ProjectedTotal(global::Training.GetProjectedCohesionIncreaseForPlayer(this.playerData)) - (float) teamCohesion.Total;
    }
    else
    {
      int num2 = this.playerData.StatusInfo.PreTrainingCohesion == 0 ? teamCohesion.Total : this.playerData.StatusInfo.PreTrainingCohesion;
      num1 = (float) (teamCohesion.Total - num2);
    }
    this.chemistryChange.SetText("+{0}", num1);
    this.chemistryChange.fontStyle = this.trainingAvailable ? FontStyles.Italic : FontStyles.Normal;
    this.chemistryChange.color = this.trainingAvailable ? this.projectedChangeColour : this.confirmedChangeColour;
    this.chemistryChange.gameObject.SetActive((double) num1 > 0.0);
  }
}
