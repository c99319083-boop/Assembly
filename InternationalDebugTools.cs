// Decompiled with JetBrains decompiler
// Type: InternationalDebugTools
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class InternationalDebugTools : MonoBehaviour
{
  [SerializeField]
  private TMP_Dropdown setTeamDropdown;
  [SerializeField]
  private Button setTeamButton;
  [SerializeField]
  private GameObject AddInjuryPanel;
  [SerializeField]
  private GameObject AddSuspensionPanel;
  private CountryAssociationID newTeamID = CountryAssociationID.NoAssociation;
  private int selectedPlayerID = -1;

  private CountryAssociationID CurrentTeamID => Game.CurrentUserManagedAssociation.AssociationID;

  private void Awake()
  {
    this.DrawSetTeamPanel();
    this.Refresh();
  }

  private void Refresh()
  {
    this.DrawAddInjuryPanel();
    this.DrawAddSuspensionPanel();
  }

  private void DrawSetTeamPanel()
  {
    List<CountryAssociationID> teamIDs = Game.instance.g_InternationalTeam.Keys.ToList<CountryAssociationID>();
    List<InternationalTeam> list = Game.instance.g_InternationalTeam.Values.ToList<InternationalTeam>();
    for (int index = 0; index < list.Count; ++index)
      this.setTeamDropdown.options.Add(new TMP_Dropdown.OptionData(list[index].Name));
    this.setTeamDropdown.onValueChanged.AddListener((UnityAction<int>) (value => this.newTeamID = teamIDs[value]));
    this.setTeamDropdown.value = (int) (short) teamIDs[0];
    this.setTeamButton.onClick.AddListener((UnityAction) (() => this.OnClickSetTeam()));
  }

  private void OnClickSetTeam()
  {
    if (Game.instance.CurrentManagedAssociationId != this.newTeamID)
    {
      InternationalController.Instance.UserTakeInternationalJob(this.newTeamID);
      ModalController.Instance().CloseAllModals();
      InternationalJobController.TakeInternationalJob();
      Save.SaveData();
      this.Refresh();
    }
    else
      Helpers.ShowToast("Already managing selected Team");
  }

  private void DrawAddInjuryPanel()
  {
    this.AddInjuryPanel.SetActive(this.CurrentTeamID != CountryAssociationID.NoAssociation);
    if (this.CurrentTeamID == CountryAssociationID.NoAssociation)
      return;
    this.DrawPlayerDropdown(this.AddInjuryPanel.transform.Find("Dropdown").GetComponent<TMP_Dropdown>());
    Button component = this.AddInjuryPanel.transform.Find("Button").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => this.AddInjuryOnClick()));
  }

  private void AddInjuryOnClick()
  {
    int result;
    if (int.TryParse(this.AddInjuryPanel.transform.Find("Days").GetComponent<TMP_InputField>().text, out result))
    {
      Game.instance.g_injuredPlayers.AddPlayerInjury(this.selectedPlayerID, Game.instance.CurrentDate, Game.instance.CurrentDate.AddDays((double) result), 200);
      Helpers.ShowToast("Added Injury");
    }
    else
      Helpers.ShowToast("Could not parse injury length");
  }

  private void DrawAddSuspensionPanel()
  {
    this.AddSuspensionPanel.SetActive(this.CurrentTeamID != CountryAssociationID.NoAssociation);
    if (this.CurrentTeamID == CountryAssociationID.NoAssociation)
      return;
    this.DrawPlayerDropdown(this.AddSuspensionPanel.transform.Find("Dropdown").GetComponent<TMP_Dropdown>());
    Button component = this.AddSuspensionPanel.transform.Find("Button").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => this.AddSuspensionOnClick()));
  }

  private void AddSuspensionOnClick()
  {
    TMP_InputField component = this.AddSuspensionPanel.transform.Find("Days").GetComponent<TMP_InputField>();
    InternationalTeam internationalTeam = Game.GetInternationalTeam(this.CurrentTeamID);
    Competition competition = internationalTeam.CurrentCompetition() ?? internationalTeam.NextCompetition();
    if (competition == null)
    {
      Helpers.ShowToast("No international comp exists to apply ban");
    }
    else
    {
      int result;
      if (int.TryParse(component.text, out result))
      {
        competition.Suspensions.AddBan(this.selectedPlayerID, result);
        Helpers.ShowToast("Added ban");
      }
      else
        Helpers.ShowToast("Could not parse injury length");
    }
  }

  private void DrawPlayerDropdown(TMP_Dropdown dropdown)
  {
    PlayerSquad playerSquad = Game.CurrentUserManagedAssociation.Data.Squad;
    foreach (PersonData player in (ReadOnlyList<PlayerData>) playerSquad.Players)
    {
      TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData(player.Name);
      dropdown.options.Add(optionData);
    }
    dropdown.onValueChanged.RemoveAllListeners();
    dropdown.onValueChanged.AddListener((UnityAction<int>) (value => this.selectedPlayerID = playerSquad.Players[value].Id));
    this.selectedPlayerID = playerSquad.Players[0].Id;
  }
}
