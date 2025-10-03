// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.RecordsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class RecordsScreen : MonoBehaviour
{
  [SerializeField]
  private ManagerRecordPanel managerRecordPanel;

  private void OnEnable() => this.PopulateManagerRecords();

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(54);

  private void PopulateManagerRecords()
  {
    SeasonHistory currentSeasonHistory = Game.instance.ManagedClubProfile.GetCurrentSeasonHistory();
    ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
    this.managerRecordPanel.Populate(currentSeasonHistory, managerBadge.GetTranslation(), managerBadge.GetSprite());
  }
}
