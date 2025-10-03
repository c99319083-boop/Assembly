// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.WorldNews.TransfersScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.TransfersScreen.World;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.WorldNews;

public class TransfersScreen : MonoBehaviour
{
  private const int MaxTransfersDisplayed = 20;
  [SerializeField]
  private Transform listParent;
  [SerializeField]
  private GameObject noData;
  private List<Transfer> transferStats;

  private void Awake()
  {
    this.transferStats = new TransferSearch().TopPaidTransfers(20);
    this.PopulateTopTransfersPanel(this.transferStats);
  }

  private void PopulateTopTransfersPanel(List<Transfer> transfers)
  {
    if (transfers.Count > 0)
    {
      for (int index = 0; index <= 20; ++index)
      {
        Transform child = this.listParent.GetChild(index);
        child.gameObject.SetActive(index < transfers.Count);
        WorldTransferRow component;
        if (index < transfers.Count && child.TryGetComponent<WorldTransferRow>(out component))
          component.Populate(transfers[index]);
      }
    }
    this.noData.SetActive(transfers.Count <= 0);
  }
}
