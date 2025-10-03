// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.Squad.InternationalSquadSelectionModal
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
namespace SMSeries.UI.International.Squad;

public class InternationalSquadSelectionModal : MonoBehaviour
{
  [Header("Sprites")]
  [SerializeField]
  private Sprite warningIcon;
  [SerializeField]
  private Sprite errorIcon;
  [Header("Objects In Scene")]
  [SerializeField]
  private TextMeshProUGUI currentSquadCountText;
  [SerializeField]
  private Transform squadInfoList;
  [Header("Buttons")]
  [SerializeField]
  private Button autoPickButton;
  [SerializeField]
  private Button editButton;
  [SerializeField]
  private Button confirmButton;
  [Header("Templates")]
  [SerializeField]
  private GameObject noConcerns;
  [SerializeField]
  private GameObject playerSuspendedTemplate;
  [SerializeField]
  private GameObject playerInjuredTemplate;
  [SerializeField]
  private GameObject playerConditionTemplate;
  [SerializeField]
  private GameObject squadSizeTemplate;
  [SerializeField]
  private GameObject positionWarningTemplate;
  [SerializeField]
  private GameObject squadPlayerTemplate;
  private ManagedAssociation managedTeam;
  private List<SquadValidationError> squadValidationErrorList;
  private List<SquadValidationWarning> squadValidationWarningList;
  private List<PlayerData> injuredPlayersList;
  private List<PlayerSuspension> suspendedPlayerList;
  private List<PlayerData> lowFitnessPlayerList;

  public int NumSquadInfoItems
  {
    get
    {
      return this.squadValidationErrorList.Count + this.squadValidationWarningList.Count + this.injuredPlayersList.Count + this.suspendedPlayerList.Count + this.lowFitnessPlayerList.Count;
    }
  }

  private void OnEnable()
  {
    CustomerDataController.OnBoostsBalanceChanged += new System.Action(this.Refresh);
  }

  private void OnDisable()
  {
    CustomerDataController.OnBoostsBalanceChanged -= new System.Action(this.Refresh);
  }

  private void Start()
  {
    this.managedTeam = Game.CurrentUserManagedAssociation;
    this.PopulateSquadInfoLists();
    this.RefreshCurrentSquadCountText();
    this.noConcerns.SetActive(false);
    this.RefreshSquadInfoList();
    this.RefreshCurrentSquad();
    this.DrawButtons();
  }

  private void PopulateSquadInfoLists()
  {
    this.squadValidationErrorList = this.managedTeam.GetSquadSelectionErrors();
    this.squadValidationWarningList = this.managedTeam.GetSquadSelectionWarnings();
    this.injuredPlayersList = this.managedTeam.Data.Squad.GetInjuredPlayers();
    this.suspendedPlayerList = this.managedTeam.Data.GetSuspendedPlayers();
    this.lowFitnessPlayerList = this.managedTeam.Data.Squad.GetPlayersWithLowFitness();
  }

  private void RefreshCurrentSquadCountText()
  {
    this.currentSquadCountText.text = $"{this.managedTeam.Data.Squad.Count}/{25}";
  }

  private void RefreshSquadInfoList()
  {
    this.ClearSquadInfoList();
    this.AddSquadIssues();
    this.AddInjuredPlayers();
    this.AddSuspendedPlayers();
    this.AddLowFitnessPlayers();
    this.AddSquadWarnings();
    this.DisplayNoIssuesIfRequired();
  }

  private void ClearSquadInfoList()
  {
    foreach (Transform squadInfo in this.squadInfoList)
    {
      if ((UnityEngine.Object) squadInfo.gameObject != (UnityEngine.Object) this.noConcerns)
        UnityEngine.Object.Destroy((UnityEngine.Object) squadInfo.gameObject);
    }
  }

  private void AddSquadIssues()
  {
    foreach (SquadValidationError squadValidationError in this.squadValidationErrorList)
      this.PopulateSquadIssueRow(squadValidationError);
  }

  private void PopulateSquadIssueRow(SquadValidationError error)
  {
    GameObject rowFromErrorCode = this.GetSquadRowFromErrorCode(error.Code);
    rowFromErrorCode.transform.Find("Cell0/Image").GetComponent<Image>().sprite = this.errorIcon;
    rowFromErrorCode.transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>().text = $"{error.Actual}/{error.Expected}";
    rowFromErrorCode.transform.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = TranslationHelpers.GetSquadErrorCodeString(error.Code);
    this.PopulateEditSquadButton(rowFromErrorCode.transform.Find("Cell4/Image/Button_Primary").GetComponent<Button>());
    rowFromErrorCode.SetActive(true);
  }

  private GameObject GetSquadRowFromErrorCode(SquadErrorCode code)
  {
    GameObject rowFromErrorCode;
    switch (code)
    {
      case SquadErrorCode.NotEnoughPlayers:
        rowFromErrorCode = this.GetSquadSizeIssueRow();
        break;
      case SquadErrorCode.NotEnoughKeepers:
        rowFromErrorCode = this.GetPositionIssueRow(global::PlayerPosition.GK);
        break;
      case SquadErrorCode.TooManyInjuredPlayers:
        rowFromErrorCode = this.GetTooManyInjuriesIssueRow();
        break;
      case SquadErrorCode.TooManySuspendedPlayers:
        rowFromErrorCode = this.GetTooManySuspensionsIssueRow();
        break;
      default:
        rowFromErrorCode = (GameObject) null;
        break;
    }
    return rowFromErrorCode;
  }

  private void AddInjuredPlayers()
  {
    bool flag = false;
    for (int index = 0; index < this.squadValidationErrorList.Count; ++index)
    {
      if (this.squadValidationErrorList[index].Code == SquadErrorCode.TooManyInjuredPlayers)
      {
        flag = true;
        break;
      }
    }
    foreach (PlayerData injuredPlayers in this.injuredPlayersList)
    {
      double totalDays = (injuredPlayers.InjuryReturnDate - Game.instance.CurrentDate).TotalDays;
      Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.playerInjuredTemplate, this.squadInfoList).transform;
      transform.Find("Cell0/Image").GetComponent<Image>().sprite = flag ? this.errorIcon : this.warningIcon;
      transform.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = injuredPlayers.Name;
      transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>().text = $"{Translation.GetText("playerinfo-injured")} - {Translation.TemplateReplace(Translation.GetText("number-of-days"), new Dictionary<string, string>()
      {
        {
          "number",
          Math.Ceiling(totalDays).ToString()
        }
      })}";
      this.PopulatePlayerBoostButton(transform.Find("Cell4/Image/Button_Primary").GetComponent<Button>(), injuredPlayers);
      transform.gameObject.SetActive(true);
    }
  }

  private void AddSuspendedPlayers()
  {
    bool flag = false;
    for (int index = 0; index < this.squadValidationErrorList.Count; ++index)
    {
      if (this.squadValidationErrorList[index].Code == SquadErrorCode.TooManySuspendedPlayers)
      {
        flag = true;
        break;
      }
    }
    foreach (PlayerSuspension suspendedPlayer in this.suspendedPlayerList)
    {
      Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.playerSuspendedTemplate, this.squadInfoList).transform;
      transform.Find("Cell0/Image").GetComponent<Image>().sprite = flag ? this.errorIcon : this.warningIcon;
      transform.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = suspendedPlayer.Player.Name;
      TextMeshProUGUI component = transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>();
      component.text = Translation.GetText("suspension") + " - ";
      if (suspendedPlayer.BanLength == 1)
        component.text += Translation.GetText("one-game");
      else
        component.text += Translation.TemplateReplace(Translation.GetText("num-games"), new Dictionary<string, string>()
        {
          {
            "Number",
            suspendedPlayer.BanLength.ToString()
          }
        });
      this.PopulatePlayerBoostButton(transform.Find("Cell4/Image/Button_Primary").GetComponent<Button>(), suspendedPlayer.Player);
      transform.gameObject.SetActive(true);
    }
  }

  private void AddLowFitnessPlayers()
  {
    foreach (PlayerData lowFitnessPlayer in this.lowFitnessPlayerList)
    {
      Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.playerConditionTemplate, this.squadInfoList).transform;
      transform.Find("Cell0/Image").GetComponent<Image>().sprite = this.warningIcon;
      transform.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = lowFitnessPlayer.Name;
      transform.Find("Cell2/Image/PlayerFitness").GetComponent<ProgressionBar>().Populate(0.0f, (float) lowFitnessPlayer.Fitness, 100f);
      transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("not-match-fit");
      this.PopulatePlayerBoostButton(transform.Find("Cell4/Image/Button_Primary").GetComponent<Button>(), lowFitnessPlayer);
      transform.gameObject.SetActive(true);
    }
  }

  private void RefreshCurrentSquad()
  {
    this.ClearCurrentSquad();
    List<PlayerData> list = new List<PlayerData>();
    list.AddRange<PlayerData>((ReadOnlyList<PlayerData>) this.managedTeam.Data.Squad.Players);
    list.Sort((Comparison<PlayerData>) ((a, b) =>
    {
      if (a.FavouredPosition() < b.FavouredPosition())
        return -1;
      return b.FavouredPosition() < a.FavouredPosition() ? 1 : b.DisplayRating - a.DisplayRating;
    }));
    foreach (PlayerData playerData in list)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.squadPlayerTemplate, this.squadPlayerTemplate.transform.parent);
      gameObject.GetComponent<SquadSimplePlayerRow>().Populate(playerData);
      gameObject.SetActive(true);
    }
  }

  private void ClearCurrentSquad()
  {
    foreach (Transform transform in this.squadPlayerTemplate.transform.parent)
    {
      if (transform.gameObject.activeSelf)
        UnityEngine.Object.Destroy((UnityEngine.Object) transform.gameObject);
    }
  }

  private void PopulatePlayerBoostButton(Button button, PlayerData playerData)
  {
    button.onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowPlayerProfileModal(playerData.Id)));
  }

  private void PopulateEditSquadButton(Button button)
  {
    button.onClick.AddListener((UnityAction) (() =>
    {
      ModalController.Instance().CloseModal();
      global::UI.GetInstance().ChangeScreen(109);
    }));
  }

  private void AddSquadWarnings()
  {
    foreach (SquadValidationWarning validationWarning in this.squadValidationWarningList)
      this.PopulateSquadWarningRow(validationWarning);
  }

  private void PopulateSquadWarningRow(SquadValidationWarning warning)
  {
    GameObject rowFromWarningCode = this.GetSquadRowFromWarningCode(warning.Code);
    rowFromWarningCode.transform.Find("Cell0/Image").GetComponent<Image>().sprite = this.warningIcon;
    rowFromWarningCode.transform.Find("Cell1/Text").GetComponent<TextMeshProUGUI>().text = TranslationHelpers.GetSquadWarningCodeString(warning.Code);
    rowFromWarningCode.transform.Find("Cell3/Text").GetComponent<TextMeshProUGUI>().text = $"{warning.Actual}/{warning.Expected}";
    this.PopulateEditSquadButton(rowFromWarningCode.transform.Find("Cell4/Image/Button_Primary").GetComponent<Button>());
    rowFromWarningCode.SetActive(true);
  }

  private GameObject GetSquadRowFromWarningCode(SquadWarningCode code)
  {
    GameObject rowFromWarningCode;
    switch (code)
    {
      case SquadWarningCode.LowOnDefenders:
        rowFromWarningCode = this.GetPositionIssueRow(global::PlayerPosition.Def);
        break;
      case SquadWarningCode.LowOnMidfielders:
        rowFromWarningCode = this.GetPositionIssueRow(global::PlayerPosition.Mid);
        break;
      case SquadWarningCode.LowOnForwards:
        rowFromWarningCode = this.GetPositionIssueRow(global::PlayerPosition.AnyFwd);
        break;
      default:
        rowFromWarningCode = (GameObject) null;
        break;
    }
    return rowFromWarningCode;
  }

  private GameObject GetSquadSizeIssueRow()
  {
    return UnityEngine.Object.Instantiate<GameObject>(this.squadSizeTemplate, this.squadInfoList);
  }

  private GameObject GetTooManySuspensionsIssueRow()
  {
    return UnityEngine.Object.Instantiate<GameObject>(this.playerSuspendedTemplate, this.squadInfoList);
  }

  private GameObject GetTooManyInjuriesIssueRow()
  {
    return UnityEngine.Object.Instantiate<GameObject>(this.playerInjuredTemplate, this.squadInfoList);
  }

  private GameObject GetPositionIssueRow(global::PlayerPosition position)
  {
    Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.positionWarningTemplate, this.squadInfoList).transform;
    transform.Find("Cell2/Image/PlayerPos").GetComponent<SMSeries.UI.PlayerPosition>().Populate((int) position);
    return transform.gameObject;
  }

  private void DisplayNoIssuesIfRequired()
  {
    if (this.NumSquadInfoItems != 0)
      return;
    this.noConcerns.SetActive(true);
  }

  private void DrawButtons()
  {
    this.autoPickButton.onClick.AddListener(new UnityAction(this.OnClickAutoPickButton));
    this.PopulateEditSquadButton(this.editButton);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.RefreshConfirmButton();
  }

  private void OnClickAutoPickButton()
  {
    InternationalController.Instance.AutoPickSquad();
    this.Refresh();
  }

  private void OnClickConfirmButton()
  {
    if (this.managedTeam.ConfirmSquadSelection())
      ModalController.Instance().CloseModal();
    else
      Helpers.ShowToast(Translation.GetText("int-squadselect-error"));
  }

  private void RefreshConfirmButton()
  {
    this.confirmButton.interactable = this.managedTeam.IsValidSquadSelection();
  }

  private void Refresh()
  {
    this.PopulateSquadInfoLists();
    this.RefreshCurrentSquadCountText();
    this.RefreshSquadInfoList();
    this.RefreshCurrentSquad();
    this.RefreshConfirmButton();
  }
}
