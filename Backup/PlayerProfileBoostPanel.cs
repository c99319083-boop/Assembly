// Decompiled with JetBrains decompiler
// Type: PlayerProfileBoostPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using SMSeries.UI;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class PlayerProfileBoostPanel : MonoBehaviour
{
  public const int MaxLoadingProgress = 90;
  public const int FitnessBoostRestoreAmount = 10;
  private int playerID;
  private PlayerData playerData;
  private InternationalPlayer internationalPlayer;
  private DateTime newReturnDate;
  private int banLength;
  private int moraleBoostsUsed;
  private int suspensionBoostsUsed;
  private int fitnessBoostsUsed;
  private int injuryBoostsUsed;
  private int chemistryBoostsUsed;
  private int projectedMorale;
  private int projectedBansLifted;
  private int projectChemistry;
  private float projectedFitness;
  private TextMeshProUGUI playerCondition;
  private bool isOwnPlayer;
  public Animator boostsAnimator;
  [Header("Fitness")]
  [SerializeField]
  private ProgressionBar fitnessProgression;
  [SerializeField]
  private Image injuryIcon;
  [SerializeField]
  private Button fitnessToolTipButton;
  [SerializeField]
  private RewardAdButton fitnessAdButton;
  [SerializeField]
  private TMP_Text pendingFitnessBoosts;
  [SerializeField]
  private Button fitnessPositiveButton;
  [SerializeField]
  private Button fitnessNegativeButton;
  [Header("Chemistry")]
  [SerializeField]
  private ChemistryIcon chemistryIcon;
  [SerializeField]
  private Button chemistryToolTipButton;
  [SerializeField]
  private RewardAdButton chemistryAdButton;
  [SerializeField]
  private TMP_Text pendingChemistryBoosts;
  [SerializeField]
  private Button chemistryNegativeButton;
  [SerializeField]
  private Button chemistryPositiveButton;
  [Header("Morale")]
  [SerializeField]
  private MoraleIcon moraleDonut;
  [SerializeField]
  private TMP_Text moraleText;
  [SerializeField]
  private Button moraleToolTipButton;
  [SerializeField]
  private RewardAdButton moraleAdButton;
  [SerializeField]
  private TMP_Text pendingMoraleBoosts;
  [SerializeField]
  private Button moralePositiveButton;
  [SerializeField]
  private Button moraleNegativeButton;
  [Header("Suspension")]
  [SerializeField]
  private Button suspensionToolTipButton;
  [SerializeField]
  private RewardAdButton suspensionAdButton;
  [SerializeField]
  private TMP_Text pendingSuspensionBoosts;
  [SerializeField]
  private Button suspendedPositiveButton;
  [SerializeField]
  private Button suspendedNegativeButton;
  [Header("Other")]
  [SerializeField]
  private TMP_Text availableBoosts;
  [SerializeField]
  private PurchaseButton applyBoostButton;

  private PlayerStatusInfo PlayerStatus
  {
    get
    {
      return !global::UI.IsClubMode ? (PlayerStatusInfo) this.internationalPlayer.Status : this.playerData.StatusInfo;
    }
  }

  private byte Fitness
  {
    get
    {
      return global::UI.IsClubMode || !this.isOwnPlayer ? this.playerData.Fitness : this.internationalPlayer.Fitness;
    }
  }

  private byte Morale
  {
    get
    {
      return global::UI.IsClubMode || !this.isOwnPlayer ? this.playerData.Morale : this.internationalPlayer.Morale;
    }
  }

  private PlayerTeamCohesion Cohesion
  {
    get
    {
      return global::UI.IsClubMode || !this.isOwnPlayer ? this.playerData.TeamCohesion : this.internationalPlayer.Cohesion;
    }
  }

  private int BoostsUsed
  {
    get
    {
      return this.moraleBoostsUsed + this.fitnessBoostsUsed + this.chemistryBoostsUsed + this.suspensionBoostsUsed + this.injuryBoostsUsed;
    }
  }

  private void OnEnable()
  {
    AdMobController.OnGiveBoostCallback += new Action<int>(this.OnPlayerBoosted);
  }

  private void OnDisable()
  {
    AdMobController.OnGiveBoostCallback -= new Action<int>(this.OnPlayerBoosted);
  }

  private void OnPlayerBoosted(int playerID)
  {
    if (this.playerData.Id != playerID)
      return;
    this.InitialiseBoostPanel(this.playerData);
  }

  public void InitialiseBoostPanel(PlayerData data)
  {
    this.playerData = data;
    this.playerID = data.Id;
    bool flag = false;
    if (global::UI.Mode == GameMode.International)
    {
      flag = Game.instance.CurrentManagedInternationalTeam.Squad.Players.Contains(data);
      if (flag)
        this.internationalPlayer = InternationalController.Instance.PlayerController.Get(this.playerData);
    }
    this.ResetBoostsUsed();
    this.isOwnPlayer = global::UI.Mode != GameMode.Club ? this.playerData.CountryDataId == Game.instance.CurrentManagedAssociationId & flag : (int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID();
    if (this.isOwnPlayer)
      this.DrawOwnPlayer();
    else
      this.DrawNotOwnPlayer();
  }

  private void ResetBoostsUsed()
  {
    this.moraleBoostsUsed = 0;
    this.suspensionBoostsUsed = 0;
    this.fitnessBoostsUsed = 0;
    this.chemistryBoostsUsed = 0;
    this.injuryBoostsUsed = 0;
  }

  private void DrawNotOwnPlayer()
  {
    this.isOwnPlayer = false;
    this.SetProjectedValues();
    this.DrawMoraleInformation();
    this.DrawFitnessInformation();
    if (global::UI.Mode == GameMode.Club)
      this.DrawSuspensionInformation();
    else
      this.DrawInternationalSuspensions();
    this.DrawChemistryInformation();
  }

  private void DrawOwnPlayer()
  {
    this.isOwnPlayer = true;
    this.SetProjectedValues();
    this.DrawMoraleInformation();
    this.DrawFitnessInformation();
    if (global::UI.Mode == GameMode.Club)
      this.DrawSuspensionInformation();
    else
      this.DrawInternationalSuspensions();
    this.DrawChemistryInformation();
    if (!(this.gameObject.name == "BoostsExtended"))
      return;
    this.transform.Find("Boost/HideBoosts").GetComponent<Button>().interactable = true;
    this.DrawMoraleExtendedElements();
    this.DrawFitnessExtendedElements();
    this.DrawChemistryExtendedElements();
    this.DrawSuspensionExtendedElements();
    this.DrawBottomPanel();
    this.GreyOutButtons();
  }

  private void SetProjectedValues()
  {
    this.projectedMorale = (int) this.Morale;
    this.projectedFitness = (float) this.Fitness;
    if (!this.isOwnPlayer)
      return;
    this.projectChemistry = this.Cohesion.Total;
  }

  private void DrawBottomPanel()
  {
    this.availableBoosts.SetText("x{0}", (float) CustomerDataController.Instance.BoostsBalance);
    this.SetupApplyBoostsButton();
  }

  public void DrawMoraleInformation()
  {
    this.moraleDonut.Populate((int) this.playerData.Morale);
    this.moraleText.text = Player.MoraleValueToString(this.projectedMorale);
    this.moraleToolTipButton.gameObject.SetActive(this.isOwnPlayer);
    if (!this.isOwnPlayer)
      return;
    this.moraleToolTipButton.onClick.RemoveAllListeners();
    this.moraleToolTipButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileToolTipModal(BoostType.Morale, this.playerID)));
  }

  private void DrawFitnessInformation()
  {
    Transform transform = this.transform.Find("Panel/Fitness");
    this.fitnessProgression.Populate(0.0f, this.projectedFitness, 100f);
    this.playerCondition = transform.Find("Container/Panel/Text").GetComponent<TextMeshProUGUI>();
    this.injuryIcon.enabled = this.playerData.IsInjured;
    if (this.playerData.IsInjured)
      this.DrawInjuredFitnessBar();
    else if (this.playerData.IsNotMatchFit)
      this.playerCondition.text = Translation.GetText("not-match-fit");
    else
      this.playerCondition.text = "-";
    this.fitnessToolTipButton.gameObject.SetActive(this.isOwnPlayer);
    if (!this.isOwnPlayer)
      return;
    this.fitnessToolTipButton.onClick.RemoveAllListeners();
    this.fitnessToolTipButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileToolTipModal(BoostType.Fitness, this.playerID)));
  }

  private void DrawInjuredFitnessBar()
  {
    this.newReturnDate = this.playerData.InjuryReturnDate;
    TimeSpan timeSpan = this.newReturnDate - Game.instance.CurrentDate;
    this.playerCondition.text = this.playerData.InjuryName + Environment.NewLine;
    if (timeSpan.TotalDays > 10.0)
    {
      TextMeshProUGUI playerCondition = this.playerCondition;
      playerCondition.text = $"{playerCondition.text}{Math.Ceiling(timeSpan.TotalDays / 7.0).ToString()} {Translation.GetText("weeks")} ({TimeDateHelpers.FormatShortDateForVersion(this.newReturnDate)})";
    }
    else
      this.playerCondition.text += Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
      {
        {
          "number",
          Math.Ceiling(timeSpan.TotalDays).ToString()
        }
      });
    this.injuryIcon.enabled = true;
  }

  private void DrawSuspensionInformation()
  {
    this.banLength = 0;
    Association association;
    int num1;
    if (Game.instance.g_association.TryGetValue(Game.CurrentUserClubAssociationID, out association) && association.MatchBan.TryGetValue(this.playerID, out num1))
      this.banLength = num1;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(this.playerData.ClubId);
    int num2;
    if (nextFixtureForTeam != null && Game.instance.g_competitions.ContainsKey(nextFixtureForTeam.fixture.CompetitionID) && Game.instance.g_competitions[nextFixtureForTeam.fixture.CompetitionID].MatchBan.TryGetValue(this.playerID, out num2))
      this.banLength += num2;
    this.transform.Find("Panel/Suspensions/Container/Panel/Text").GetComponent<TMP_Text>().SetText(Translation.GetText("banned-player-text") + " {0}", (float) this.banLength);
    this.PopulateSuspensionToolTip();
  }

  private void DrawInternationalSuspensions()
  {
    this.banLength = 0;
    Competition competition;
    if (Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
    {
      PlayerSuspensions suspensions = competition.Suspensions;
      if (suspensions.IsPlayerSuspended(this.playerID))
        this.banLength = suspensions.MatchBanCount(this.playerID);
    }
    this.transform.Find("Panel/Suspensions/Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("banned-player-text")} {this.banLength.ToString()}";
    this.PopulateSuspensionToolTip();
  }

  private void PopulateSuspensionToolTip()
  {
    if (this.isOwnPlayer)
    {
      this.suspensionToolTipButton.onClick.RemoveAllListeners();
      this.suspensionToolTipButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileToolTipModal(BoostType.Suspension, this.playerID)));
    }
    this.suspensionToolTipButton.gameObject.SetActive(this.isOwnPlayer);
  }

  private void DrawChemistryInformation()
  {
    Transform transform = this.transform.Find("Panel/Chemistry");
    transform.Find("Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = "-";
    if (this.isOwnPlayer)
    {
      transform.Find("Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = Player.TeamChemistryValueToString(this.projectChemistry);
      this.chemistryToolTipButton.onClick.RemoveAllListeners();
      this.chemistryToolTipButton.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileToolTipModal(BoostType.Chemistry, this.playerID)));
    }
    this.chemistryIcon.Populate(this.projectChemistry);
    this.chemistryToolTipButton.gameObject.SetActive(this.isOwnPlayer);
  }

  private void DrawMoraleExtendedElements()
  {
    this.pendingMoraleBoosts.text = "x" + this.moraleBoostsUsed.ToString();
    this.projectedMorale = (int) this.Morale;
    this.SetMoralePlusButton();
    this.SetMoraleMinusButton();
    this.SetMoraleRewardAdButton();
  }

  private void SetMoraleMinusButton()
  {
    this.moraleNegativeButton.onClick.RemoveAllListeners();
    this.moraleNegativeButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.moraleBoostsUsed > 0)
        --this.moraleBoostsUsed;
      this.boostsAnimator.Play("MoraleBoost");
      this.UpdateBoostPlayerRow(BoostType.Morale, false);
      this.transform.Find("Panel/Morale/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + this.moraleBoostsUsed.ToString();
    }));
  }

  private void SetMoralePlusButton()
  {
    int maximumBoosts = 10 - (int) this.Morale;
    this.moralePositiveButton.onClick.RemoveAllListeners();
    this.moralePositiveButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.moraleBoostsUsed < maximumBoosts)
        ++this.moraleBoostsUsed;
      this.boostsAnimator.Play("MoraleBoost");
      this.UpdateBoostPlayerRow(BoostType.Morale, true);
      this.transform.Find("Panel/Morale/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + this.moraleBoostsUsed.ToString();
    }));
  }

  private void SetMoraleRewardAdButton()
  {
    this.moraleAdButton.onClick.RemoveAllListeners();
    this.moraleAdButton.onClick.AddListener((UnityAction) (() => this.AdvertButtonOnClick(RewardVideoType.MoraleBoost)));
    this.moraleAdButton.ToggleInteractable(this.Morale >= (byte) 10);
  }

  private void DrawFitnessExtendedElements()
  {
    this.pendingFitnessBoosts.text = "x" + this.fitnessBoostsUsed.ToString();
    this.SetFitnessMinusButton();
    this.SetFitnessPlusButton();
    if (this.playerData.IsInjured)
      this.SetInjuryRewardAdButton();
    else if (this.Fitness < (byte) 95)
      this.SetFitnessRewardAdButton();
    else
      this.fitnessAdButton.ToggleInteractable(this.playerData.IsInjured || this.Fitness < (byte) 95);
  }

  private void SetFitnessMinusButton()
  {
    this.projectedFitness = (float) this.Fitness;
    this.fitnessNegativeButton.onClick.RemoveAllListeners();
    this.fitnessNegativeButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.playerData.IsInjured)
      {
        if (this.fitnessBoostsUsed > 0)
          --this.fitnessBoostsUsed;
        else if (this.injuryBoostsUsed > 0)
          --this.injuryBoostsUsed;
        int num = this.injuryBoostsUsed + this.fitnessBoostsUsed;
        this.boostsAnimator.Play("BoostFitness");
        this.UpdateBoostPlayerRow(BoostType.Injury, false);
        this.transform.Find("Panel/Fitness/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + num.ToString();
      }
      else
      {
        if (this.fitnessBoostsUsed > 0)
          --this.fitnessBoostsUsed;
        this.boostsAnimator.Play("BoostFitness");
        this.UpdateBoostPlayerRow(BoostType.Fitness, false);
        this.transform.Find("Panel/Fitness/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + this.fitnessBoostsUsed.ToString();
      }
    }));
  }

  private void SetFitnessPlusButton()
  {
    this.fitnessPositiveButton.onClick.RemoveAllListeners();
    this.fitnessPositiveButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.playerData.IsInjured)
      {
        int num1 = (int) Math.Ceiling((double) (100 - (int) this.Fitness) / 10.0);
        if (this.newReturnDate > Game.instance.CurrentDate)
          ++this.injuryBoostsUsed;
        else if (this.fitnessBoostsUsed < num1)
          ++this.fitnessBoostsUsed;
        int num2 = this.injuryBoostsUsed + this.fitnessBoostsUsed;
        this.boostsAnimator.Play("BoostFitness");
        this.UpdateBoostPlayerRow(BoostType.Injury, true);
        this.transform.Find("Panel/Fitness/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + num2.ToString();
      }
      else
      {
        if (this.fitnessBoostsUsed < (int) Math.Ceiling((double) (100 - (int) this.Fitness) / 10.0))
          ++this.fitnessBoostsUsed;
        this.boostsAnimator.Play("BoostFitness");
        this.UpdateBoostPlayerRow(BoostType.Fitness, true);
        this.transform.Find("Panel/Fitness/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + this.fitnessBoostsUsed.ToString();
      }
    }));
  }

  private void SetInjuryRewardAdButton()
  {
    this.fitnessAdButton.interactable = true;
    this.fitnessAdButton.onClick.RemoveAllListeners();
    this.fitnessAdButton.onClick.AddListener((UnityAction) (() => this.AdvertButtonOnClick(RewardVideoType.HealBoost)));
  }

  private void SetFitnessRewardAdButton()
  {
    this.fitnessAdButton.interactable = true;
    this.fitnessAdButton.onClick.RemoveAllListeners();
    this.fitnessAdButton.onClick.AddListener((UnityAction) (() => this.AdvertButtonOnClick(RewardVideoType.FitnessBoost)));
  }

  private void DrawChemistryExtendedElements()
  {
    this.pendingChemistryBoosts.text = "x" + this.chemistryBoostsUsed.ToString();
    this.SetChemistryMinusButton();
    this.SetChemistryPlusButton();
    this.SetChemistryRewardAdButton();
  }

  private void SetChemistryMinusButton()
  {
    this.chemistryNegativeButton.onClick.RemoveAllListeners();
    this.chemistryNegativeButton.onClick.AddListener((UnityAction) (() =>
    {
      --this.chemistryBoostsUsed;
      this.boostsAnimator.Play("BoostChem");
      this.UpdateBoostPlayerRow(BoostType.Chemistry, false);
      this.RefreshChemistryPanel();
    }));
  }

  private void SetChemistryPlusButton()
  {
    this.chemistryPositiveButton.onClick.RemoveAllListeners();
    this.chemistryPositiveButton.onClick.AddListener((UnityAction) (() =>
    {
      ++this.chemistryBoostsUsed;
      this.boostsAnimator.Play("BoostChem");
      this.UpdateBoostPlayerRow(BoostType.Chemistry, true);
      this.RefreshChemistryPanel();
    }));
  }

  private void SetChemistryRewardAdButton()
  {
    this.chemistryAdButton.onClick.RemoveAllListeners();
    this.chemistryAdButton.onClick.AddListener((UnityAction) (() => this.AdvertButtonOnClick(RewardVideoType.ChemistryBoost)));
    this.chemistryAdButton.ToggleInteractable((double) this.Cohesion.TrainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training && this.projectChemistry < 100);
  }

  private void RefreshChemistryPanel()
  {
    this.transform.Find("Panel/Chemistry/Container/BoostOptions/Value").GetComponent<TextMeshProUGUI>().text = "x" + this.chemistryBoostsUsed.ToString();
    this.ToggleApplyBoostsButton();
  }

  private void DrawSuspensionExtendedElements()
  {
    this.pendingSuspensionBoosts.text = "x" + this.suspensionBoostsUsed.ToString();
    this.SetSuspensionMinusButton();
    this.SetSuspensionPlusButton();
    this.SetSuspensionRewardAdButton();
  }

  private void SetSuspensionMinusButton()
  {
    this.suspendedNegativeButton.onClick.RemoveAllListeners();
    this.suspendedNegativeButton.onClick.AddListener((UnityAction) (() =>
    {
      if (this.suspensionBoostsUsed <= 0)
        return;
      --this.suspensionBoostsUsed;
      this.boostsAnimator.Play("PlayerBoostSuspension");
      this.UpdateBoostPlayerRow(BoostType.Suspension, false);
    }));
  }

  private void SetSuspensionPlusButton()
  {
    this.suspendedPositiveButton.onClick.RemoveAllListeners();
    this.suspendedPositiveButton.onClick.AddListener((UnityAction) (() =>
    {
      if (global::UI.Mode == GameMode.Club)
      {
        NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(this.playerData.ClubId);
        if (this.suspensionBoostsUsed < this.playerData.SuspendedNumGames(this.playerData.AssociationID, nextFixtureForTeam == null ? eCompetitionType.League : nextFixtureForTeam.fixture.competitiontype, nextFixtureForTeam == null ? (CompetitionID) this.playerData.ClubData.LeagueID : nextFixtureForTeam.fixture.CompetitionID))
          ++this.suspensionBoostsUsed;
      }
      else
      {
        Competition competition;
        if (Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
        {
          PlayerSuspensions suspensions = competition.Suspensions;
          if (suspensions.IsPlayerSuspended(this.playerData.Id) && this.suspensionBoostsUsed < suspensions.MatchBanCount(this.playerData.Id))
            ++this.suspensionBoostsUsed;
        }
      }
      this.boostsAnimator.Play("PlayerBoostSuspension");
      this.UpdateBoostPlayerRow(BoostType.Suspension, true);
    }));
  }

  private void SetSuspensionRewardAdButton()
  {
    this.suspensionAdButton.onClick.RemoveAllListeners();
    this.suspensionAdButton.onClick.AddListener((UnityAction) (() => this.AdvertButtonOnClick(RewardVideoType.SuspensionBoost)));
    this.suspensionAdButton.ToggleInteractable(this.projectedBansLifted < this.banLength);
  }

  private void SetupApplyBoostsButton()
  {
    this.ToggleApplyBoostsButton();
    this.applyBoostButton.onClick.RemoveAllListeners();
    this.applyBoostButton.onClick.AddListener(new UnityAction(this.OnClickApplyBoostsButton));
  }

  private void OnClickApplyBoostsButton()
  {
    this.applyBoostButton.interactable = false;
    this.ProcessBoosts();
  }

  public void ToggleApplyBoostsButton()
  {
    this.applyBoostButton.Populate(this.BoostsUsed);
    this.applyBoostButton.interactable = this.BoostsUsed > 0;
  }

  public void UpdateBoostPlayerRow(BoostType boostType, bool positive)
  {
    switch (boostType)
    {
      case BoostType.Fitness:
        this.fitnessProgression.Populate(this.projectedFitness, positive ? Mathf.Clamp(this.projectedFitness += 10f, 0.0f, 100f) : (this.projectedFitness -= 10f), 100f);
        break;
      case BoostType.Morale:
        this.projectedMorale = positive ? ++this.projectedMorale : --this.projectedMorale;
        this.moraleDonut.Populate(this.projectedMorale);
        this.transform.Find("Panel/Morale/Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = Player.MoraleValueToString(this.projectedMorale);
        break;
      case BoostType.Chemistry:
        int projectChemistry = this.projectChemistry;
        this.projectChemistry = positive ? Mathf.Clamp(projectChemistry + 10, 0, 100) : Mathf.Clamp(projectChemistry - 10, this.Cohesion.Total, projectChemistry);
        this.chemistryIcon.Populate(this.projectChemistry);
        this.transform.Find("Panel/Chemistry/Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = Player.TeamChemistryValueToString(this.projectChemistry);
        break;
      case BoostType.Suspension:
        this.projectedBansLifted = positive ? ++this.projectedBansLifted : --this.projectedBansLifted;
        this.pendingSuspensionBoosts.text = "x" + this.suspensionBoostsUsed.ToString();
        this.transform.Find("Panel/Suspensions/Container/Panel/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("banned-player-text")} {(this.banLength - this.projectedBansLifted).ToString()}";
        break;
      case BoostType.Injury:
        this.UpdateInjuryPanel(positive);
        break;
      default:
        throw new ArgumentException();
    }
    this.GreyOutButtons();
    this.ToggleApplyBoostsButton();
  }

  private void UpdateInjuryPanel(bool positive)
  {
    this.newReturnDate = this.playerData.InjuryReturnDate.AddDays((double) (-7 * this.injuryBoostsUsed));
    this.fitnessProgression.Populate(this.projectedFitness, positive ? Mathf.Clamp(this.projectedFitness += 10f, 0.0f, 100f) : (this.projectedFitness -= 10f), 100f);
    bool flag = this.newReturnDate <= Game.instance.CurrentDate || (double) this.projectedFitness >= 100.0 && (double) this.projectedFitness != (double) this.playerData.Fitness;
    this.injuryIcon.enabled = !flag;
    if (flag)
    {
      this.playerCondition.text = Translation.GetText("fully-healed");
    }
    else
    {
      TimeSpan timeSpan = this.newReturnDate - Game.instance.CurrentDate;
      this.playerCondition.text = this.playerData.InjuryName + Environment.NewLine;
      if (timeSpan.TotalDays > 10.0)
      {
        TextMeshProUGUI playerCondition = this.playerCondition;
        playerCondition.text = $"{playerCondition.text}{Math.Ceiling(timeSpan.TotalDays / 7.0).ToString()} {Translation.GetText("weeks")} ({TimeDateHelpers.FormatShortDateForVersion(this.newReturnDate)})";
      }
      else
        this.playerCondition.text += Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
        {
          {
            "number",
            Math.Ceiling(timeSpan.TotalDays).ToString()
          }
        });
      this.injuryIcon.enabled = timeSpan.TotalDays > 0.0;
    }
  }

  private void GreyOutButtons()
  {
    if (this.playerData.IsInjured)
    {
      if (this.playerData.Fitness >= (byte) 100)
        this.fitnessPositiveButton.interactable = (double) this.projectedFitness < 110.0;
      else
        this.fitnessPositiveButton.interactable = (double) this.projectedFitness < 100.0;
      this.fitnessNegativeButton.interactable = (double) this.projectedFitness > (double) this.playerData.Fitness;
      this.fitnessAdButton.ToggleInteractable(this.playerData.InjuryReturnDate > Game.instance.CurrentDate);
    }
    else
    {
      this.fitnessNegativeButton.interactable = (double) this.projectedFitness != (double) this.Fitness;
      this.fitnessPositiveButton.interactable = (double) this.projectedFitness < 100.0;
      this.fitnessAdButton.ToggleInteractable(this.Fitness < (byte) 100 && (double) this.projectedFitness < 100.0);
    }
    this.moraleNegativeButton.interactable = this.projectedMorale != (int) this.Morale;
    this.moralePositiveButton.interactable = this.projectedMorale < 10;
    this.moraleAdButton.ToggleInteractable(this.Morale < (byte) 10 && this.projectedMorale < 10);
    this.chemistryNegativeButton.interactable = this.projectChemistry > this.Cohesion.Total;
    this.chemistryPositiveButton.interactable = (double) this.Cohesion.TrainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training && this.projectChemistry < 100;
    this.chemistryAdButton.ToggleInteractable((double) this.Cohesion.TrainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training && this.projectChemistry < 100);
    this.suspendedNegativeButton.interactable = this.suspensionBoostsUsed >= 1;
    this.suspendedPositiveButton.interactable = this.banLength - this.projectedBansLifted > 0 && this.banLength > 0;
    this.suspensionAdButton.ToggleInteractable(this.banLength > 0 && this.banLength - this.projectedBansLifted > 0);
  }

  private void ProcessBoosts()
  {
    this.MakeButtonsUnInteractable();
    if (this.BoostsUsed <= CustomerDataController.Instance.BoostsBalance)
      this.ApplyBoosts();
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Boosts, this.BoostsUsed);
  }

  private void MakeButtonsUnInteractable()
  {
    this.chemistryAdButton.ToggleInteractable(false);
    this.fitnessAdButton.ToggleInteractable(false);
    this.moraleAdButton.ToggleInteractable(false);
    this.suspensionAdButton.ToggleInteractable(false);
  }

  private async void ApplyBoosts()
  {
    PlayerProfileBoostPanel profileBoostPanel = this;
    global::UI.GetInstance().loadingScreen.DisplayProgress(Translation.GetText("apply-boosts"));
    int index = 0;
    int boostTypesUsed = 0;
    boostTypesUsed = profileBoostPanel.moraleBoostsUsed > 0 ? ++boostTypesUsed : boostTypesUsed;
    boostTypesUsed = profileBoostPanel.fitnessBoostsUsed > 0 ? ++boostTypesUsed : boostTypesUsed;
    boostTypesUsed = profileBoostPanel.chemistryBoostsUsed > 0 ? ++boostTypesUsed : boostTypesUsed;
    boostTypesUsed = profileBoostPanel.suspensionBoostsUsed > 0 ? ++boostTypesUsed : boostTypesUsed;
    boostTypesUsed = profileBoostPanel.injuryBoostsUsed > 0 ? ++boostTypesUsed : boostTypesUsed;
    int progress = (index + 1) * 90 / boostTypesUsed;
    UniTask uniTask;
    if (profileBoostPanel.moraleBoostsUsed > 0)
    {
      LoadingProgress.Report((float) progress, Translation.GetText("loading-please-wait"));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      await CustomerDataController.Instance.ConsumeItem(profileBoostPanel.moraleBoostsUsed, 0, new AjaxRequestUnityWebRequestCallback(profileBoostPanel.BoostMoraleCallback));
      profileBoostPanel.DrawMoraleInformation();
      ++index;
      progress = (index + 1) * 90 / boostTypesUsed;
    }
    if (profileBoostPanel.fitnessBoostsUsed > 0)
    {
      LoadingProgress.Report((float) progress, Translation.GetText("loading-please-wait"));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      await CustomerDataController.Instance.ConsumeItem(profileBoostPanel.fitnessBoostsUsed, 0, new AjaxRequestUnityWebRequestCallback(profileBoostPanel.BoostFitnessCallback));
      ++index;
      progress = (index + 1) * 90 / boostTypesUsed;
    }
    if (profileBoostPanel.chemistryBoostsUsed > 0)
    {
      LoadingProgress.Report((float) progress, Translation.GetText("loading-please-wait"));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      await CustomerDataController.Instance.ConsumeItem(profileBoostPanel.chemistryBoostsUsed, 0, new AjaxRequestUnityWebRequestCallback(profileBoostPanel.BoostChemistryCallback));
      profileBoostPanel.DrawChemistryInformation();
      ++index;
      progress = (index + 1) * 90 / boostTypesUsed;
    }
    if (profileBoostPanel.suspensionBoostsUsed > 0)
    {
      profileBoostPanel.banLength -= profileBoostPanel.suspensionBoostsUsed;
      LoadingProgress.Report((float) progress, Translation.GetText("loading-please-wait"));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      await CustomerDataController.Instance.ConsumeItem(profileBoostPanel.suspensionBoostsUsed, 0, new AjaxRequestUnityWebRequestCallback(profileBoostPanel.ReduceSuspensionCallback));
      profileBoostPanel.suspensionBoostsUsed = 0;
      profileBoostPanel.projectedBansLifted = 0;
      ++index;
      progress = (index + 1) * 90 / boostTypesUsed;
    }
    if (profileBoostPanel.injuryBoostsUsed > 0)
    {
      LoadingProgress.Report((float) progress, Translation.GetText("loading-please-wait"));
      uniTask = UniTask.DelayFrame(1);
      await uniTask;
      await CustomerDataController.Instance.ConsumeItem(profileBoostPanel.injuryBoostsUsed, 0, new AjaxRequestUnityWebRequestCallback(profileBoostPanel.HealCallback));
      ++index;
      int num = (index + 1) * 90 / boostTypesUsed;
    }
    Save.SaveData();
    profileBoostPanel.UpdateSquadRow();
    LoadingProgress.Report(100f, Translation.GetText("loading-please-wait"));
    profileBoostPanel.CloseBoostPanel();
  }

  private void CloseBoostPanel()
  {
    PlayerProfileOverviewScreen.Instance().CloseBoostPanelAnimation();
    this.ResetBoostsUsed();
  }

  private void BoostMoraleCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    AnalyticsController.TrackBoostOutEvent(BoostType.Morale, "Token");
    ObjectivesController.Instance.UpdateDailyObjective(ClubObjectiveSubType.DailyBoostMorale3);
    int num = (int) data["updatedvalues"][(object) "Boosts"];
    int amount = (int) data["originalinput"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num);
    this.playerData.ApplyMoraleBoost(amount, this.PlayerStatus);
  }

  private void BoostFitnessCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    AnalyticsController.TrackBoostOutEvent(BoostType.Fitness, "Token");
    ObjectivesController.Instance.UpdateDailyObjective(ClubObjectiveSubType.DailyBoostFitness3);
    int num1 = (int) data["updatedvalues"][(object) "Boosts"];
    int num2 = (int) data["originalinput"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num1);
    this.playerData.ApplyFitnessBoost(10 * num2, this.PlayerStatus);
    this.DrawFitnessInformation();
  }

  private void HealCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    AnalyticsController.TrackBoostOutEvent(BoostType.Injury, "Token");
    int num1 = (int) data["updatedvalues"][(object) "Boosts"];
    int num2 = (int) data["originalinput"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num1);
    if (this.playerData.IsInjured)
    {
      this.playerData.ApplyFitnessBoost(10 * num2, this.PlayerStatus);
      if (this.playerData.Fitness < (byte) 100)
        Game.instance.g_injuredPlayers.ReduceInjuryLength(this.playerID, -7 * num2);
      else
        Game.instance.g_injuredPlayers.ForceRecover(this.playerID);
    }
    Action<int> onPlayerBoosted = PlayerData.OnPlayerBoosted;
    if (onPlayerBoosted == null)
      return;
    onPlayerBoosted(this.playerID);
  }

  private void BoostChemistryCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    AnalyticsController.TrackBoostOutEvent(BoostType.Chemistry, "Token");
    ObjectivesController.Instance.UpdateDailyObjective(ClubObjectiveSubType.DailyBoostChemistry3);
    int num = (int) data["updatedvalues"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num);
    float amount = (float) ((int) data["originalinput"][(object) "Boosts"] * 10);
    if (global::UI.IsClubMode)
    {
      float trainingAmount = this.Cohesion.TrainingAmount;
      float matchAmount = this.Cohesion.MatchAmount;
      if ((double) trainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training)
      {
        this.Cohesion.AlterTrainingCohesion(amount);
        amount = (double) amount > (double) PlayerTeamCohesion.PercentageDistribution.Training - (double) trainingAmount ? amount - ((float) PlayerTeamCohesion.PercentageDistribution.Training - trainingAmount) : 0.0f;
      }
      if ((double) amount > 0.0 && (double) matchAmount < (double) PlayerTeamCohesion.PercentageDistribution.Match)
        this.Cohesion.AlterTacticsCohesion(amount);
      Action<int> onPlayerBoosted = PlayerData.OnPlayerBoosted;
      if (onPlayerBoosted == null)
        return;
      onPlayerBoosted(this.playerID);
    }
    else
      this.Cohesion.AlterBoostAmount(amount);
  }

  private void ReduceSuspensionCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    AnalyticsController.TrackBoostOutEvent(BoostType.Suspension, "Token");
    int num = (int) data["updatedvalues"][(object) "Boosts"];
    int boostsSpent = (int) data["originalinput"][(object) "Boosts"];
    CustomerDataController.Instance.SetCurUserBoostAmount(num);
    if (global::UI.Mode == GameMode.Club)
      this.ClubSuspensionCallback(boostsSpent);
    else
      this.InternationalSuspensionCallback(boostsSpent);
  }

  private void ClubSuspensionCallback(int boostsSpent)
  {
    Association association;
    if (Game.instance.g_association.TryGetValue(Game.CurrentUserClubAssociationID, out association) && association.MatchBan.ContainsKey(this.playerID))
    {
      association.MatchBan[this.playerID] -= boostsSpent;
      if (association.MatchBan[this.playerID] <= 0)
        association.MatchBan.Remove(this.playerID);
    }
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition.MatchBan.ContainsKey(this.playerID))
      {
        competition.MatchBan[this.playerID] -= boostsSpent;
        if (competition.MatchBan[this.playerID] <= 0)
          competition.MatchBan.Remove(this.playerID);
      }
    }
  }

  private void InternationalSuspensionCallback(int boostsSpent)
  {
    Competition competition;
    if (!Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
      return;
    PlayerSuspensions suspensions = competition.Suspensions;
    if (!suspensions.IsPlayerSuspended(this.playerID))
      return;
    for (int index = 0; index < boostsSpent; ++index)
      suspensions.ReduceMatchBans(this.playerID);
  }

  private void UpdateSquadRow()
  {
    if (!((UnityEngine.Object) PlayerProfileOverviewScreen.Instance() != (UnityEngine.Object) null))
      return;
    PlayerProfileOverviewScreen.Instance().transform.Find("Boosts").GetComponent<PlayerProfileBoostPanel>().InitialiseBoostPanel(this.playerData);
  }

  private void AdvertButtonOnClick(RewardVideoType videoType)
  {
    AdMobController.Instance.ShowAd(videoType, this.playerID);
  }
}
