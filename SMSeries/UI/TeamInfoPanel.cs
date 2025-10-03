// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamInfoPanel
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
namespace SMSeries.UI;

public class TeamInfoPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private Image teamLogosmall;
  [SerializeField]
  private ProgressionBar teamRating;
  [SerializeField]
  private ProgressionBar financesRating;
  [Header("League")]
  [SerializeField]
  private GameObject leaguePanel;
  [SerializeField]
  private Image leagueImage;
  [SerializeField]
  private TMP_Text leagueName;
  [Header("Country")]
  [SerializeField]
  private GameObject countryPanel;
  [SerializeField]
  private Image countryImage;
  [SerializeField]
  private TMP_Text countryName;
  [Header("Manager")]
  [SerializeField]
  private ManagerBanner managerBanner;
  [Header("Next Fixture")]
  [SerializeField]
  private TMP_Text nextFixtureInfo;
  [Header("Club Takeover")]
  [SerializeField]
  private bool forceHideTakeover;
  [SerializeField]
  private GameObject takeoverButtonParent;
  [SerializeField]
  private PurchaseButton takeoverButton;
  private Club club;

  public void Populate(Club club)
  {
    this.club = club;
    ImageController.GetInstance().LoadImage((int) club.ID, this.teamLogo, ImageType.Club);
    ImageController.GetInstance().LoadImage((int) club.ID, this.teamLogosmall, ImageType.Club);
    this.teamName.SetText(club.Name);
    this.teamRating.Populate(0.0f, club.RatingNormalized, 10f);
    this.PopulateFinances();
    this.managerBanner.Populate(club.ManagerId);
    this.leagueName.SetText(LeagueData.GetName(club.LeagueID));
    ImageController.GetInstance().LoadImage((int) club.LeagueID, this.leagueImage, ImageType.League);
    this.countryImage.sprite = CountryFlagImageController.GetInstance().GetFlagImage(club.Country.Code);
    this.countryName.SetText(club.Country.Name);
    this.PopulateNextFixture(club.ID, GameMode.Club);
    this.PopulateTakeOver();
  }

  public void Populate(InternationalTeam team)
  {
    ImageController.GetInstance().LoadInternationalTeamImage(team, this.teamLogo);
    ImageController.GetInstance().LoadInternationalTeamImage(team, this.teamLogosmall);
    this.teamName.SetText(team.Name);
    this.leaguePanel.SetActive(false);
    this.countryPanel.SetActive(false);
    this.teamRating.Populate(0.0f, (float) Helpers.calculateClubStarRatingNumber(team.Rating), 10f);
    this.managerBanner.Populate(team.ManagerID);
    this.PopulateNextFixture((short) team.AssociationID, GameMode.International);
  }

  private void PopulateFinances()
  {
    if (this.club.IsClubPlayable)
    {
      this.financesRating.Populate(0.0f, Helpers.GetFinanceStarRating(this.club.FinanceRating), 10f);
    }
    else
    {
      this.financesRating.Populate(0.0f, 0.0f, 10f);
      this.financesRating.GetComponentInChildren<TMP_Text>().SetText("?");
    }
  }

  private void PopulateNextFixture(short teamId, GameMode gameMode)
  {
    Fixture fixture = FixtureListHelpers.GetNextFixtureForTeam(teamId, gameMode)?.fixture;
    if (fixture != (Fixture) null)
      this.nextFixtureInfo.SetText($"{$"{TimeDateHelpers.FormatShortDateForFixture(fixture.Time)} | {Helpers.GetCompetitionName(fixture.competitiontype, fixture.CompetitionID)}"} | {fixture.FixtureLocation(teamId)}");
    this.nextFixtureInfo.gameObject.SetActive(fixture != (Fixture) null);
  }

  private void PopulateTakeOver()
  {
    if (!App.instance.IsCreateClubSave && !this.forceHideTakeover)
    {
      this.takeoverButton.Populate(this.club.TakeoverPrice);
      bool flag = Game.instance.ManagedClubProfile.CanManageClub(this.club);
      if (flag)
        this.takeoverButton.onClick.AddListener(new UnityAction(this.OnClickTakeoverClub));
      this.takeoverButtonParent.SetActive(flag);
    }
    else
      this.takeoverButtonParent.SetActive(false);
  }

  private void OnClickTakeoverClub()
  {
    if (CustomerDataController.Instance.GoldBalance >= this.club.TakeoverPrice)
      ModalController.Instance().ShowConfirmModal(Translation.GetText("take-over"), Translation.SingularReplace("apply-job-confirm", this.club.Name), new System.Action(this.OnConfirmTakeover));
    else
      ModalController.Instance().ShowInsufficientInGameCurrencyModal(CurrencyType.Gold);
  }

  private void OnConfirmTakeover()
  {
    global::UI.GetInstance().ShowGenericLoading();
    Dictionary<string, object> callBackedVars = new Dictionary<string, object>()
    {
      {
        "clubid",
        (object) this.club.ID.ToString()
      },
      {
        "clubdataid",
        (object) Club.GetClubWikiID(Game.instance.CurrentManagedClubId).ToString()
      }
    };
    CustomerDataController.Instance.ConsumeItem(0, this.club.TakeoverPrice, new AjaxRequestUnityWebRequestCallback(this.ClubTakeoverCallBack), callBackedVars);
  }

  public void ClubTakeoverCallBack(UnityWebRequest response)
  {
    global::UI.GetInstance().HideGenericLoading();
    JObject data = JObject.Parse(response.downloadHandler.text);
    JObject jobject = JObject.Parse(data["callback"].ToString());
    if (!CustomerDataController.JsonDataGetSuccess(data))
      return;
    int creditAmount = (int) data["updatedvalues"][(object) "Credits"];
    int clubId = (int) jobject["clubid"];
    int goldAmount = (int) data["originalinput"][(object) "Credits"];
    CustomerDataController.Instance.SetCreditAmount(creditAmount, "clubTakeover");
    Game.instance.jobApplicationManager.TakeJob((short) clubId);
    Save.SaveData();
    Game.instance.jobApplicationManager.LogTakeJobEvent((short) clubId, goldAmount);
  }
}
