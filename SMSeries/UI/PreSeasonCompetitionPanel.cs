// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PreSeasonCompetitionPanel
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
namespace SMSeries.UI;

public class PreSeasonCompetitionPanel : MonoBehaviour
{
  private const string DateFormat = "dd MMM yyyy";
  [SerializeField]
  private bool isPremium;
  [SerializeField]
  private PreSeasonCompetitionPanel.OptionIndex option;
  [Header("Continent Sprite References")]
  [SerializeField]
  private Sprite europe;
  [SerializeField]
  private Sprite northAmerica;
  [SerializeField]
  private Sprite southAmerica;
  [SerializeField]
  private Sprite asia;
  [SerializeField]
  private Sprite africa;
  [SerializeField]
  private Sprite australia;
  [Header("Components")]
  [SerializeField]
  private TMP_Text competitionName;
  [SerializeField]
  private TMP_Text location;
  [SerializeField]
  private TMP_Text reward;
  [SerializeField]
  private TMP_Text competitionDate;
  [SerializeField]
  private Image hostImage;
  [SerializeField]
  private Image continentImage;
  [SerializeField]
  private Image sponsorImage;
  [SerializeField]
  private List<Image> participatingTeamImages;
  [SerializeField]
  private Button acceptButton;

  private void Awake()
  {
    if (!((UnityEngine.Object) this.acceptButton != (UnityEngine.Object) null))
      return;
    this.acceptButton.onClick.AddListener(new UnityAction(this.OnClickAcceptButton));
  }

  public void Populate(PreSeasonCompetition competition)
  {
    CountryData countryData = Game.instance.g_CountryData[(int) competition.hostCountryId];
    TMP_Text competitionDate = this.competitionDate;
    DateTime dateTime = competition.startDateTime;
    string str1 = dateTime.ToString("dd MMM yyyy");
    dateTime = competition.finalMatchDateTime;
    string str2 = dateTime.ToString("dd MMM yyyy");
    string sourceText = $"{str1} - {str2}";
    competitionDate.SetText(sourceText);
    this.location.SetText($"{StadiumData.GetName(competition.hostTeamStadium)}  -  {countryData.Name}");
    this.competitionName.SetText(competition.competitionName);
    this.reward.SetText(MonetaryHelpers.GetValueText(competition.rewardMoneyPrize));
    this.hostImage.sprite = CountryFlagImageController.GetInstance().GetFlagImage(countryData.Code);
    this.continentImage.sprite = this.GetContinentImage(countryData.ContinentId);
    for (int index = 0; index < competition.tournamentTeamsList.Count; ++index)
      ImageController.GetInstance().LoadImage((int) competition.tournamentTeamsList[index], this.participatingTeamImages[index], ImageType.Club);
    if ((UnityEngine.Object) this.sponsorImage != (UnityEngine.Object) null)
      this.sponsorImage.sprite = UnityEngine.Resources.Load<Sprite>(SponsorUIData.GetLogoFileName(competition.sponsorID));
    if (!this.isPremium)
      return;
    this.acceptButton.GetComponent<PurchaseButton>().Populate(100);
  }

  private void OnClickAcceptButton()
  {
    if (!this.isPremium)
    {
      this.SetCompetionTypeSelection();
      ModalController.Instance().ShowPreSeasonCompetitionStatusModal(true);
    }
    else
      this.OnClickAcceptPremiumTournament();
  }

  private void SetCompetionTypeSelection()
  {
    int option = (int) this.option;
    PreSeason.preSeasonCompetitionList[option].ScheduleTournamentFixtures();
    PreSeason.preSeasonSelectedEvent = PreSeason.preSeasonCompetitionList[option];
    AnalyticsController.LogEvent("preSeasonTournament", "type", "type_" + PreSeason.preSeasonCompetitionList[option].competitionName);
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.AcceptPreSeasonTournament);
    this.RemoveInactiveCompetitions(option);
    PreSeason.isPreseasonModalShownThisSeason = true;
    Save.SaveData();
    ModalController.Instance().CloseAllModals();
  }

  private void RemoveInactiveCompetitions(int activeIndexToIgnore)
  {
    for (int index = PreSeason.preSeasonCompetitionList.Count - 1; index >= 0; --index)
    {
      if (index != activeIndexToIgnore)
        PreSeason.preSeasonCompetitionList.RemoveAt(index);
    }
  }

  private void OnClickAcceptPremiumTournament()
  {
    ModalController.Instance().ShowConfirmModal(Translation.GetText("confirm"), Translation.GetText("join-premium-tournament-confirm"), new System.Action(this.OnClickConfirmPremiumOption));
  }

  private void OnClickConfirmPremiumOption()
  {
    ModalController.Instance().CloseModal();
    if (CustomerDataController.Instance.HasEnoughCredits(100))
    {
      global::UI.GetInstance().ShowGenericLoading();
      CustomerDataController.Instance.ConsumeItem(0, 100, new AjaxRequestUnityWebRequestCallback(this.ConfirmPremiumOptionCallback), new Dictionary<string, object>());
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  public void ConfirmPremiumOptionCallback(UnityWebRequest response)
  {
    JObject jobject = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(jobject))
      this.ProcessPurchaseRequest(jobject);
    global::UI.GetInstance().HideGenericLoading();
  }

  private void ProcessPurchaseRequest(JObject jsonData)
  {
    int creditAmount = (int) jsonData["updatedvalues"][(object) "Credits"];
    int creditsSpent = (int) jsonData["originalinput"][(object) "Credits"];
    CustomerDataController.Instance.SetCreditAmount(creditAmount, "preSeasonCompetitionModal");
    this.SetCompetionTypeSelection();
    Save.SaveData();
    AnalyticsController.LogInGamePurchaseEvent("preSeasonPremium", creditsSpent);
    SpotlightController.Instance.RefreshMainSpotlightIfNeeded();
    ModalController.Instance().ShowPreSeasonCompetitionStatusModal(true);
  }

  private Sprite GetContinentImage(Continent continent)
  {
    Sprite continentImage;
    switch (continent)
    {
      case Continent.Europe:
        continentImage = this.europe;
        break;
      case Continent.SouthAmerica:
        continentImage = this.northAmerica;
        break;
      case Continent.NorthAmerica:
        continentImage = this.southAmerica;
        break;
      case Continent.Asia:
        continentImage = this.asia;
        break;
      case Continent.Africa:
        continentImage = this.africa;
        break;
      case Continent.Australia:
        continentImage = this.australia;
        break;
      default:
        continentImage = (Sprite) null;
        break;
    }
    return continentImage;
  }

  private enum OptionIndex
  {
    DefaultTournamentOne,
    DefaultTournamentTwo,
    PremiumTournament,
  }
}
