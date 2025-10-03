// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionStatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TeamScreen.Stats;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionStatsScreen : MonoBehaviour
{
  private const int MaxPlayers = 25;
  [SerializeField]
  private TMP_Dropdown statTypeDropdown;
  [SerializeField]
  private List<StatsSubScreen> statsScreens;
  private CompetitionType competitionType;

  private Dictionary<int, StatContainer> allPlayerStats { get; set; } = new Dictionary<int, StatContainer>();

  private void OnEnable() => this.PopulateStatDropdown();

  private void OnDisable() => this.statTypeDropdown.onValueChanged.RemoveAllListeners();

  public void OnSelectToggleTab()
  {
    switch (this.competitionType)
    {
      case CompetitionType.Leagues:
        global::UI.GetInstance().SetScreenId(78);
        break;
      case CompetitionType.DomesticCups:
        global::UI.GetInstance().SetScreenId(81);
        break;
      case CompetitionType.Continental:
        global::UI.GetInstance().SetScreenId(84);
        break;
      case CompetitionType.International:
        global::UI.GetInstance().SetScreenId(205);
        break;
    }
  }

  public void Populate(CompetitionType compType, Dictionary<int, StatContainer> players)
  {
    this.competitionType = compType;
    this.allPlayerStats = players;
    this.OnStatDropdownValueChanged(0);
  }

  private void PopulateStatDropdown()
  {
    this.statTypeDropdown.options.Clear();
    for (int index = 0; index < this.statsScreens.Count; ++index)
      this.statTypeDropdown.options.Add(new TMP_Dropdown.OptionData(this.statsScreens[index].StatType.GetTranslation()));
    this.statTypeDropdown.onValueChanged.RemoveAllListeners();
    this.statTypeDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnStatDropdownValueChanged));
    this.statTypeDropdown.value = 0;
    this.OnStatDropdownValueChanged(0);
    this.statTypeDropdown.RefreshShownValue();
  }

  private void OnStatDropdownValueChanged(int index)
  {
    this.ToggleStatType(this.statsScreens[index].StatType);
  }

  private void ToggleStatType(StatType stat)
  {
    for (int index = 0; index < this.statsScreens.Count; ++index)
    {
      StatsSubScreen statsScreen = this.statsScreens[index];
      statsScreen.gameObject.SetActive(stat == statsScreen.StatType);
      if (stat == statsScreen.StatType)
        statsScreen.Populate(this.GetTopPlayers(stat));
    }
  }

  private Dictionary<int, StatContainer> GetTopPlayers(StatType statType)
  {
    List<KeyValuePair<int, StatContainer>> keyValuePairList = new List<KeyValuePair<int, StatContainer>>();
    foreach (KeyValuePair<int, StatContainer> allPlayerStat in this.allPlayerStats)
    {
      if (allPlayerStat.Value.GetStat(statType) > 0)
        keyValuePairList.Add(new KeyValuePair<int, StatContainer>(allPlayerStat.Key, allPlayerStat.Value));
    }
    keyValuePairList.Sort((Comparison<KeyValuePair<int, StatContainer>>) ((a, b) =>
    {
      if ((double) b.Value.GetStatFloat(statType) > (double) a.Value.GetStatFloat(statType))
        return 1;
      return (double) b.Value.GetStatFloat(statType) < (double) a.Value.GetStatFloat(statType) ? -1 : 0;
    }));
    if (keyValuePairList.Count > 25)
      keyValuePairList.RemoveRange(25, keyValuePairList.Count - 25);
    return new Dictionary<int, StatContainer>((IEnumerable<KeyValuePair<int, StatContainer>>) keyValuePairList);
  }
}
