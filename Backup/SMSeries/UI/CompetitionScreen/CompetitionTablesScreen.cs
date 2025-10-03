// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionTablesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Tables;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionTablesScreen : MonoBehaviour
{
  [SerializeField]
  private TMP_Dropdown tableTypeDropdown;
  [SerializeField]
  private List<CompetitionTablesSubScreen> tableScreens;
  private ChosenLeague chosenLeague;

  private void OnEnable() => this.PopulateTableTypeDropdown();

  public void OnDisable() => this.RemoveListeners();

  public void RemoveListeners() => this.tableTypeDropdown.onValueChanged.RemoveAllListeners();

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(77);

  public void Populate(ChosenLeague chosenLeague)
  {
    this.chosenLeague = chosenLeague;
    this.OnTableTypeDropdownValueChanged(0);
  }

  private void PopulateTableTypeDropdown()
  {
    this.tableTypeDropdown.options.Clear();
    for (int index = 0; index < this.tableScreens.Count; ++index)
      this.tableTypeDropdown.options.Add(new TMP_Dropdown.OptionData(this.tableScreens[index].TableViewType.GetTranslation()));
    this.tableTypeDropdown.onValueChanged.RemoveAllListeners();
    this.tableTypeDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnTableTypeDropdownValueChanged));
    this.tableTypeDropdown.value = 0;
    this.OnTableTypeDropdownValueChanged(0);
    this.tableTypeDropdown.RefreshShownValue();
  }

  private void OnTableTypeDropdownValueChanged(int index)
  {
    this.ToggleTableType(this.tableScreens[index].TableViewType);
  }

  private void ToggleTableType(CompetitionTablesSubScreen.TableType tableType)
  {
    for (int index = 0; index < this.tableScreens.Count; ++index)
    {
      CompetitionTablesSubScreen tableScreen = this.tableScreens[index];
      tableScreen.gameObject.SetActive(tableType == tableScreen.TableViewType);
      if (tableType == tableScreen.TableViewType)
        tableScreen.Populate(this.chosenLeague);
    }
  }
}
