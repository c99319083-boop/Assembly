// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.TransfersButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TransfersScreen.World;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class TransfersButton : PanelButton
{
  [SerializeField]
  private List<WorldTransferOverviewRow> transferRows;
  [SerializeField]
  private GameObject noDataRow;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.PopulateTransfers();

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(71);

  private void PopulateTransfers()
  {
    List<Transfer> transferList = new TransferSearch().PaidTransfers();
    for (int index = 0; index < this.transferRows.Count; ++index)
    {
      if (index < transferList.Count)
        this.transferRows[index].Populate(transferList[index]);
      this.transferRows[index].gameObject.SetActive(index < transferList.Count);
    }
    this.noDataRow.SetActive(transferList.Count <= 0);
  }
}
