// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Stats.StatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.TeamScreen.Stats;

public class StatsScreen : MonoBehaviour
{
  private const int MaxPlayers = 25;
  [SerializeField]
  private TMP_Dropdown statTypeDropdown;
  [SerializeField]
  private List<StatsSubScreen> statsScreens;
  [Header("Game Mode & Team")]
  [SerializeField]
  private bool displayUserClub;
  [SerializeField]
  private GameMode gameMode;
  private PlayerSquad playerSquad;

  private void Awake()
  {
    if (!this.displayUserClub)
      return;
    this.Populate(Game.instance.GetManagedTeamIDForMode(this.gameMode));
  }

  private void OnEnable()
  {
    this.statTypeDropdown.value = 0;
    this.OnStatDropdownValueChanged(0);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(51);

  public void Populate(short teamID)
  {
    this.PopulateStatDropdown();
    this.playerSquad = this.gameMode == GameMode.Club ? Game.clubData(teamID).squad : Game.GetInternationalTeam((int) teamID).Squad;
  }

  private void PopulateStatDropdown()
  {
    for (int index = 0; index < this.statsScreens.Count; ++index)
      this.statTypeDropdown.options.Add(new TMP_Dropdown.OptionData(this.statsScreens[index].StatType.GetTranslation()));
    this.statTypeDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnStatDropdownValueChanged));
  }

  private void OnStatDropdownValueChanged(int index)
  {
    this.ToggleStatType(this.statsScreens[index].StatType);
  }

  private void ToggleStatType(StatType stat)
  {
    for (int index = 0; index < this.statsScreens.Count; ++index)
    {
      this.statsScreens[index].gameObject.SetActive(stat == this.statsScreens[index].StatType);
      if (stat == this.statsScreens[index].StatType)
        this.statsScreens[index].Populate(this.playerSquad.GetPlayersForStat(stat, 25));
    }
  }
}
