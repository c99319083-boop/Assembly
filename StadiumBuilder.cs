// Decompiled with JetBrains decompiler
// Type: StadiumBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
public class StadiumBuilder : MonoBehaviour
{
  private Vector3 position;

  public void SetupStadiumInfo()
  {
    this.transform.Find("StadiumPanel").Find("StadiumTitle/Text").GetComponent<TextMeshProUGUI>().text = StadiumData.GetName(Club.GetStadiumDataID(Game.instance.CurrentManagedClubId)).ToUpper();
  }

  public void ToggleConstructionPanel(bool show)
  {
    Transform transform = this.transform.Find("ConstructionPanel");
    transform.GetComponent<CanvasGroup>().alpha = show ? 1f : 0.0f;
    transform.GetComponent<CanvasGroup>().interactable = show;
    transform.GetComponent<CanvasGroup>().blocksRaycasts = show;
    transform.transform.Find("DatePanel/CompleteText").GetComponent<TextMeshProUGUI>().text = Translation.GetText("complete");
    transform.transform.Find("FinishNowButton/FinishText").GetComponent<TextMeshProUGUI>().text = Translation.GetText("finish-now");
    if (show)
    {
      transform.Find("DatePanel/FinishDateBox").GetComponent<TextMeshProUGUI>().text = Game.instance.g_StadiumPieceConstructionFinish.DateMonthAbbrvYear();
      int finishNowCost = this.CalculateFinishNowCost();
      transform.Find("FinishNowButton/FinishPrice/PriceText").GetComponent<TextMeshProUGUI>().text = finishNowCost.ToString();
      transform.Find("FinishNowButton").GetComponent<Button>().onClick.RemoveAllListeners();
      transform.Find("FinishNowButton").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.FinishNowStadiumUpgrade()));
    }
    if ((double) this.position.x != 0.0 || (double) this.position.y != 0.0 || (double) this.position.z != 0.0)
      return;
    StadiumPiece[] yourStadium = Stadium.yourStadium;
    for (int index1 = 0; index1 < yourStadium.Length; ++index1)
    {
      int index2;
      switch (index1)
      {
        case 6:
          index2 = 0;
          break;
        case 7:
          index2 = 1;
          break;
        default:
          index2 = index1 + 2;
          break;
      }
      if (Game.instance.g_StadiumUpgradeInProgress && yourStadium[index2].underConstruction)
      {
        this.position = this.transform.Find("EditModeScreen").GetChild(index1).Find("ConstructAnchor").position;
        transform.position = this.position;
      }
    }
  }

  public int CalculateFinishNowCost()
  {
    return 25 * ((Game.instance.g_StadiumPieceConstructionFinish - Game.instance.CurrentDate).Days / 7);
  }

  public void FinishNowStadiumUpgradeCallback(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      AnalyticsController.LogInGamePurchaseEvent("stadiumupgrade", CustomerDataController.Instance.GoldBalance - creditAmount);
      Game instance = Game.instance;
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "finishNowStadium");
      for (int index = 0; index < Stadium.yourStadium.Length; ++index)
        Stadium.yourStadium[index].underConstruction = false;
      instance.CurrentFacilities.AddedStadiumSeats += instance.g_BuildingSeats;
      instance.g_BuildingSeats = 0;
      instance.g_StadiumUpgradeInProgress = false;
      short currentManagedClubId = Game.instance.CurrentManagedClubId;
      Game.instance.CurrentManagedClub.Attendance = Economy.CalcClubAttendance(Game.clubData(currentManagedClubId));
      Save.SaveData();
      this.ToggleConstructionPanel(false);
      StadiumGenerator.Instance.GenerateStadium(Game.instance.CurrentManagedClubId, (short) -1, forceRegenerate: true);
      StadiumGenerator.Instance.SetSubBenchAppearance(Game.instance.CurrentManagedClubId, false);
      this.SetupStadiumInfo();
      ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumCapacity);
      ObjectivesController.Instance.UpdateClubObjective(ClubObjectiveSubType.UpgradeStadiumLong);
    }
    else
      this.ShowNotEnoughCredits();
  }

  public void FinishNowStadiumUpgrade()
  {
    int finishNowCost = this.CalculateFinishNowCost();
    if (CustomerDataController.Instance.HasEnoughCredits(finishNowCost))
    {
      global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
      MessageManager.StadiumExpansionCompletion();
      CustomerDataController.Instance.ConsumeItem(0, finishNowCost, new AjaxRequestUnityWebRequestCallback(this.FinishNowStadiumUpgradeCallback));
    }
    else
      this.ShowNotEnoughCredits();
  }

  private void ShowNotEnoughCredits()
  {
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  public void CloseOpenTraitBox(Animator traitAnim)
  {
    bool flag = traitAnim.GetBool("IsOpen");
    traitAnim.SetBool("IsOpen", !flag);
  }

  public void CloseTraitBox(Animator traitAnim)
  {
    if (!traitAnim.GetBool("IsOpen"))
      return;
    traitAnim.SetBool("IsOpen", false);
  }
}
