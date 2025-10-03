// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.UpgradePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class UpgradePanel : MonoBehaviour
{
  private const int AdWeekReduction = 1;
  [SerializeField]
  private Animation upgradePanelAnim;
  [Header("Upgrade Duration")]
  [SerializeField]
  private TMP_Text timeRemaining;
  [SerializeField]
  private ProgressionBar upgradeProgression;
  [Header("Watch Ad")]
  [SerializeField]
  private Button watchAdButton;
  [SerializeField]
  private TMP_Text watchAdText;
  [Header("Finish Now")]
  [SerializeField]
  private PurchaseButton finishNowButton;
  private Facility FacilityID;
  private FacilityLevel nextLevel;
  private FacilityUnlock facilityUnlock;

  private void Awake()
  {
    this.watchAdText.SetText($"{Translation.GetText("get-free")}\n{{0}} {Translation.GetText("gn-Week")}", 1f);
    this.finishNowButton.onClick.AddListener(new UnityAction(this.OnClickFinishNow));
    this.watchAdButton.onClick.AddListener(new UnityAction(this.OnClickWatchAd));
  }

  public void Populate(Facility FacilityID, FacilityLevel nextLevel)
  {
    this.gameObject.SetActive(true);
    this.FacilityID = FacilityID;
    this.nextLevel = nextLevel;
    this.facilityUnlock = Game.instance.FacilityManager.GetUnlock(this.FacilityID);
    this.PopulateDuration();
    this.finishNowButton.Populate(this.facilityUnlock.GetUnlockCost());
  }

  private void PopulateDuration()
  {
    int daysToComplete = this.nextLevel.GetDaysToComplete();
    this.timeRemaining.text = Translation.TemplateReplace(Translation.GetText("facility-completion-date"), new Dictionary<string, string>()
    {
      {
        "Date",
        TimeDateHelpers.FormatShortDateForVersion(this.facilityUnlock.UnlockDate)
      }
    });
    int days = (this.facilityUnlock.UnlockDate - Game.instance.CurrentDate).Days;
    this.upgradeProgression.Populate(this.upgradeProgression.CurrentValue, (float) (daysToComplete - days), (float) daysToComplete);
  }

  public void OnClickWatchAd()
  {
    this.WatchRewardVideo(Game.instance.FacilityManager.GetUnlock(this.FacilityID));
  }

  private void WatchRewardVideo(FacilityUnlock item)
  {
    if (item == null)
      return;
    Game.instance.FacilityManager.RewardAdUnlock = item;
    AdMobController.Instance.ShowAd(RewardVideoType.FacilityUpgradeReduce);
  }

  public void OnClickFinishNow()
  {
    int unlockCost = Game.instance.FacilityManager.GetUnlock(this.FacilityID).GetUnlockCost();
    if (CustomerDataController.Instance.HasEnoughCredits(unlockCost))
      ModalController.Instance().ShowConfirmModal(Translation.GetText("confirm"), $"{Facilities.GetFacilityName(this.FacilityID)} {Translation.GetText("facilities-level")} {this.nextLevel.Level.ToString()}\n\n{Translation.GetText("finish-now")}", new System.Action(this.OnConfirmFinishNow));
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  private void OnConfirmFinishNow()
  {
    this.UnlockForGold();
    ModalController.Instance().CloseAllModals();
  }

  public void UnlockForGold()
  {
    int unlockCost = Game.instance.FacilityManager.GetUnlock(this.FacilityID).GetUnlockCost();
    if (CustomerDataController.Instance.HasEnoughCredits(unlockCost))
    {
      global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          "clubid",
          (object) Club.GetClubWikiID(Game.instance.CurrentManagedClubId).ToString()
        }
      };
      CustomerDataController.Instance.ConsumeItem(0, unlockCost, new AjaxRequestUnityWebRequestCallback(this.FinishNowFacilityUpgradeCallback), callBackedVars);
    }
    else
      this.NotEnoughGold();
  }

  private void NotEnoughGold()
  {
    ModalController.Instance().CloseModal();
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  private void FinishNowFacilityUpgradeCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    int num = CustomerDataController.JsonDataGetSuccess(data) ? 1 : 0;
    global::UI.GetInstance().HideGenericLoading();
    if (num == 0)
      return;
    int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
    CustomerDataController.Instance.SetCreditAmount(creditAmount, "finishNowFacility");
    this.upgradePanelAnim.Play("FacilitiesUpgraded");
    Facilities.UpgradeFacility(this.FacilityID);
    this.gameObject.SetActive(false);
  }
}
