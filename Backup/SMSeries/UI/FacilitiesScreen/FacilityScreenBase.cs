// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.FacilityScreenBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public abstract class FacilityScreenBase : ScreenBase
{
  [SerializeField]
  protected Facility facilityID;
  [Header("Level Bars")]
  [SerializeField]
  protected ProgressionBar currentLevelBar;
  [SerializeField]
  protected ProgressionBar nextLevelBar;
  [SerializeField]
  protected ProgressionBar nextLevelIncreaseBar;
  [Header("Upgrade Panel")]
  [SerializeField]
  private TMP_Text upgradeTitle;
  [SerializeField]
  private UpgradePanel upgradePanel;
  [SerializeField]
  private GameObject maxLevelPanel;
  [SerializeField]
  private Button upgradeButton;
  [SerializeField]
  private Animation upgradePanelAnim;
  [Header("Confirm Panel")]
  [SerializeField]
  private GameObject confirmPanel;
  [SerializeField]
  private TMP_Text confirmText;
  protected int currentLevel = -1;
  protected FacilityLevel nextLevel;

  protected virtual void Awake()
  {
    this.upgradeButton.onClick.AddListener(new UnityAction(this.OnClickUpgrade));
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    EventManager.Instance.Subscribe<OnFacilityUpgradedEvent>(new Action<OnFacilityUpgradedEvent>(this.OnFacilityUpgraded));
    AdMobController.OnReduceFacilityUpgradeTime += new Action<Facility>(this.OnReduceFacilityUpgradeTime);
    int facilityLevel = Facilities.GetFacilityLevel(this.facilityID);
    this.nextLevel = Facilities.GetNextLevel(this.facilityID);
    if (this.currentLevel != facilityLevel)
    {
      this.currentLevel = facilityLevel;
      this.Populate();
    }
    if (this.currentLevel == 10)
      this.upgradePanelAnim.PlayQueued("FacilitiesLevelMax");
    this.PopulateUpgradeProgress();
    this.PopulateTraits();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    EventManager.Instance.Unsubscribe<OnFacilityUpgradedEvent>(new Action<OnFacilityUpgradedEvent>(this.OnFacilityUpgraded));
    AdMobController.OnReduceFacilityUpgradeTime -= new Action<Facility>(this.OnReduceFacilityUpgradeTime);
  }

  protected abstract override void OnScreenChange(int screenID, object optionalScreenData = null);

  private void OnFacilityUpgraded(OnFacilityUpgradedEvent eventArgs)
  {
    this.currentLevel = Facilities.GetFacilityLevel(this.facilityID);
    this.nextLevel = Facilities.GetNextLevel(this.facilityID);
    this.LogUpgradeCompleteEvent();
    this.Populate();
    this.PopulateTraits();
  }

  private void Populate()
  {
    this.currentLevelBar.Populate(0.0f, (float) this.currentLevel, 10f);
    this.nextLevelBar.Populate(0.0f, (float) this.currentLevel, 10f);
    this.nextLevelIncreaseBar.Populate(0.0f, (float) (this.currentLevel + 1), 10f);
    bool flag = this.currentLevel + 1 > 10;
    if (!flag)
    {
      this.PopulateUpgradeHeader(this.currentLevel + 1);
      this.PopulateUpgrade();
    }
    else
    {
      this.upgradeTitle.SetText(Translation.GetText("maximum-level"));
      this.upgradePanelAnim.Play("FacilitiesLevelMax");
    }
    this.maxLevelPanel.SetActive(flag);
    this.upgradeButton.interactable = !flag;
  }

  private void OnReduceFacilityUpgradeTime(Facility reducedFacilityID)
  {
    if (reducedFacilityID != this.facilityID)
      return;
    Game.instance.FacilityManager.UpdateUnlockTimeFromRewardAd();
    bool flag = Facilities.IsFacilityInProgress(this.facilityID);
    if (flag)
    {
      this.upgradePanel.Populate(this.facilityID, this.nextLevel);
    }
    else
    {
      this.currentLevel = Facilities.GetFacilityLevel(this.facilityID);
      this.nextLevel = Facilities.GetNextLevel(this.facilityID);
      this.Populate();
    }
    this.upgradePanel.gameObject.SetActive(flag);
  }

  protected abstract void PopulateUpgrade();

  private void PopulateUpgradeProgress()
  {
    bool flag = Facilities.IsFacilityInProgress(this.facilityID);
    if (flag)
      this.upgradePanel.Populate(this.facilityID, this.nextLevel);
    this.upgradePanel.gameObject.SetActive(flag);
  }

  protected abstract void PopulateTraits();

  protected void PopulateUpgradeHeader(int level)
  {
    this.upgradeTitle.text = Translation.TemplateReplace(Translation.GetText("confirm-upgrade-level"), new Dictionary<string, string>()
    {
      {
        nameof (level),
        level.ToString()
      }
    });
  }

  protected virtual void OnClickUpgrade()
  {
    int nextLevelCost = Facilities.GetNextLevelCost(this.facilityID, (int) this.nextLevel.Level);
    this.confirmText.SetText($"{Translation.GetText("confirm-upgrade")}\n{MonetaryHelpers.GetValueText((double) nextLevelCost)}");
    this.confirmPanel.SetActive(true);
  }

  public void SetUpgradeInProgress()
  {
    if (Facilities.IsFacilityInProgress(this.facilityID))
      return;
    int nextLevelCost = Facilities.GetNextLevelCost(this.facilityID, (int) this.nextLevel.Level);
    if (Game.instance.CurrentManagedClub.Balance >= (double) nextLevelCost)
    {
      this.confirmPanel.SetActive(false);
      EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.FacilityUpgrade);
      this.UpdateFacilityManager();
      this.SubtractFromClubBalance(nextLevelCost);
      global::UI.GetInstance().Facilities3D.CheckForUpdatedModels();
      this.LogUpgradeStartEvents((int) this.nextLevel.Level, this.facilityID, this.facilityID.ToString().ToLower() + "Upgrade", nextLevelCost);
      this.upgradePanel.Populate(this.facilityID, this.nextLevel);
      Save.SaveData();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Cash);
  }

  private void UpdateFacilityManager()
  {
    Game.instance.FacilityManager.Update(this.nextLevel, this.facilityID);
  }

  private void SubtractFromClubBalance(int cost)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    currentManagedClub.Balance -= (double) cost;
    currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].OtherOutgoings += (double) cost;
    AnalyticsController.LogCashOutEvent((double) cost, "facilityUpgrade");
  }

  private void LogUpgradeStartEvents(int level, Facility facilityID, string source, int cost)
  {
    AnalyticsController.LogEvent(source);
    AnalyticsController.LogCashOutEvent((double) cost, source);
    AnalyticsController.LogEvent("facilityUpgradeStarted", new Dictionary<string, string>()
    {
      {
        "facilityName",
        Facilities.GetAnalyticsName(facilityID)
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "startingLevel",
        level.ToString()
      }
    });
  }

  private void LogUpgradeCompleteEvent()
  {
    AnalyticsController.LogEvent("facilityUpgradeComplete", new Dictionary<string, string>()
    {
      {
        "facilityName",
        Facilities.GetAnalyticsName(this.facilityID)
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "currentLevel",
        this.currentLevel.ToString()
      }
    });
  }
}
