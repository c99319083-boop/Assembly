// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Shop.ShopPlayerSpotlightScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Shop;

public class ShopPlayerSpotlightScreen : MonoBehaviour
{
  public const int SpotLightLengths = 1;
  public static System.Action OnMainSpotlightRefreshPurchased;
  [SerializeField]
  private TMP_Text topRowTimer;
  [SerializeField]
  private PurchaseButton refreshButton;
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private List<SpotlightPlayerProductPanel> playerCardsMain;
  [SerializeField]
  private List<SpotlightPlayerProductPanel> playerCardsYouth;

  private void Awake()
  {
    this.refreshButton.onClick.AddListener(new UnityAction(this.OnClickPurchaseRefreshButton));
    this.refreshButton.Populate(100);
  }

  private void OnEnable()
  {
    this.PopulateMainSpotlightPlayers();
    this.PopulateYouthSpotlightPlayers();
    AnalyticsController.LogEvent("visitShopSpotlight");
    SpotlightController.Instance.OnSpotlightSeedChanged += new System.Action(this.SpotlightSeedChanged);
    SpotlightController.OnPlayerSigned += new Action<int>(this.PlayerSigned);
  }

  private void OnDisable()
  {
    SpotlightController.Instance.OnSpotlightSeedChanged -= new System.Action(this.SpotlightSeedChanged);
    SpotlightController.OnPlayerSigned -= new Action<int>(this.PlayerSigned);
  }

  private void PlayerSigned(int _)
  {
    this.PopulateMainSpotlightPlayers();
    this.PopulateYouthSpotlightPlayers();
    this.toggleGroup.SetAllTogglesOff();
  }

  private void Update()
  {
    TMP_Text topRowTimer = this.topRowTimer;
    TimeSpan timeUntilRefresh = SpotlightController.TimeUntilRefresh;
    double minutes = (double) timeUntilRefresh.Minutes;
    timeUntilRefresh = SpotlightController.TimeUntilRefresh;
    double seconds = (double) timeUntilRefresh.Seconds;
    topRowTimer.SetText("{0:00}:{1:00}", (float) minutes, (float) seconds);
  }

  private void PopulateMainSpotlightPlayers()
  {
    SpotlightController.Instance.RefreshMainSpotlightIfNeeded();
    this.DrawMainSpotlight();
  }

  private void DrawMainSpotlight()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    for (int index = 0; index < spotlightPlayerIds.Count; ++index)
      this.playerCardsMain[index].Populate(Game.playerData(spotlightPlayerIds[index]), SpotlightController.PlayerSignType.Spotlight);
  }

  private void OnClickPurchaseRefreshButton()
  {
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
    CustomerDataController.Instance.ConsumeItem(0, 100, new AjaxRequestUnityWebRequestCallback(this.PurchaseRefreshCallBack));
  }

  private void PurchaseRefreshCallBack(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    global::UI.GetInstance().HideGenericLoading();
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "refreshSpotlight");
      SpotlightController.Instance.SpotlightSeedChanged();
      this.DrawMainSpotlight();
      this.DrawYouthSpotlight();
      System.Action refreshPurchased = ShopPlayerSpotlightScreen.OnMainSpotlightRefreshPurchased;
      if (refreshPurchased == null)
        return;
      refreshPurchased();
    }
    else
      Helpers.ShowToast(Translation.GetText("not-enough-credits"));
  }

  private void PopulateYouthSpotlightPlayers()
  {
    SpotlightController.Instance.RefreshYouthSpotlightIfNeeded();
    this.DrawYouthSpotlight();
  }

  private void DrawYouthSpotlight()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentYouthSpotlightPlayerIDs();
    for (int index = 0; index < spotlightPlayerIds.Count; ++index)
      this.playerCardsYouth[index].Populate(Game.playerData(spotlightPlayerIds[index]), SpotlightController.PlayerSignType.SpotlightYouth);
  }

  private void SpotlightSeedChanged()
  {
    if (!((UnityEngine.Object) this != (UnityEngine.Object) null) || !this.gameObject.activeInHierarchy)
      return;
    this.DrawMainSpotlight();
    this.DrawYouthSpotlight();
  }
}
