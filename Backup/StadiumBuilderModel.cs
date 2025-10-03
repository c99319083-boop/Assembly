// Decompiled with JetBrains decompiler
// Type: StadiumBuilderModel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class StadiumBuilderModel : MonoBehaviour
{
  private bool inputDisabled;
  private Vector3 intermediateAngle;
  private float intermediateX;
  private float intermediateY;
  private float rotationSpeed = 50f;
  private float previewSpeed = 0.3f;
  public GameObject pitchModelPrefab;
  private GameObject currentStadiumModel;
  private Text levelText;
  private Transform stadiumScaler;
  private int seatColour;
  private int selectionLevel;
  private StadiumGenerator.StadiumPos selectedPieceLoc;
  private double standCost;
  private int capacityDifference;
  private StadiumPiece selectedPiece;
  private bool selectionIsCorner;
  private int MAX_UPGRADE_LEVEL = 8;
  private int MIN_UPGRADE_LEVEL = 8;
  private Light[] pitchLights;
  private float t;
  private bool rotateLeft;
  private float previewPosMax = 60f;
  private float previewRotMax = 20f;
  private bool redrawStadium;
  private bool pickerModalOpen;
  private GameObject pickerModal;
  public bool inEditMode;
  public bool onlyShowPitch;
  public Camera renderCamera;

  private void Awake()
  {
    if (!this.onlyShowPitch)
      return;
    this.DrawStadium(false);
  }

  private void Start()
  {
    if (!this.onlyShowPitch)
    {
      this.pickerModal = this.transform.parent.Find("UpgradeModal").gameObject;
      this.pickerModal.transform.Find("TopPanel/CloseBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.HideStadiumPartPickerModal()));
      Transform transform1 = this.pickerModal.transform.Find("BottomPanel");
      Transform transform2 = transform1.Find("ScrollView/Content");
      transform1.Find("BuildButton").GetComponent<Button>().onClick.RemoveAllListeners();
      transform1.Find("BuildButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ConfirmUpgrade()));
      this.levelText = transform2.Find("LevelText").GetComponent<Text>();
      this.stadiumScaler = transform2.Find("StandScaler");
    }
    this.currentStadiumModel = UnityEngine.Object.Instantiate<GameObject>(this.pitchModelPrefab, this.transform, false);
    this.pitchLights = this.currentStadiumModel.GetComponentsInChildren<Light>(true);
    for (int index = 0; index < this.pitchLights.Length; ++index)
      this.pitchLights[index].gameObject.SetActive(false);
    this.HideStadiumPartPickerModal();
    this.currentStadiumModel.transform.localPosition += new Vector3(0.0f, 0.0f, 0.0f);
  }

  public void RequestStadiumRedraw() => this.redrawStadium = true;

  public void GenerateOppStadium()
  {
    StadiumGenerator.Instance.GenerateStadium(StadiumScreen.UnmanagedClubID, (short) -1, forceRegenerate: true);
    StadiumGenerator.Instance.SetSubBenchAppearance(StadiumScreen.UnmanagedClubID, false);
  }

  private void Update()
  {
    if (!this.redrawStadium)
      return;
    this.DrawStadium(true);
  }

  private void DrawStadium(bool allowOpposition)
  {
    if (allowOpposition)
    {
      if (StadiumScreen.UnmanagedClubID != (short) -1)
        this.GenerateOppStadium();
      this.redrawStadium = false;
      if (!((UnityEngine.Object) this.renderCamera != (UnityEngine.Object) null))
        return;
      this.renderCamera.Render();
    }
    else
    {
      if (StadiumScreen.UnmanagedClubID != (short) -1)
        return;
      this.redrawStadium = false;
      if (!((UnityEngine.Object) this.renderCamera != (UnityEngine.Object) null))
        return;
      this.renderCamera.Render();
    }
  }

  private int GetPieceIDFromName(string name)
  {
    switch (name)
    {
      case "CornerNE":
        return 1;
      case "CornerNW":
        return 7;
      case "CornerSE":
        return 3;
      case "CornerSW":
        return 5;
      case "StandE":
        return 2;
      case "StandN":
        return 0;
      case "StandS":
        return 4;
      case "StandW":
        return 6;
      default:
        return 0;
    }
  }

  private string GetPieceIDFromName(int ID)
  {
    switch (ID)
    {
      case 0:
        return "StandN";
      case 1:
        return "CornerNE";
      case 2:
        return "StandE";
      case 3:
        return "CornerSE";
      case 4:
        return "StandS";
      case 5:
        return "CornerSW";
      case 6:
        return "StandW";
      case 7:
        return "CornerNW";
      default:
        return "StandN";
    }
  }

  public void ShowStadiumPartPickerModal(StadiumPiece piece)
  {
    this.selectionIsCorner = (uint) piece.pieceLocation % 2U > 0U;
    if (this.selectionIsCorner && piece.pieceLevel == 0)
      piece.pieceLevel = StadiumBuilderModel.GetLowestAdjacentStandLevel((int) piece.pieceLocation);
    this.selectionLevel = piece.pieceLevel;
    this.selectedPieceLoc = piece.pieceLocation;
    this.selectedPiece = piece;
    this.MIN_UPGRADE_LEVEL = piece.pieceLevel;
    this.MAX_UPGRADE_LEVEL = !this.selectionIsCorner ? 8 : StadiumBuilderModel.GetLowestAdjacentStandLevel((int) piece.pieceLocation);
    if (this.MAX_UPGRADE_LEVEL > this.MIN_UPGRADE_LEVEL + 1)
      this.MAX_UPGRADE_LEVEL = this.MIN_UPGRADE_LEVEL + 1;
    this.ViewUpgradeLevel(this.selectionLevel);
    this.pickerModalOpen = true;
    this.pickerModal.SetActive(true);
  }

  public void HideStadiumPartPickerModal()
  {
    if ((UnityEngine.Object) this.pickerModal != (UnityEngine.Object) null)
      this.pickerModal.SetActive(false);
    this.pickerModalOpen = false;
  }

  public void ViewUpgradeLevel(int newLevel)
  {
    newLevel = this.MAX_UPGRADE_LEVEL;
    if (newLevel <= this.MAX_UPGRADE_LEVEL)
    {
      if ((UnityEngine.Object) this.stadiumScaler == (UnityEngine.Object) null)
      {
        this.stadiumScaler = this.transform.parent.Find("UpgradeModal/BottomPanel/ScrollView/Content/StandScaler");
        this.levelText = this.transform.parent.Find("UpgradeModal/BottomPanel/ScrollView/Content/LevelText").GetComponent<Text>();
        this.pickerModal = this.transform.parent.Find("UpgradeModal").gameObject;
        this.pickerModal.transform.Find("TopPanel/CloseBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.HideStadiumPartPickerModal()));
      }
      Transform stadiumPieceTransform = this.stadiumScaler.transform.Find("StandHolder");
      for (int index = 0; index < stadiumPieceTransform.childCount; ++index)
        UnityEngine.Object.Destroy((UnityEngine.Object) stadiumPieceTransform.GetChild(index).gameObject);
      this.levelText.text = $"{Translation.GetText("facilities-level")} {newLevel.ToString()}";
      this.selectionLevel = newLevel;
      if (newLevel > 0)
      {
        string resourceName;
        if (this.selectionIsCorner)
        {
          resourceName = "CornerLevel";
          if (newLevel == 1)
            newLevel = 0;
        }
        else
          resourceName = "StandLevel";
        if (newLevel > 0)
        {
          GameObject gameObject = this.LoadFromResources(resourceName, newLevel, stadiumPieceTransform);
          if (this.selectionIsCorner)
            stadiumPieceTransform.transform.localEulerAngles = new Vector3(0.0f, -45f, 0.0f);
          else
            stadiumPieceTransform.transform.localEulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
          StadiumPieceModel component = gameObject.GetComponent<StadiumPieceModel>();
          if (StadiumGenerator.ShouldLoadCrowd())
          {
            for (int index = 0; index < component.crowd.Length; ++index)
              component.crowd[index].sharedMaterial = StadiumGenerator.crowdMaterial;
          }
          for (int index = 0; index < component.seats.Length; ++index)
            component.seats[index].sharedMaterial = StadiumGenerator.seatsMaterial;
          if (this.selectedPiece.roofType == 0)
            component.SetRoofState(Stadium.ShouldPieceHaveRoof(Stadium.yourStadium));
        }
      }
    }
    this.pickerModal.transform.Find("TopPanel/Text").GetComponent<Text>().text = Translation.GetText("choose-upgrade");
    Transform transform1 = this.pickerModal.transform.Find("BottomPanel");
    Transform transform2 = transform1.Find("ScrollView/Content");
    if (newLevel + 1 > this.MAX_UPGRADE_LEVEL)
      transform2.Find("ArrowRight").GetComponent<Button>().interactable = false;
    else
      transform2.Find("ArrowRight").GetComponent<Button>().interactable = true;
    if (newLevel - 1 < this.MIN_UPGRADE_LEVEL)
      transform2.Find("ArrowLeft").GetComponent<Button>().interactable = false;
    else
      transform2.Find("ArrowLeft").GetComponent<Button>().interactable = true;
    if (newLevel == Stadium.yourStadium[(int) this.selectedPieceLoc].pieceLevel)
    {
      if (transform1.Find("BuildButton").gameObject.activeSelf)
        transform1.Find("BuildButton").gameObject.SetActive(false);
    }
    else if (!transform1.Find("BuildButton").gameObject.activeSelf)
      transform1.Find("BuildButton").gameObject.SetActive(true);
    Transform transform3 = transform1.Find("InfoPanel/LeftPanel");
    int pieceLevel = Stadium.yourStadium[(int) this.selectedPieceLoc].pieceLevel;
    double groundMaintenance = Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].GroundMaintenance;
    Club.GetStadiumDataID(Game.instance.CurrentManagedClubId);
    int stadiumSize = Club.GetStadiumSize(Game.instance.CurrentManagedClubId);
    this.capacityDifference = StadiumStaticData.GetStadiumPieceCapacity(newLevel, this.selectedPieceLoc) - StadiumStaticData.GetStadiumPieceCapacity(pieceLevel, this.selectedPieceLoc);
    int num1 = Mathf.RoundToInt((float) (StadiumStaticData.GetStadiumPieceBuildDays(this.selectionLevel, this.selectedPieceLoc) / 7));
    DateTime dateTime = Game.instance.CurrentDate.AddDays((double) StadiumStaticData.GetStadiumPieceBuildDays(this.selectionLevel, this.selectedPieceLoc));
    this.standCost = (double) (StadiumStaticData.GetStadiumPieceCapacity(newLevel, this.selectedPieceLoc) * 150 + this.capacityDifference * 2500) * Math.Pow((double) Game.CurrentUserClubData.AverageRatingPrecise / 99.0, 8.0);
    float num2 = (float) (Game.instance.CurrentManagedClub.TicketPrice * 20 * this.capacityDifference);
    transform3.Find("UpkeepCost/Title").GetComponent<Text>().text = Translation.GetText("season-income");
    if (pieceLevel == newLevel)
    {
      transform3.Find("UpkeepCost/UpkeepTotal").GetComponent<Text>().color = Helpers.HexToColour("FFFFFFFF");
      transform3.Find("UpkeepCost/UpkeepTotal").GetComponent<Text>().text = "-";
      transform3.Find("UpkeepCost/UpkeepNew").GetComponent<CanvasGroup>().alpha = 0.0f;
    }
    else
    {
      transform3.Find("UpkeepCost/UpkeepTotal").GetComponent<Text>().color = Helpers.HexToColour("4EFF40FF");
      transform3.Find("UpkeepCost/UpkeepTotal").GetComponent<Text>().text = MonetaryHelpers.GetValueText((double) num2);
      transform3.Find("UpkeepCost/UpkeepNew").GetComponent<CanvasGroup>().alpha = 1f;
    }
    transform3.Find("UpkeepCost/UpkeepNew").GetComponent<Text>().text = "-";
    transform3.Find("TotalCapacity/Title").GetComponent<Text>().text = Translation.GetText("facilities-name-stadium-capacity");
    transform3.Find("TotalCapacity/CapacityCurrent").GetComponent<Text>().text = string.Format("{0:#,###0}", (object) (stadiumSize + this.capacityDifference));
    if (pieceLevel == newLevel)
    {
      transform3.Find("TotalCapacity/CapacityCurrent").GetComponent<Text>().color = Helpers.HexToColour("FFFFFFFF");
      transform3.Find("TotalCapacity/CapacityDifference").GetComponent<CanvasGroup>().alpha = 0.0f;
      transform3.Find("TotalCapacity/Arrow").GetComponent<CanvasGroup>().alpha = 0.0f;
    }
    else
    {
      transform3.Find("TotalCapacity/CapacityCurrent").GetComponent<Text>().color = Helpers.HexToColour("4EFF40FF");
      transform3.Find("TotalCapacity/CapacityDifference").GetComponent<CanvasGroup>().alpha = 1f;
      transform3.Find("TotalCapacity/CapacityDifference").GetComponent<Text>().text = string.Format("{0:#,###0}", (object) stadiumSize);
      transform3.Find("TotalCapacity/Arrow").GetComponent<CanvasGroup>().alpha = 1f;
    }
    transform3.Find("PieceCapacity/Title").GetComponent<Text>().text = Translation.GetText("facilities-capacity");
    transform3.Find("PieceCapacity/CapacityCurrent").GetComponent<Text>().text = string.Format("{0:#,###0}", (object) StadiumStaticData.GetStadiumPieceCapacity(newLevel, this.selectedPieceLoc));
    if (pieceLevel == newLevel)
    {
      transform3.Find("PieceCapacity/CapacityCurrent").GetComponent<Text>().color = Helpers.HexToColour("FFFFFFFF");
      transform3.Find("PieceCapacity/CapacityDifference").GetComponent<CanvasGroup>().alpha = 0.0f;
      transform3.Find("PieceCapacity/Arrow").GetComponent<CanvasGroup>().alpha = 0.0f;
    }
    else
    {
      transform3.Find("PieceCapacity/CapacityCurrent").GetComponent<Text>().color = Helpers.HexToColour("4EFF40FF");
      transform3.Find("PieceCapacity/CapacityDifference").GetComponent<CanvasGroup>().alpha = 1f;
      transform3.Find("PieceCapacity/CapacityDifference").GetComponent<Text>().text = string.Format("{0:#,###0}", (object) StadiumStaticData.GetStadiumPieceCapacity(pieceLevel, this.selectedPieceLoc));
      transform3.Find("PieceCapacity/Arrow").GetComponent<CanvasGroup>().alpha = 1f;
    }
    transform3.Find("BuildTime/Title").GetComponent<Text>().text = Translation.GetText("build-time");
    if (pieceLevel == newLevel)
    {
      transform3.Find("BuildTime/BuildDuration").GetComponent<Text>().color = Helpers.HexToColour("FFFFFFFF");
      transform3.Find("BuildTime/BuildDuration").GetComponent<Text>().text = "-";
      transform3.Find("BuildTime/CompleteDate").GetComponent<CanvasGroup>().alpha = 0.0f;
    }
    else
    {
      transform3.Find("BuildTime/BuildDuration").GetComponent<Text>().color = Helpers.HexToColour("4EFF40FF");
      transform3.Find("BuildTime/BuildDuration").GetComponent<Text>().text = $"{num1.ToString()} {Translation.GetText("weeks")}";
      transform3.Find("BuildTime/CompleteDate").GetComponent<CanvasGroup>().alpha = 1f;
      transform3.Find("BuildTime/CompleteDate").GetComponent<Text>().text = dateTime.DateMonthAbbrvYear();
    }
    transform1.Find("BuildButton/BuildText").GetComponent<Text>().text = Translation.GetText("build");
    transform1.Find("BuildButton/BuildCost/CostText").GetComponent<Text>().text = MonetaryHelpers.GetValueText(this.standCost);
    transform1.Find("BuildButton").GetComponent<Button>().onClick.RemoveAllListeners();
    transform1.Find("BuildButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ConfirmUpgrade()));
  }

  private GameObject LoadFromResources(
    string resourceName,
    int newLevel,
    Transform stadiumPieceTransform)
  {
    return UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>(resourceName + newLevel.ToString()), stadiumPieceTransform, false);
  }

  public static int GetLowestAdjacentStandLevel(int cornerID)
  {
    if (cornerID <= 0)
      return -1;
    if (cornerID % 2 == 0)
      return -2;
    int pieceLevel = Stadium.yourStadium[cornerID - 1].pieceLevel;
    if (cornerID < Stadium.yourStadium.Length - 1)
    {
      if (Stadium.yourStadium[cornerID + 1].pieceLevel < pieceLevel)
        pieceLevel = Stadium.yourStadium[cornerID + 1].pieceLevel;
    }
    else if (Stadium.yourStadium[0].pieceLevel < pieceLevel)
      pieceLevel = Stadium.yourStadium[0].pieceLevel;
    return pieceLevel;
  }

  public void ConfirmUpgrade()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if (currentManagedClub.Balance >= this.standCost)
    {
      currentManagedClub.Balance -= this.standCost;
      currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].OtherOutgoings += this.standCost;
      StadiumGenerator.Instance.GenerateStadium(Game.instance.CurrentManagedClubId, (short) -1, forceRegenerate: true);
      StadiumGenerator.Instance.SetSubBenchAppearance(Game.instance.CurrentManagedClubId, false);
      this.HideStadiumPartPickerModal();
      Game.instance.g_StadiumPieceConstructionFinish = Game.instance.CurrentDate.AddDays((double) StadiumStaticData.GetStadiumPieceBuildDays(this.selectionLevel, this.selectedPieceLoc));
      Game.instance.g_StadiumUpgradeInProgress = true;
      this.transform.parent.GetComponent<StadiumBuilder>().ToggleConstructionPanel(true);
      AnalyticsController.LogCashOutEvent(this.standCost, "stadiumUpgrade");
      Game.instance.g_BuildingSeats = this.capacityDifference;
      App.SaveNextContinue = true;
    }
    else
    {
      this.HideStadiumPartPickerModal();
      ModalController.Instance().ShowConfirmModal(Translation.GetText("not-enough-cash"), Translation.GetText("youre-out-of-cash-message"), (System.Action) (() =>
      {
        ModalController.Instance().CloseAllModals();
        ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Cash);
      }), Translation.GetText("go-to-shop"));
    }
  }
}
