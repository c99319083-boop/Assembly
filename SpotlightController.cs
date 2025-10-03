// Decompiled with JetBrains decompiler
// Type: SpotlightController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using SMSeries.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class SpotlightController : MonoBehaviour
{
  private const string SpotlightProductGold = "signplayer";
  private const string SpotlightProductMain = "playerspotlight";
  private const string SpotlightProductYouth = "playerspotlightyouth";
  public static Action<int> OnPlayerSigned;
  [HideInInspector]
  public bool showSpotlightRefreshModal;
  public System.Action OnSpotlightSeedChanged;
  private int cachedSpotlightSeed = -1;

  public static TimeSpan TimeUntilRefresh
  {
    get
    {
      DateTime serverTime = CustomerDataController.Instance.ServerTime;
      return new DateTime(serverTime.Year, serverTime.Month, serverTime.Day, serverTime.Hour, 0, 0, DateTimeKind.Utc).AddHours(1.0) - serverTime;
    }
  }

  public static SpotlightController Instance { get; private set; }

  public int CurrentSpotlightSeed => CustomerDataController.Instance.ServerTime.Hour;

  public int CachedSpotlightSeed
  {
    get
    {
      if (this.cachedSpotlightSeed == -1)
        this.cachedSpotlightSeed = PlayerPrefs.GetInt("spotlightseed");
      return this.cachedSpotlightSeed;
    }
    set => this.cachedSpotlightSeed = value;
  }

  private void OnEnable()
  {
    this.OnSpotlightSeedChanged += new System.Action(this.RefreshAllMainSpotlight);
    this.OnSpotlightSeedChanged += new System.Action(this.RefreshAllYouthSpotlight);
  }

  private void OnDisable()
  {
    this.OnSpotlightSeedChanged -= new System.Action(this.RefreshAllMainSpotlight);
    this.OnSpotlightSeedChanged -= new System.Action(this.RefreshAllYouthSpotlight);
  }

  private void Awake()
  {
    if ((UnityEngine.Object) SpotlightController.Instance == (UnityEngine.Object) null)
    {
      SpotlightController.Instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  private void Update()
  {
    if (this.CachedSpotlightSeed == this.CurrentSpotlightSeed)
      return;
    this.CachedSpotlightSeed = this.CurrentSpotlightSeed;
    if (!((UnityEngine.Object) Game.instance != (UnityEngine.Object) null) || Game.instance.managedClub == null)
      return;
    this.SpotlightSeedChanged();
  }

  public void SpotlightSeedChanged()
  {
    if (!Save.SaveSlotLoaded || Game.CurrentUserClubData == null)
      return;
    System.Action spotlightSeedChanged = this.OnSpotlightSeedChanged;
    if (spotlightSeedChanged != null)
      spotlightSeedChanged();
    SpotlightController.Instance.showSpotlightRefreshModal = true;
  }

  public void RefreshMainSpotlightIfNeeded()
  {
    if (PlayerPrefs.GetString("spotlightsave") != Save.saveUID)
    {
      this.RefreshAllMainSpotlight();
    }
    else
    {
      if (!this.MainSpotlightNeedsRefresh())
        return;
      this.RefreshMainSpotlight();
    }
  }

  private bool MainSpotlightNeedsRefresh()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentSpotlightPlayerIDs();
    for (int index = 0; index < spotlightPlayerIds.Count; ++index)
    {
      if (spotlightPlayerIds[index] <= 0 || !Game.instance.g_PlayerData.ContainsKey(spotlightPlayerIds[index]) || !Game.playerData(spotlightPlayerIds[index]).IsPlayerSuitableForSpotlight(60))
        return true;
    }
    return PlayerPrefs.GetString("spotlightsave") != Save.saveUID || !PlayerPrefs.HasKey("spotlightseed") || this.CurrentSpotlightSeed != PlayerPrefs.GetInt("spotlightseed");
  }

  private void RefreshMainSpotlight()
  {
    List<PlayerData> spotlightPlayers = SpotlightPlayers.GetCurrentSpotlightPlayers();
    List<int> intList = SpotlightPlayers.Generate(Game.CurrentUserClubData.AverageRatingForShop, 23, 100);
    for (int index = 0; index < spotlightPlayers.Count; ++index)
    {
      if (!spotlightPlayers[index].IsPlayerSuitableForSpotlight(60))
      {
        if (index == 0)
          PlayerPrefs.SetInt("spotlightspecial", intList[index]);
        else
          PlayerPrefs.SetInt($"spotlight{index}", intList[index]);
      }
    }
    PlayerPrefs.SetString("spotlightsave", Save.saveUID);
    PlayerPrefs.SetInt("spotlightseed", this.CurrentSpotlightSeed);
  }

  public void RefreshAllMainSpotlight()
  {
    List<int> intList = SpotlightPlayers.Generate(Game.CurrentUserClubData.AverageRatingForShop, 23, 100);
    PlayerPrefs.SetInt("spotlightspecial", intList[0]);
    PlayerPrefs.SetInt("spotlight1", intList[1]);
    PlayerPrefs.SetInt("spotlight2", intList[2]);
    PlayerPrefs.SetInt("spotlight3", intList[3]);
    PlayerPrefs.SetString("spotlightsave", Save.saveUID);
    PlayerPrefs.SetInt("spotlightseed", this.CurrentSpotlightSeed);
  }

  public void RefreshYouthSpotlightIfNeeded()
  {
    if (PlayerPrefs.GetString("spotlightsaveYouth") != Save.saveUID)
    {
      this.RefreshAllYouthSpotlight();
    }
    else
    {
      if (!this.YouthSpotlightNeedsRefresh())
        return;
      this.RefreshYouthSpotlight();
    }
  }

  private bool YouthSpotlightNeedsRefresh()
  {
    List<int> spotlightPlayerIds = SpotlightPlayers.GetCurrentYouthSpotlightPlayerIDs();
    for (int index = 0; index < spotlightPlayerIds.Count; ++index)
    {
      if (spotlightPlayerIds[index] <= 0 || !Game.instance.g_PlayerData.ContainsKey(spotlightPlayerIds[index]) || !Game.playerData(spotlightPlayerIds[index]).IsPlayerSuitableForSpotlight(60))
        return true;
    }
    return PlayerPrefs.GetString("spotlightsaveYouth") != Save.saveUID || !PlayerPrefs.HasKey("spotlightseedYouth") || this.CurrentSpotlightSeed != PlayerPrefs.GetInt("spotlightseedYouth");
  }

  private void RefreshYouthSpotlight()
  {
    List<PlayerData> spotlightPlayers = SpotlightPlayers.GetCurrentYouthSpotlightPlayers();
    List<int> intList = SpotlightPlayers.Generate(Game.CurrentUserClubData.AverageRatingForShopYouth, 0, 22);
    for (int index = 0; index < spotlightPlayers.Count; ++index)
    {
      if (!spotlightPlayers[index].IsPlayerSuitableForSpotlight(60))
      {
        if (index == 0)
          PlayerPrefs.SetInt("spotlightspecialYouth", intList[index]);
        else
          PlayerPrefs.SetInt($"spotlight{index}Youth", intList[index]);
      }
    }
    PlayerPrefs.SetString("spotlightsaveYouth", Save.saveUID);
    PlayerPrefs.SetInt("spotlightseedYouth", this.CurrentSpotlightSeed);
  }

  public void RefreshAllYouthSpotlight()
  {
    List<int> intList = SpotlightPlayers.Generate(Game.CurrentUserClubData.AverageRatingForShopYouth, 0, 22);
    PlayerPrefs.SetInt("spotlightspecialYouth", intList[0]);
    PlayerPrefs.SetInt("spotlight1Youth", intList[1]);
    PlayerPrefs.SetInt("spotlight2Youth", intList[2]);
    PlayerPrefs.SetInt("spotlight3Youth", intList[3]);
    PlayerPrefs.SetString("spotlightsaveYouth", Save.saveUID);
    PlayerPrefs.SetInt("spotlightseedYouth", this.CurrentSpotlightSeed);
  }

  public void SignPlayer(
    PlayerData playerData,
    SpotlightController.PlayerSignType signType,
    bool discount = false)
  {
    if (Game.instance.CurrentManagedClub.MaxSquadSizeReached())
      Helpers.ShowToast(Translation.GetText("squad-cap-reached"));
    else if (playerData.IsOwnedByManagedClub)
    {
      Helpers.ShowToast(Translation.GetText("error"));
    }
    else
    {
      int goldBalance = CustomerDataController.Instance.GoldBalance;
      int playerCost = this.GetPlayerCost(playerData.ValueForShop, discount);
      int num = playerCost;
      if (goldBalance >= num)
        this.OnSignPlayer(playerData, signType, playerCost);
      else
        this.OnInsufficientCredits(playerCost);
    }
  }

  private int GetPlayerCost(float playerValue, bool discount)
  {
    int playerCost = Player.GetCreditPlayerValue(playerValue);
    if (discount)
      playerCost = Player.GetCreditPlayerValueSpotlight(playerValue);
    if (playerCost < 5)
      playerCost = 5;
    return playerCost;
  }

  private void OnSignPlayer(
    PlayerData playerData,
    SpotlightController.PlayerSignType signType,
    int cost)
  {
    global::UI.GetInstance().ShowGenericLoading(Translation.GetText("processing-purchase"));
    Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
    {
      {
        "playerid",
        (object) playerData.Id.ToString()
      },
      {
        "productname",
        (object) this.GetProductName(signType)
      }
    };
    CustomerDataController.Instance.ConsumeItem(0, cost, new AjaxRequestUnityWebRequestCallback(this.OnSignPlayerCallback), callBackedVars);
  }

  private string GetProductName(SpotlightController.PlayerSignType signType)
  {
    string productName;
    switch (signType)
    {
      case SpotlightController.PlayerSignType.Gold:
        productName = "signplayer";
        break;
      case SpotlightController.PlayerSignType.Spotlight:
        productName = "playerspotlight";
        break;
      case SpotlightController.PlayerSignType.SpotlightYouth:
        productName = "playerspotlightyouth";
        break;
      default:
        productName = "";
        break;
    }
    return productName;
  }

  private void OnSignPlayerCallback(UnityWebRequest response)
  {
    UnityEngine.Debug.Log((object) ("PlayerSpotLightSceneController.SignPlayerCallback() response " + response.downloadHandler.text));
    JObject data = JObject.Parse(response.downloadHandler.text);
    JObject jobject = JObject.Parse(data["callback"].ToString());
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      int playerId = (int) jobject["playerid"];
      int creditsSpent = (int) data["originalinput"][(object) "Credits"];
      string str = (string) jobject["productname"];
      PlayerData playerData = Game.playerData(playerId);
      ContractResultPanel.OnCloseModal = new System.Action(this.OnCloseContractResultModal);
      ModalController.Instance().ShowContractResultModal(playerData, true);
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "signSpotlightPlayer");
      TransfersController.instance.BoughtPlayerWithGold(playerData, str);
      this.RefreshMainSpotlightIfNeeded();
      this.RefreshYouthSpotlightIfNeeded();
      AnalyticsController.LogInGamePurchaseEvent(str, creditsSpent);
      Action<int> onPlayerSigned = SpotlightController.OnPlayerSigned;
      if (onPlayerSigned != null)
        onPlayerSigned(playerId);
      Save.SaveData();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
    global::UI.GetInstance().HideGenericLoading();
  }

  private void OnCloseContractResultModal()
  {
    ModalController.Instance().CloseAllModals();
    global::UI.GetInstance().ChangeScreen(9, forceRedraw: true);
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Spotlight);
  }

  private void OnInsufficientCredits(int cost)
  {
    ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, cost);
  }

  public enum PlayerSignType
  {
    Gold,
    Spotlight,
    SpotlightYouth,
  }
}
