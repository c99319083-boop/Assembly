// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Youth.ReportsRow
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
namespace SMSeries.UI.FacilitiesScreen.Youth;

public class ReportsRow : MonoBehaviour
{
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private PlayerPotential potential;
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text compatibility;
  [SerializeField]
  private TMP_Text development;
  [SerializeField]
  private Image developmentIcon;
  [SerializeField]
  private Button viewReportButton;
  [SerializeField]
  private Button signButton;
  [SerializeField]
  private PurchaseButton buyNowButton;
  [SerializeField]
  private GameObject availableDateRow;
  [SerializeField]
  private TMP_Text availableToSignDate;
  [SerializeField]
  private GameObject playerSignedAnimation;

  private YouthPlayer YouthPlayer { get; set; }

  private PlayerData PlayerData { get; set; }

  private void Awake()
  {
    this.signButton.onClick.AddListener(new UnityAction(this.OnSignPlayer));
    this.viewReportButton.onClick.AddListener(new UnityAction(this.OnClickViewReport));
    this.buyNowButton.onClick.AddListener(new UnityAction(this.SignPlayerForCredits));
    this.buyNowButton.Populate(FacilitiesConfig.YOUTH_SIGN_CREDITS_AMOUNT);
    EventManager.Instance.Subscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  private void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
  }

  private void OnSignYouthPlayer(OnSignYouthPlayerEvent eventArgs)
  {
    if (!Game.instance.g_youthManager.ReachedPerIntakeCap)
      return;
    this.TogglePurchaseWithGoldButton();
  }

  public void Populate(YouthPlayer youthPlayer)
  {
    this.YouthPlayer = youthPlayer;
    this.PlayerData = youthPlayer.PlayerData;
    this.playerCard.Populate(youthPlayer);
    this.age.SetText("{0}", (float) this.PlayerData.Age);
    this.PopulateCompatibility();
    this.PopulatePlayerImprovement();
    this.potential.Populate(this.PlayerData);
    bool reachedPerIntakeCap = Game.instance.g_youthManager.ReachedPerIntakeCap;
    bool isAvailableToSign = this.YouthPlayer.IsAvailableToSign;
    this.signButton.gameObject.SetActive(isAvailableToSign && !reachedPerIntakeCap);
    this.buyNowButton.gameObject.SetActive(isAvailableToSign & reachedPerIntakeCap);
    this.availableDateRow.SetActive(!isAvailableToSign);
    if (!isAvailableToSign)
      this.availableToSignDate.SetText(youthPlayer.AvailableToSignDate.DateMonthYear());
    this.gameObject.SetActive(true);
  }

  private void PopulatePlayerImprovement()
  {
    this.development.SetText(this.PlayerData.RatingState.GetTranslation());
    this.developmentIcon.sprite = this.PlayerData.RatingState.GetImage();
  }

  private void PopulateCompatibility()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    this.compatibility.SetText(Translation.TemplateReplace(RGYBCodeHelpers.GetCompatiblityForClub(Game.CurrentUserClubData, this.PlayerData).GetTranslation(), new Dictionary<string, string>()
    {
      {
        "Player Name",
        this.PlayerData.ShortName
      },
      {
        "Club Name",
        currentUserClubData.GetName()
      }
    }));
  }

  private void OnClickViewReport()
  {
    ModalController.Instance().ShowPlayerProfileModal(this.PlayerData.Id);
  }

  private void OnSignPlayer()
  {
    int currentPerIntakeAmount = YouthAcademy.GetCurrentPerIntakeAmount();
    if (Game.instance.g_youthManager.YouthThisIntake >= currentPerIntakeAmount)
      return;
    this.playerSignedAnimation.SetActive(true);
    this.SignPlayer();
  }

  private void SignPlayer()
  {
    Game.instance.g_youthManager.SignYouthPlayer(this.YouthPlayer);
    this.signButton.gameObject.SetActive(false);
    this.buyNowButton.gameObject.SetActive(false);
  }

  private void TogglePurchaseWithGoldButton()
  {
    if (Game.instance.g_youthManager.SignedYouthPlayers.Contains(this.YouthPlayer.PlayerId))
      return;
    this.signButton.gameObject.SetActive(false);
    this.buyNowButton.gameObject.SetActive(this.YouthPlayer.IsAvailableToSign);
  }

  private void SignPlayerForCredits()
  {
    if (CustomerDataController.Instance.HasEnoughCredits(FacilitiesConfig.YOUTH_SIGN_CREDITS_AMOUNT))
    {
      global::UI.GetInstance().ShowGenericLoading();
      Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
      {
        {
          "clubdataid",
          (object) Club.GetClubWikiID(Game.instance.managedClub[0].ClubID).ToString()
        }
      };
      CustomerDataController.Instance.ConsumeItem(0, FacilitiesConfig.YOUTH_SIGN_CREDITS_AMOUNT, new AjaxRequestUnityWebRequestCallback(this.SignPlayerForCreditsCallback), callBackedVars);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, FacilitiesConfig.YOUTH_SIGN_CREDITS_AMOUNT);
  }

  private void SignPlayerForCreditsCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    int num = CustomerDataController.JsonDataGetSuccess(data) ? 1 : 0;
    global::UI.GetInstance().HideGenericLoading();
    if (num != 0)
    {
      this.playerSignedAnimation.SetActive(true);
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "SignPlayer");
      this.SignPlayer();
      Save.SaveData();
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }
}
