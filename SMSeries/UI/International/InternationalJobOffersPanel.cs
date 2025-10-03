// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.InternationalJobOffersPanel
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
namespace SMSeries.UI.International;

public class InternationalJobOffersPanel : MonoBehaviour
{
  [SerializeField]
  private bool isPremium;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private ProgressionBar teamRatingProgressionBar;
  [SerializeField]
  private TMP_Text expectations;
  [SerializeField]
  private Button acceptButton;
  [SerializeField]
  private PurchaseButton purchaseButton;
  [SerializeField]
  private GameObject premiumLockedState;
  [Header("Continental Competition")]
  [SerializeField]
  private TMP_Text continentalValue;
  [SerializeField]
  private Image continentalImage;
  [Header("World Cup Competition")]
  [SerializeField]
  private TMP_Text worldCupValue;
  [SerializeField]
  private Image worldCupImage;
  private InternationalTeam team;

  public void Populate(InternationalTeam internationalTeam)
  {
    this.team = internationalTeam;
    this.teamName.SetText(this.team.Name);
    ImageController.GetInstance().LoadInternationalTeamImage(this.team, this.teamImage);
    this.teamRatingProgressionBar.Populate(0.0f, (float) this.team.Squad.Top15AverageRating, 100f);
    this.PopulateHonours();
    this.expectations.SetText(TranslationHelpers.GetInternationalExpectation(this.team));
    if (this.isPremium)
    {
      this.PopulatePremiumJobOfferOnClick();
      this.premiumLockedState.SetActive(!CustomerDataController.Instance.IsVIPUser);
    }
    else
    {
      this.purchaseButton.gameObject.SetActive(false);
      this.acceptButton.onClick.AddListener(new UnityAction(this.PopulateJobOfferOnClick));
    }
  }

  private void PopulateHonours()
  {
    CompetitionID internationalTeam = Competition.GetCompetitionForInternationalTeam(this.team.ContinentID);
    this.PopulateWorldCupHonours();
    this.PopulateContinentalHonours(internationalTeam);
  }

  private void PopulateWorldCupHonours()
  {
    this.worldCupValue.SetText("x{0}", (float) Competition.GetHonoursForInternationalCompetition(CompetitionID.FifaWorldCup, this.team.AssociationID).Count);
    Helpers.LoadCompetitionImage(eCompetitionType.International, CompetitionID.UefaEuropaLeague, this.worldCupImage);
  }

  private void PopulateContinentalHonours(CompetitionID competitionID)
  {
    this.continentalValue.SetText("x{0}", (float) Competition.GetHonoursForInternationalCompetition(competitionID, this.team.AssociationID).Count);
    Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(competitionID), this.continentalImage);
  }

  private void PopulateJobOfferOnClick()
  {
    this.ConfirmJobOffer(this.GetConfirmMessageText(), new System.Action(this.AcceptJobOffer));
  }

  private void PopulatePremiumJobOfferOnClick()
  {
    if (CustomerDataController.Instance.IsVIPUser)
    {
      this.acceptButton.GetComponentInChildren<TMP_Text>().SetText(Translation.GetText("accept-offer"));
      this.acceptButton.onClick.AddListener(new UnityAction(this.OnClickPremiumJobOfferVIP));
    }
    else
    {
      this.purchaseButton.Populate(this.team.CreditCost);
      this.purchaseButton.onClick.AddListener(new UnityAction(this.OnClickPremiumJobOffer));
    }
    this.acceptButton.gameObject.SetActive(CustomerDataController.Instance.IsVIPUser);
    this.purchaseButton.gameObject.SetActive(!CustomerDataController.Instance.IsVIPUser);
  }

  private void OnClickPremiumJobOfferVIP()
  {
    this.ConfirmJobOffer(this.GetConfirmMessageText(), new System.Action(this.AcceptJobOffer));
  }

  private void OnClickPremiumJobOffer()
  {
    int creditCost = this.team.CreditCost;
    string confirmMessage = $"{Translation.TemplateReplace(Translation.GetText("iap-desc-credits"), this.GetReplacements(this.team))}\n\n{this.GetConfirmMessageText()}";
    if (CustomerDataController.Instance.HasEnoughCredits(creditCost))
    {
      System.Action onConfirmJobOffer = (System.Action) (() =>
      {
        global::UI.GetInstance().ShowGenericLoading();
        CustomerDataController.Instance.ConsumeItem(0, creditCost, (AjaxRequestUnityWebRequestCallback) (request => this.AcceptPremiumJobOfferCallback(request)));
      });
      this.ConfirmJobOffer(confirmMessage, onConfirmJobOffer);
    }
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold, creditCost);
  }

  private void AcceptPremiumJobOfferCallback(UnityWebRequest response)
  {
    JObject data = JObject.Parse(response.downloadHandler.text);
    if (CustomerDataController.JsonDataGetSuccess(data))
    {
      int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
      int creditsSpent = (int) data["originalinput"][(object) "Credits"];
      CustomerDataController.Instance.SetCreditAmount(creditAmount, "premiumInternationalJobOffer");
      AnalyticsController.LogInGamePurchaseEvent("premiumInternationalJobOffer", creditsSpent);
      this.AcceptJobOffer();
    }
    global::UI.GetInstance().HideGenericLoading();
  }

  private string GetConfirmMessageText()
  {
    Dictionary<string, string> replacements = this.GetReplacements(this.team);
    string confirmMessageText = Translation.TemplateReplace(Translation.GetText("take-control-confirm"), replacements);
    if (Game.instance.ManagesInternationalTeam)
    {
      string str = Translation.TemplateReplace(Translation.GetText("int-changeteam"), replacements);
      confirmMessageText = $"{confirmMessageText}\n\n{str}";
    }
    return confirmMessageText;
  }

  private Dictionary<string, string> GetReplacements(InternationalTeam team)
  {
    return new Dictionary<string, string>()
    {
      {
        "Club Name",
        team.Name
      },
      {
        "Amount",
        team.CreditCost.ToString()
      },
      {
        "current club",
        Game.instance.ManagesInternationalTeam ? Game.instance.CurrentManagedInternationalTeam.Name : ""
      }
    };
  }

  private void ConfirmJobOffer(string confirmMessage, System.Action onConfirmJobOffer)
  {
    ModalController.Instance().ShowInternationalJobConfirmModal(this.team, confirmMessage, onConfirmJobOffer);
  }

  private void AcceptJobOffer()
  {
    this.GetComponent<InternationalJobController>().TakeInternationalJob(this.team.AssociationID);
  }
}
