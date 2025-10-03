// Decompiled with JetBrains decompiler
// Type: InternationalCompetitionOverviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Shop;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalCompetitionOverviewScreen : MonoBehaviour
{
  private Competition competition;

  private void Awake()
  {
    this.transform.Find("Right/CurrentHolders/Header/Text").GetComponent<TMP_Text>().text = Translation.GetText("current-holders");
    this.PopulateJobOffersPanel();
    this.PopulateScreen(10);
    this.PopulatePickTeamPanel();
    this.PopulateVipPanel();
  }

  private void OnEnable()
  {
    this.ToggleVIPElements();
    this.PopulateJobOffers();
  }

  public void PopulateScreen(int competitionID)
  {
    if (!Game.instance.g_competitions[(CompetitionID) competitionID].IsInternationalMode)
      return;
    this.transform.Find("Left/InternationalInfo/Header/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("int-management");
    string str = Translation.TemplateReplace(Translation.GetText("int-management-explanation-3"), new Dictionary<string, string>()
    {
      {
        "Ultimate Edition",
        Translation.GetText("iap-ultimate-edition")
      }
    });
    this.transform.Find("Left/InternationalInfo/Location").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("int-management-explanation-1")}\n{Translation.GetText("int-management-explanation-2")}\n{Translation.GetText("or")}\n{str}";
    this.competition = Game.instance.g_competitions[(CompetitionID) competitionID];
    this.PopulateNextTournamentPanel();
    this.PopulateCurrentHoldersPanel();
  }

  private void ToggleVIPElements()
  {
    this.transform.Find("Right/PickTeam").gameObject.SetActive(CustomerDataController.Instance.IsVIPUser);
    this.transform.Find("Right/Advert").gameObject.SetActive(!CustomerDataController.Instance.IsVIPUser);
  }

  private void PopulatePickTeamPanel()
  {
    this.transform.Find("Right/PickTeam").Find("Header/Text").GetComponent<TMP_Text>().text = Translation.GetText("select-country");
    Button component = this.transform.Find("Right/PickTeam/Button").GetComponent<Button>();
    component.transform.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("take-control");
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowInternationalTeamSelectModal()));
  }

  private void PopulateVipPanel()
  {
    this.transform.Find("Right/Advert/Panel/Button/Text").GetComponent<TMP_Text>().text = Translation.GetText("shop-now");
    Transform transform = this.transform.Find("Right/Advert/Panel/UltimatePackTemplate");
    transform.GetComponent<VIPProductPanel>().PopulateProduct();
    transform.GetComponent<Button>().onClick.RemoveAllListeners();
    transform.GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front)));
  }

  private void PopulateNextTournamentPanel()
  {
    this.transform.Find("Left/NextTournament").GetComponent<InternationalNextTournamentPanel>().Draw(this.competition);
  }

  private void PopulateCurrentHoldersPanel()
  {
    List<short> list = this.competition.Honours.Keys.ToList<short>();
    list.Sort();
    CountryAssociationID honour = (CountryAssociationID) this.competition.Honours[list.LastOrDefault<short>()];
    Transform transform = this.transform.Find("Right/CurrentHolders/Panel");
    InternationalTeam internationalTeam = Game.GetInternationalTeam(honour);
    Image component = transform.Find("Badge/Image").GetComponent<Image>();
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, component);
    transform.Find("TeamName").GetComponent<TMP_Text>().text = internationalTeam.Name;
  }

  private void PopulateJobOffersPanel()
  {
    Transform transform = this.transform.Find("Right/JobOffers");
    transform.Find("Header/Text").GetComponent<TMP_Text>().text = Translation.GetText("joboffers");
    Button component = transform.Find("Panel/Button").GetComponent<Button>();
    component.transform.Find("Text").GetComponent<TMP_Text>().text = Translation.GetText("view");
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowInternationalJobOffersModal()));
  }

  private void PopulateJobOffers()
  {
    Transform transform = this.transform.Find("Right/JobOffers/Panel");
    List<InternationalTeam> currentJobOffers = Game.instance.InternationalController.ManagerController.CurrentJobOffers;
    for (int index = 0; index < currentJobOffers.Count; ++index)
      this.PopulateJobOffer(transform.Find($"Team{index + 1}"), currentJobOffers[index]);
    InternationalTeam currentPremiumJobOffer = Game.instance.InternationalController.ManagerController.CurrentPremiumJobOffer;
    this.PopulateJobOffer(transform.Find("Team4"), currentPremiumJobOffer);
  }

  private void PopulateJobOffer(Transform panel, InternationalTeam team)
  {
    Image component = panel.Find("Image").GetComponent<Image>();
    ImageController.GetInstance().LoadInternationalTeamImage(team, component);
    panel.Find("Text").GetComponent<TMP_Text>().text = team.Name;
  }
}
