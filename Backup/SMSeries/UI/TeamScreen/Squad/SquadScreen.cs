// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public class SquadScreen : MonoBehaviour
{
  [SerializeField]
  private TMP_Text squadSize;
  [SerializeField]
  private TMP_Dropdown statTypeDropdown;
  [SerializeField]
  private List<SquadSubScreen> screens;
  private TeamStatus currentTeamStatus;
  [Header("Game Mode & Team")]
  [SerializeField]
  private bool displayUserClub;
  [SerializeField]
  private GameMode gameMode;

  private void Awake() => this.Populate();

  private void OnEnable()
  {
    if (!this.displayUserClub)
      return;
    this.CacheSquad(Game.instance.GetManagedTeamIDForMode(this.gameMode));
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(9);

  public void CacheSquad(short teamID)
  {
    PlayerSquad playerSquad = this.gameMode == GameMode.Club ? Game.clubData(teamID).squad : Game.GetInternationalTeam((int) teamID).Squad;
    for (int index = 0; index < this.screens.Count; ++index)
      this.screens[index].CacheSquad((int) teamID, playerSquad);
    this.squadSize.SetText("{0}/{1}", (float) playerSquad.FirstTeamByRating.Count, 25f);
  }

  private void Populate() => this.PopulateDropdown();

  private void PopulateDropdown()
  {
    for (int index = 0; index < this.screens.Count; ++index)
      this.statTypeDropdown.options.Add(new TMP_Dropdown.OptionData(this.screens[index].ScreenType.GetTranslation()));
  }

  public void OnDropdownValueChanged(int index) => this.ToggleStatType((SquadScreenType) index);

  private void ToggleStatType(SquadScreenType screenType)
  {
    for (int index = 0; index < this.screens.Count; ++index)
    {
      SquadSubScreen screen = this.screens[index];
      screen.gameObject.SetActive(screenType == screen.ScreenType);
      if (screen.ScreenType == screenType)
        screen.OnToggleTeamSelection(this.currentTeamStatus);
    }
  }

  public void OnToggleFirstTeam(bool enable)
  {
    if (!enable)
      return;
    this.OnToggleTeamType(TeamStatus.FirstTeam);
  }

  public void OnToggleReserveTeam(bool enable)
  {
    if (!enable)
      return;
    this.OnToggleTeamType(TeamStatus.Reserve);
  }

  public void OnToggleLoanedOut(bool enable)
  {
    if (!enable)
      return;
    this.OnToggleTeamType(TeamStatus.LoanedOut);
  }

  public void OnToggleTeamType(TeamStatus teamStatus)
  {
    for (int index = 0; index < this.screens.Count; ++index)
      this.screens[index].OnToggleTeamSelection(teamStatus);
    this.currentTeamStatus = teamStatus;
  }
}
