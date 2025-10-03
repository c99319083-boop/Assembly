// Decompiled with JetBrains decompiler
// Type: StadiumScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cinemachine;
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
public class StadiumScreen : MonoBehaviour
{
  private const int MaxLevel = 8;
  private const int StandSectionsCount = 8;
  public static Action<StadiumGenerator.StadiumPos> OnChangeStadiumCamera;
  public static System.Action OnResetStadiumCamera;
  public static short UnmanagedClubID = -1;
  [Header("Stadium Navigation")]
  [SerializeField]
  private Button moveLeftButton;
  [SerializeField]
  private Button moveRightButton;
  [Header("Stand Level Slider")]
  [SerializeField]
  private TMP_Text standTitle;
  [SerializeField]
  private Slider standSlider;
  [SerializeField]
  private Button increaseLevelButton;
  [SerializeField]
  private Button decreaseLevelButton;
  [Header("Stand Info")]
  [SerializeField]
  private TMP_Text seasonIncomeCurrent;
  [SerializeField]
  private TMP_Text seasonIncomeExtra;
  [SerializeField]
  private TMP_Text standCapacityCurrent;
  [SerializeField]
  private TMP_Text standCapacityExtra;
  [SerializeField]
  private TMP_Text capacityCurrent;
  [SerializeField]
  private TMP_Text capacityExtra;
  [SerializeField]
  private TMP_Text fanbaseCurrent;
  [SerializeField]
  private TMP_Text fanbaseExtra;
  [SerializeField]
  private TMP_Text averageAttendanceCurrent;
  [SerializeField]
  private GameObject buildTimePanel;
  [SerializeField]
  private TMP_Text buildDuration;
  [SerializeField]
  private TMP_Text buildFinishDate;
  [Header("Build Button")]
  [SerializeField]
  private PurchaseButton buildButton;
  [Header("Cheat Buttons")]
  [SerializeField]
  private PurchaseButton finishNowButton;
  [SerializeField]
  private RewardAdButton watchAdButton;
  [SerializeField]
  private TMP_Text informationText;
  [Header("Confirm Panel")]
  [SerializeField]
  private GameObject confirmPanel;
  private int finishNowCost;
  private int currentStand;
  private int nextStand;
  private int numHomeGames;
  private int standLevelImprovement;
  private bool cameraMoving;
  private double standCost;
  private StadiumPiece[] stadiumPieces;

  public static void ChangeStadiumCamera(StadiumGenerator.StadiumPos stadiumPos)
  {
    Action<StadiumGenerator.StadiumPos> changeStadiumCamera = StadiumScreen.OnChangeStadiumCamera;
    if (changeStadiumCamera == null)
      return;
    changeStadiumCamera(stadiumPos);
  }

  public static void ResetStadiumCamera()
  {
    System.Action resetStadiumCamera = StadiumScreen.OnResetStadiumCamera;
    if (resetStadiumCamera != null)
      resetStadiumCamera();
    CinemachineBrain objectOfType = UnityEngine.Object.FindObjectOfType<CinemachineBrain>();
    if (!((UnityEngine.Object) objectOfType != (UnityEngine.Object) null))
      return;
    objectOfType.transform.localPosition = Vector3.zero;
  }

  private void Awake()
  {
    this.moveLeftButton.onClick.AddListener(new UnityAction(this.MoveStandLeft));
    this.moveRightButton.onClick.AddListener(new UnityAction(this.MoveStandRight));
    this.increaseLevelButton.onClick.AddListener(new UnityAction(this.IncreaseStandLevel));
    this.decreaseLevelButton.onClick.AddListener(new UnityAction(this.DecreaseStandLevel));
    this.standSlider.onValueChanged.AddListener(new UnityAction<float>(this.OnSliderValueChanged));
    this.stadiumPieces = Game.instance.CurrentFacilities.StadiumPieces;
  }

  private void OnEnable() => this.DrawStadiumScreen();

  private void Update()
  {
    if (this.nextStand == this.currentStand)
      return;
    this.currentStand = this.nextStand;
    this.cameraMoving = false;
    this.SetCurrentStandLevel();
    this.ShowPrefabForStand();
    StadiumScreen.ChangeStadiumCamera((StadiumGenerator.StadiumPos) this.currentStand);
  }

  private void OnDisable()
  {
    if (global::UI.GetInstance().g_currentscreen != 4 && (UnityEngine.Object) global::UI.GetInstance().facilities3DPrefab != (UnityEngine.Object) null && global::UI.GetInstance().facilities3DPrefab.activeSelf)
    {
      this.standLevelImprovement = this.stadiumPieces[this.currentStand].pieceLevel;
      this.ShowPrefabForStand();
    }
    System.Action resetStadiumCamera = StadiumScreen.OnResetStadiumCamera;
    if (resetStadiumCamera == null)
      return;
    resetStadiumCamera();
  }

  public void DrawStadiumScreen(bool comingFromUpgrade = false)
  {
    this.cameraMoving = false;
    StadiumScreen.UnmanagedClubID = (short) -1;
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID()));
    this.numHomeGames = (int) leagueFromSeason.NumRounds * ((int) leagueFromSeason.NumClubs - 1) / 2;
    this.transform.Find("Stadiumbuilder").GetComponent<StadiumBuilder>().SetupStadiumInfo();
    if (!comingFromUpgrade)
    {
      this.currentStand = 0;
      this.nextStand = 0;
    }
    StadiumScreen.ChangeStadiumCamera((StadiumGenerator.StadiumPos) this.currentStand);
    this.SetCurrentStandLevel();
  }

  private void OnSliderValueChanged(float value)
  {
    this.SetStandToLevel((int) value);
    this.CloseConfirmPanel();
  }

  private void MoveStandLeft()
  {
    if (this.cameraMoving)
      return;
    this.MoveStand(this.currentStand == 0 ? 7 : this.currentStand - 1);
  }

  private void MoveStandRight()
  {
    if (this.cameraMoving)
      return;
    this.MoveStand((this.currentStand + 1) % 8);
  }

  private void MoveStand(int standToMove)
  {
    this.CloseConfirmPanel();
    this.ResetPreviousStandPrefab();
    this.AdjacentStandReset();
    this.nextStand = standToMove;
    this.cameraMoving = true;
    this.SetCurrentStandLevel();
  }

  private void AdjacentStandReset()
  {
    this.ResetGivenStand(this.currentStand == 0 ? 7 : this.currentStand - 1);
    this.ResetGivenStand((this.currentStand + 1) % 8);
  }

  private void SetCurrentStandLevel()
  {
    this.standLevelImprovement = !this.stadiumPieces[this.currentStand].isCorner || this.stadiumPieces[this.currentStand].pieceLevel != 0 ? this.stadiumPieces[this.currentStand].pieceLevel : 1;
    this.standSlider.minValue = (float) this.standLevelImprovement;
    this.standSlider.maxValue = 8f;
    this.standSlider.value = this.standSlider.minValue;
    this.UpdateStandPanel(this.currentStand);
  }

  private void SetStandToLevel(int level)
  {
    if (this.cameraMoving || this.stadiumPieces[this.currentStand].underConstruction || level > 8)
      return;
    this.standLevelImprovement = level;
    this.UpdateStandPanel(this.currentStand);
    this.ShowPrefabForStand();
  }

  private void IncreaseStandLevel()
  {
    if (this.cameraMoving || this.stadiumPieces[this.currentStand].underConstruction || this.standLevelImprovement + 1 > 8)
      return;
    ++this.standLevelImprovement;
    this.standSlider.value = (float) this.standLevelImprovement;
    this.UpdateStandPanel(this.currentStand);
    this.ShowPrefabForStand();
  }

  private void DecreaseStandLevel()
  {
    if (this.cameraMoving || !this.CanDecreaseStandLevel())
      return;
    --this.standLevelImprovement;
    this.standSlider.value = (float) this.standLevelImprovement;
    this.UpdateStandPanel(this.currentStand);
    this.ShowPrefabForStand();
  }

  private bool CanDecreaseStandLevel()
  {
    if (this.stadiumPieces[this.currentStand].underConstruction)
      return false;
    return !this.stadiumPieces[this.currentStand].isCorner ? this.standLevelImprovement - 1 >= 0 && this.standLevelImprovement - 1 >= this.stadiumPieces[this.currentStand].pieceLevel : this.standLevelImprovement - 1 > 0 && this.standLevelImprovement - 1 >= this.stadiumPieces[this.currentStand].pieceLevel;
  }

  private void CheckForSliderMaxLevel()
  {
    if ((double) this.standSlider.minValue != 8.0)
      return;
    this.standSlider.maxValue = 9f;
    this.standSlider.value = this.standSlider.maxValue;
    this.decreaseLevelButton.interactable = false;
    this.increaseLevelButton.interactable = false;
  }

  private double GetStandCost(StadiumPiece stadiumPiece, int level, int capacityDif)
  {
    return (double) (StadiumStaticData.GetStadiumPieceCapacity(level, stadiumPiece.pieceLocation) * 150 + capacityDif * 2500) * Math.Pow((double) Game.CurrentUserClubData.AverageRatingPrecise / 99.0, 8.0);
  }

  private void UpdateStandPanel(int stand)
  {
    this.transform.Find("Stadiumbuilder/StadiumPanel").Find("StandPanel");
    StadiumPiece constructionPiece = Game.instance.CurrentFacilities.GetUnderConstructionPiece();
    StadiumPiece stadiumPiece = this.stadiumPieces[stand] == constructionPiece ? constructionPiece : this.stadiumPieces[stand];
    int levelImprovement = this.standLevelImprovement;
    int stadiumPieceCapacity1 = StadiumStaticData.GetStadiumPieceCapacity(stadiumPiece.pieceLevel, stadiumPiece.pieceLocation);
    int stadiumPieceCapacity2 = StadiumStaticData.GetStadiumPieceCapacity(levelImprovement, stadiumPiece.pieceLocation);
    int stadiumSize = Club.GetStadiumSize(Game.GetCurrentUserClubID());
    int num = stadiumPieceCapacity2 - stadiumPieceCapacity1;
    this.standCost = this.GetStandCost(stadiumPiece, levelImprovement, num);
    this.standTitle.text = $"{stadiumPiece.GetStandName()} ({Translation.GetText("facilities-level")} {levelImprovement.ToString()})";
    this.PopulateBuildTime(stadiumPiece == constructionPiece, levelImprovement, stadiumPiece.pieceLocation, this.standCost);
    this.PopulateStandCapacity(stadiumPieceCapacity1, num);
    this.PopulateFanbase(stadiumSize, num);
    this.PopulateSeasonIncome(stadiumPieceCapacity1, stadiumPieceCapacity2);
    this.PopulateStadiumCapacity(stadiumSize, num);
    this.PopulateAverageAttendance();
    if (!Game.instance.g_StadiumUpgradeInProgress)
    {
      bool flag = this.PieceIsUpgradable(stadiumPiece, levelImprovement);
      if (flag)
      {
        this.buildButton.GetComponent<Button>().onClick.RemoveAllListeners();
        this.buildButton.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickBuildStand));
      }
      this.informationText.gameObject.SetActive(!flag && levelImprovement == 8);
      this.informationText.text = Translation.GetText("stadium-max-level");
      this.watchAdButton.gameObject.SetActive(false);
      this.finishNowButton.gameObject.SetActive(false);
      this.buildButton.gameObject.SetActive(flag);
      this.buildTimePanel.SetActive(flag);
      this.ToggleSliderInteractable(true);
    }
    else
    {
      bool flag = stadiumPiece == Game.instance.CurrentFacilities.GetUnderConstructionPiece();
      if (flag)
      {
        this.PopulatePieceUnderConstruction();
      }
      else
      {
        this.buildTimePanel.SetActive(false);
        this.informationText.text = Translation.GetText("stadium-in-progress");
        this.ToggleSliderInteractable(true);
      }
      this.watchAdButton.gameObject.SetActive(flag);
      this.finishNowButton.gameObject.SetActive(flag);
      this.informationText.gameObject.SetActive(!flag);
      this.buildButton.gameObject.SetActive(false);
    }
    this.CheckForSliderMaxLevel();
  }

  private void OnClickBuildStand() => this.ShowConfirmPanel(this.standCost);

  private void PopulatePieceUnderConstruction()
  {
    this.finishNowCost = this.GetStadiumPieceFinishNowCost();
    this.buildTimePanel.SetActive(true);
    this.buildButton.gameObject.SetActive(false);
    this.informationText.gameObject.SetActive(false);
    this.finishNowButton.gameObject.SetActive(true);
    this.watchAdButton.gameObject.SetActive(true);
    this.PopulateFinishNowButton();
    this.PopulateWatchAdButton();
    this.ToggleSliderInteractable(false);
  }

  private void PopulateFinishNowButton()
  {
    this.finishNowButton.onClick.RemoveAllListeners();
    this.finishNowButton.onClick.AddListener(new UnityAction(this.OnClickFinishNow));
    this.finishNowButton.Populate(this.finishNowCost);
  }

  private void OnClickFinishNow()
  {
    this.ToggleButtonsInteractable(false);
    this.FinishNowStadiumUpgrade(this.finishNowCost);
  }

  private void PopulateWatchAdButton()
  {
    this.watchAdButton.onClick.RemoveAllListeners();
    this.watchAdButton.onClick.AddListener(new UnityAction(this.OnClickWatchAd));
    this.watchAdButton.GetComponentInChildren<TextMeshProUGUI>().text = $"{Translation.GetText("get-free")}\n1 {Translation.GetText("gn-Week")}";
  }

  private void OnClickWatchAd() => AdMobController.Instance.ShowAd(RewardVideoType.Stadium);

  private void PopulateBuildTime(
    bool buildInProgress,
    int levelToDraw,
    StadiumGenerator.StadiumPos pieceLocation,
    double standCost)
  {
    if (buildInProgress)
    {
      TimeSpan timeSpan = Game.instance.g_StadiumPieceConstructionFinish - Game.instance.CurrentDate;
      TMP_Text buildDuration = this.buildDuration;
      string str;
      if (timeSpan.Days <= 7)
        str = Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
        {
          {
            "number",
            timeSpan.Days.ToString()
          }
        });
      else
        str = $"{(timeSpan.Days / 7).ToString()} {Translation.GetText("weeks")}";
      buildDuration.text = str;
      this.buildFinishDate.SetText(Game.instance.g_StadiumPieceConstructionFinish.DateMonthAbbrvYear());
    }
    else
    {
      int stadiumPieceBuildDays = StadiumStaticData.GetStadiumPieceBuildDays(levelToDraw, pieceLocation);
      this.buildButton.Populate(MonetaryHelpers.GetValueTextPrecise(standCost));
      this.buildDuration.text = $"{(stadiumPieceBuildDays / 7).ToString()} {Translation.GetText("weeks")}";
      this.buildFinishDate.SetText(Game.instance.CurrentDate.AddDays((double) stadiumPieceBuildDays).DateMonthAbbrvYear());
    }
  }

  private void PopulateStandCapacity(int standCapacity, int additionalCapacity)
  {
    this.standCapacityCurrent.text = string.Format("{0:#,###0}", (object) standCapacity);
    this.standCapacityExtra.gameObject.SetActive(additionalCapacity > 0);
    if (additionalCapacity <= 0)
      return;
    this.standCapacityExtra.text = "+" + string.Format("{0:#,###0}", (object) additionalCapacity);
  }

  private void PopulateFanbase(int totalCapacity, int additionalCapacity)
  {
    int fanbaseSize = Game.CurrentUserClubData.FanbaseSize;
    int num1 = this.GetMaxFanbase();
    if (fanbaseSize > num1)
      num1 = fanbaseSize;
    this.fanbaseCurrent.text = string.Format("{0:#,###0} ({1:#,###0} {2})", (object) fanbaseSize, (object) num1, (object) Translation.GetText("max"));
    int num2 = StadiumScreen.GetNewFanbase(Game.GetCurrentUserClubID(), totalCapacity + additionalCapacity) - fanbaseSize;
    this.fanbaseExtra.gameObject.SetActive(num2 > 0);
    if (num2 <= 0)
      return;
    this.fanbaseExtra.text = "+" + string.Format("{0:#,###0}", (object) num2);
  }

  private void PopulateSeasonIncome(int currentStandCapacity, int nextStandCapacity)
  {
    int num1 = Economy.CalcClubTicketPrice(Game.CurrentUserClubData);
    float num2 = (float) (num1 * currentStandCapacity * this.numHomeGames);
    double num3 = (double) (num1 * nextStandCapacity * this.numHomeGames);
    this.seasonIncomeCurrent.text = MonetaryHelpers.GetValueTextPrecise((double) num2);
    double num4 = (double) num2;
    float num5 = (float) (num3 - num4);
    if ((double) num5 > 0.0)
      this.seasonIncomeExtra.text = "+" + MonetaryHelpers.GetValueTextPrecise((double) num5);
    this.seasonIncomeExtra.gameObject.SetActive((double) num5 > 0.0);
  }

  private void PopulateStadiumCapacity(int totalCapacity, int additionalCapacity)
  {
    this.capacityCurrent.text = string.Format("{0:#,###0}", (object) totalCapacity);
    this.capacityExtra.gameObject.SetActive(additionalCapacity > 0);
    if (additionalCapacity <= 0)
      return;
    this.capacityExtra.text = "+" + string.Format("{0:#,###0}", (object) additionalCapacity);
  }

  private void PopulateAverageAttendance()
  {
    List<int[]> numArrayList = new List<int[]>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (fixture.IsPlayed && fixture.competitiontype == eCompetitionType.League)
          numArrayList.Add(new int[2]
          {
            fixture.attendance,
            (int) fixture.HomeTeamID
          });
      }
    }
    double num1 = 0.0;
    double num2 = 0.0;
    for (int index = 0; index < numArrayList.Count; ++index)
    {
      if ((int) Game.GetCurrentUserClubID() == numArrayList[index][1])
      {
        num1 += (double) numArrayList[index][0];
        ++num2;
      }
    }
    double num3 = 0.0;
    if (num2 > 0.0)
      num3 = Math.Floor(num1 / num2);
    if (num3 == 0.0)
      this.averageAttendanceCurrent.text = "-";
    else
      this.averageAttendanceCurrent.SetText("{0:#,###0}", (float) num3);
  }

  private int GetStadiumPieceFinishNowCost()
  {
    TimeSpan timeSpan = Game.instance.g_StadiumPieceConstructionFinish - Game.instance.CurrentDate;
    return timeSpan.Days / 7 > 0 ? 25 * (timeSpan.Days / 7) : 13;
  }

  private void ToggleSliderInteractable(bool interactable)
  {
    this.standSlider.interactable = interactable;
    this.decreaseLevelButton.interactable = interactable && (double) this.standSlider.value > (double) this.standSlider.minValue;
    this.increaseLevelButton.interactable = interactable && (double) this.standSlider.value < (double) this.standSlider.maxValue;
  }

  public void ToggleButtonsInteractable(bool interactable)
  {
    this.watchAdButton.ToggleInteractable(interactable);
    this.finishNowButton.interactable = interactable;
  }

  private bool PieceIsUpgradable(StadiumPiece piece, int levelToDraw)
  {
    if (!piece.isCorner)
      return levelToDraw > piece.pieceLevel;
    return levelToDraw > piece.pieceLevel && levelToDraw != 1;
  }

  public static int GetNewFanbase(short clubid, int newStadiumSize)
  {
    Club club;
    return Game.instance.g_ClubData.TryGetValue((int) clubid, out club) ? club.CalculateNewFanBase(newStadiumSize) : 0;
  }

  public int GetMaxFanbase()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    int num1 = 0;
    for (int index = 0; index < this.stadiumPieces.Length; ++index)
      num1 += StadiumStaticData.GetStadiumPieceCapacity(8, this.stadiumPieces[index].pieceLocation);
    eLeagueDataId id = eLeagueDataId.NoLeague;
    List<ChosenLeague> allLeagues = Game.instance.g_association[currentUserClubData.AssociationId].GetAllLeagues();
    for (int index = 0; index < allLeagues.Count; ++index)
    {
      if (allLeagues[index].Division == (byte) 1)
        id = allLeagues[index].LeagueDataID;
    }
    if (id == ~eLeagueDataId.NoLeague)
      id = currentUserClubData.LeagueID;
    int stadiumDataId = (int) currentUserClubData.StadiumDataId;
    byte averageRatingOrig = currentUserClubData.AverageRatingOrig;
    int ratingQuick = LeagueData.GetRatingQuick(id);
    int num2 = num1;
    int sizeOrig = StadiumData.GetSizeOrig(stadiumDataId);
    return (int) (Math.Pow(95.0 / (double) averageRatingOrig, 4.0) * Math.Pow((double) ratingQuick / (double) currentUserClubData.AverageRatingOrig, 4.0) * (double) currentUserClubData.OrigFanbase * Math.Pow((double) num2 / (double) sizeOrig, 0.75));
  }

  private void UpgradePiece(double standCost)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if (currentManagedClub.Balance >= standCost)
    {
      StadiumPiece stadiumPiece = this.stadiumPieces[this.currentStand];
      currentManagedClub.Balance -= standCost;
      currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].OtherOutgoings += standCost;
      Game.instance.g_BuildingSeats = StadiumStaticData.GetStadiumPieceCapacity(stadiumPiece.pieceLevel, stadiumPiece.pieceLocation);
      Stadium.UpgradePiece(stadiumPiece, this.standLevelImprovement);
      Game.instance.g_StadiumPieceConstructionFinish = Game.instance.CurrentDate.AddDays((double) StadiumStaticData.GetStadiumPieceBuildDays(this.standLevelImprovement, stadiumPiece.pieceLocation));
      Game.instance.g_StadiumUpgradeInProgress = true;
      this.ShowPrefabForStand();
      this.SetCurrentStandLevel();
      AnalyticsController.LogCashOutEvent(standCost, "stadiumUpgrade");
      Save.SaveData();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Cash, (int) standCost);
    this.CloseConfirmPanel();
  }

  public void CheckStandsForUpdate()
  {
    for (int overrideCurrent = 0; overrideCurrent < this.stadiumPieces.Length; ++overrideCurrent)
    {
      string parentPathForStand = this.GetParentPathForStand(this.stadiumPieces[overrideCurrent]);
      int pieceLevel = this.stadiumPieces[overrideCurrent].pieceLevel;
      int levelOverride = this.stadiumPieces[overrideCurrent].underConstruction ? pieceLevel + 1 : pieceLevel;
      string str;
      if (this.stadiumPieces[overrideCurrent].isCorner)
      {
        str = "/CornerLevel";
        if (levelOverride == 1)
          levelOverride = 0;
      }
      else
        str = "/StandLevel";
      if ((UnityEngine.Object) global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{levelOverride.ToString()}(Clone)") == (UnityEngine.Object) null || !global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{levelOverride.ToString()}(Clone)").gameObject.activeInHierarchy)
        this.ShowPrefabForStand(overrideCurrent, levelOverride);
    }
  }

  public void ShowPrefabForStand(int overrideCurrent = -1, int levelOverride = -1)
  {
    if ((UnityEngine.Object) StadiumGenerator.Instance == (UnityEngine.Object) null)
      CrashReportLogging.Log("StadiumGenerator.Instance is null");
    else if (!StadiumGenerator.Instance.IsStadiumGenerated())
    {
      CrashReportLogging.Log("StadiumGenerator - IsStadiumGenerated returned FALSE");
    }
    else
    {
      int index1 = this.currentStand;
      if (overrideCurrent > 0)
        index1 = overrideCurrent;
      CrashReportLogging.Log("2113 - ShowPrefabForStand currentStand = " + index1.ToString());
      StadiumPiece stadiumPiece = this.stadiumPieces[index1];
      CrashReportLogging.NullCheck((object) stadiumPiece, "stadiumPiece", "2113");
      string parentPathForStand = this.GetParentPathForStand(stadiumPiece);
      int level = stadiumPiece.underConstruction ? Game.instance.g_PrevStandLevel : this.standLevelImprovement;
      if (levelOverride > -1)
        level = levelOverride;
      string str1;
      if (stadiumPiece.isCorner)
      {
        str1 = "/CornerLevel";
        if (level == 1)
          level = 0;
      }
      else
        str1 = "/StandLevel";
      string str2 = str1;
      string str3 = level.ToString();
      string str4 = $"{parentPathForStand}{str2}{str3}(Clone)";
      GameObject objectToCheck1;
      int overrideValue;
      if ((UnityEngine.Object) global::UI.GetInstance().facilities3DPrefab.transform.Find(str4) != (UnityEngine.Object) null)
      {
        objectToCheck1 = global::UI.GetInstance().facilities3DPrefab.transform.Find(str4).gameObject;
        CrashReportLogging.NullCheck((object) objectToCheck1, "prefabObject (1)", "2113");
        overrideValue = level;
      }
      else
      {
        objectToCheck1 = global::UI.GetInstance().facilities3DPrefab.GetComponentInChildren<StadiumGenerator>().GeneratePiece(stadiumPiece, false, level);
        CrashReportLogging.NullCheck((object) objectToCheck1, "prefabObject (2)", "2113");
        overrideValue = level - 1;
      }
      Transform parent = objectToCheck1.transform.parent;
      CrashReportLogging.NullCheck((object) parent, "parent", "2113");
      for (int index2 = 0; index2 < parent.childCount; ++index2)
      {
        GameObject gameObject = parent.GetChild(index2).gameObject;
        if ((UnityEngine.Object) gameObject != (UnityEngine.Object) objectToCheck1)
          gameObject.SetActive(false);
      }
      objectToCheck1.SetActive(true);
      Transform objectToCheck2 = global::UI.GetInstance().facilities3DPrefab.transform.Find(str4);
      CrashReportLogging.NullCheck((object) objectToCheck2, "pieceModelTransform", "2113");
      StadiumPieceModel component = objectToCheck2.GetComponent<StadiumPieceModel>();
      CrashReportLogging.NullCheck((object) component, "pieceModel", "2113");
      stadiumPiece.ShouldDisableSupports(component, true, overrideValue);
      if (stadiumPiece.underConstruction)
        this.SetStandUnderConstruction(str4, stadiumPiece);
      else if ((UnityEngine.Object) component.construction != (UnityEngine.Object) null)
        component.construction.SetActive(false);
      StadiumGenerator.Instance.SetSubBenchAppearance(Game.instance.CurrentManagedClubId, level, false);
    }
  }

  private void SetStandUnderConstruction(string path, StadiumPiece myPiece)
  {
    if (!global::UI.GetInstance().facilities3DPrefab.activeInHierarchy)
      global::UI.GetInstance().facilities3DPrefab.SetActive(true);
    StadiumPieceModel component = global::UI.GetInstance().facilities3DPrefab.transform.Find(path).GetComponent<StadiumPieceModel>();
    if (!component.isEmpty)
    {
      if (component.seats != null)
      {
        for (int index = 0; index < component.seats.Length; ++index)
          component.seats[index].gameObject.SetActive(false);
      }
      if ((UnityEngine.Object) component.roof != (UnityEngine.Object) null)
        component.SetRoofState(false);
    }
    if ((UnityEngine.Object) component.construction != (UnityEngine.Object) null)
      component.construction.SetActive(true);
    StadiumGenerator.Instance.stadiumDict[myPiece.pieceLocation] = component.gameObject;
  }

  private void DisableAllStandsExceptLevel(string parentPath, int level)
  {
    Transform transform1 = global::UI.GetInstance().facilities3DPrefab.transform.Find(parentPath);
    string str = this.stadiumPieces[this.currentStand].isCorner ? "CornerLevel" : "StandLevel";
    foreach (Transform transform2 in transform1)
    {
      if (transform2.name != $"{str}{level.ToString()}(Clone)")
        transform2.gameObject.SetActive(false);
    }
  }

  private string GetParentPathForStand(StadiumPiece stadiumPiece)
  {
    string parentPathForStand;
    switch (stadiumPiece.pieceLocation)
    {
      case StadiumGenerator.StadiumPos.NORTH:
        parentPathForStand = "PitchExtras/StadiumContainer/StandN";
        break;
      case StadiumGenerator.StadiumPos.NORTH_EAST:
        parentPathForStand = "PitchExtras/StadiumContainer/CornerNE";
        break;
      case StadiumGenerator.StadiumPos.EAST:
        parentPathForStand = "PitchExtras/StadiumContainer/StandE";
        break;
      case StadiumGenerator.StadiumPos.SOUTH_EAST:
        parentPathForStand = "PitchExtras/StadiumContainer/CornerSE";
        break;
      case StadiumGenerator.StadiumPos.SOUTH:
        parentPathForStand = "PitchExtras/StadiumContainer/StandS";
        break;
      case StadiumGenerator.StadiumPos.SOUTH_WEST:
        parentPathForStand = "PitchExtras/StadiumContainer/CornerSW";
        break;
      case StadiumGenerator.StadiumPos.WEST:
        parentPathForStand = "PitchExtras/StadiumContainer/StandW";
        break;
      case StadiumGenerator.StadiumPos.NORTH_WEST:
        parentPathForStand = "PitchExtras/StadiumContainer/CornerNW";
        break;
      default:
        parentPathForStand = "UNKNOWN";
        break;
    }
    return parentPathForStand;
  }

  public void ResetGivenStand(int stand)
  {
    StadiumPiece stadiumPiece = this.stadiumPieces[stand];
    int overrideValue = stadiumPiece.underConstruction ? Game.instance.g_PrevStandLevel : stadiumPiece.pieceLevel;
    string parentPathForStand = this.GetParentPathForStand(stadiumPiece);
    Transform transform1 = global::UI.GetInstance().facilities3DPrefab.transform.Find(parentPathForStand);
    string str = $"{(stadiumPiece.isCorner ? "CornerLevel" : "StandLevel")}{overrideValue.ToString()}(Clone)";
    foreach (Transform transform2 in transform1)
      transform2.gameObject.SetActive(transform2.name == str);
    string n = $"{parentPathForStand}/{str}";
    StadiumPieceModel component = global::UI.GetInstance().facilities3DPrefab.transform.Find(n).GetComponent<StadiumPieceModel>();
    stadiumPiece.ShouldDisableSupports(component, true, overrideValue);
  }

  public void ResetPreviousStandPrefab()
  {
    int overrideValue = this.stadiumPieces[this.currentStand].underConstruction ? Game.instance.g_PrevStandLevel : this.stadiumPieces[this.currentStand].pieceLevel;
    string parentPathForStand = this.GetParentPathForStand(this.stadiumPieces[this.currentStand]);
    Transform transform1 = global::UI.GetInstance().facilities3DPrefab.transform.Find(parentPathForStand);
    string str = this.stadiumPieces[this.currentStand].isCorner ? "CornerLevel" : "StandLevel";
    foreach (Transform transform2 in transform1)
      transform2.gameObject.SetActive(transform2.name == $"{str}{overrideValue.ToString()}(Clone)");
    this.stadiumPieces[this.currentStand].ShouldDisableSupports(global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}/{str}{overrideValue.ToString()}(Clone)").gameObject.GetComponent<StadiumPieceModel>(), overrideValue: overrideValue);
  }

  public void FinishNowStadiumUpgrade(int cost)
  {
    if (CustomerDataController.Instance.HasEnoughCredits(cost))
    {
      global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
      CustomerDataController.Instance.ConsumeItem(0, cost, new AjaxRequestUnityWebRequestCallback(this.FinishNowStadiumUpgradeCallback));
      MessageManager.StadiumExpansionCompletion();
      AnalyticsController.LogEvent("stadiumBuildingRushedCredits", "goldSpent", cost.ToString());
    }
    else
    {
      this.ToggleButtonsInteractable(true);
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, cost);
    }
  }

  public void FinishNowStadiumUpgradeCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    this.ToggleButtonsInteractable(true);
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
    AnalyticsController.LogInGamePurchaseEvent("stadiumupgrade", CustomerDataController.Instance.GoldBalance - creditAmount);
    CustomerDataController.Instance.SetCreditAmount(creditAmount, "finishNowStadium");
    Game.instance.CurrentManagedClub.SetUpgradedStadiumValues();
    this.finishNowButton.gameObject.SetActive(false);
    this.watchAdButton.gameObject.SetActive(false);
    this.UpdateFinishedStand();
    Save.SaveData();
    ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumCapacity);
    ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumLong);
  }

  public void UpdateFinishedStand(int currentOverride = -1)
  {
    int stand = this.currentStand;
    if (currentOverride > 0)
      stand = currentOverride;
    StadiumPiece stadiumPiece = this.stadiumPieces[stand];
    string parentPathForStand = this.GetParentPathForStand(stadiumPiece);
    int level = stadiumPiece.pieceLevel;
    string str;
    if (stadiumPiece.isCorner)
    {
      str = "/CornerLevel";
      if (level == 1)
        level = 0;
    }
    else
      str = "/StandLevel";
    GameObject gameObject;
    if ((UnityEngine.Object) global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{level.ToString()}(Clone)") != (UnityEngine.Object) null)
    {
      gameObject = global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{level.ToString()}(Clone)").gameObject;
      global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{level.ToString()}(Clone)").gameObject.SetActive(true);
    }
    else
      gameObject = global::UI.GetInstance().facilities3DPrefab.GetComponentInChildren<StadiumGenerator>().GeneratePiece(stadiumPiece, false, level, true);
    this.DisableAllStandsExceptLevel(parentPathForStand, level);
    StadiumPieceModel component = global::UI.GetInstance().facilities3DPrefab.transform.Find($"{parentPathForStand}{str}{level.ToString()}(Clone)").GetComponent<StadiumPieceModel>();
    if (!component.isEmpty)
    {
      if (component.seats != null)
      {
        for (int index = 0; index < component.seats.Length; ++index)
          component.seats[index].gameObject.SetActive(false);
      }
      if ((UnityEngine.Object) component.roof != (UnityEngine.Object) null)
        component.SetRoofState(true);
    }
    if ((UnityEngine.Object) component.construction != (UnityEngine.Object) null)
      component.construction.SetActive(false);
    this.DrawStadiumScreen(true);
    this.UpdateStandPanel(stand);
    StadiumGenerator objectOfType = UnityEngine.Object.FindObjectOfType<StadiumGenerator>();
    objectOfType.stadiumPieceDict[stadiumPiece.pieceLocation] = stadiumPiece;
    objectOfType.stadiumDict[stadiumPiece.pieceLocation] = gameObject;
  }

  private void ShowConfirmPanel(double standCost)
  {
    this.confirmPanel.SetActive(true);
    this.confirmPanel.transform.Find("Image/ContentTextBlue").gameObject.SetActive(true);
    this.confirmPanel.transform.Find("Image/ContentTextBlue").GetComponent<TextMeshProUGUI>().text = Translation.TemplateReplace(Translation.GetText("confirm-upgrade-level"), new Dictionary<string, string>()
    {
      {
        "level",
        this.standLevelImprovement.ToString()
      }
    });
    Button component1 = this.confirmPanel.transform.Find("Image/ButtonContainer/ButtonPrimary").GetComponent<Button>();
    component1.onClick.RemoveAllListeners();
    component1.onClick.AddListener((UnityAction) (() => this.UpgradePiece(standCost)));
    Button component2 = this.confirmPanel.transform.Find("Image/ButtonContainer/ButtonRed").GetComponent<Button>();
    component2.onClick.RemoveAllListeners();
    component2.onClick.AddListener(new UnityAction(this.CloseConfirmPanel));
  }

  private void CloseConfirmPanel() => this.confirmPanel.SetActive(false);
}
