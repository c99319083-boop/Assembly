// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Transfers.LoanToBuyModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.Transfers;

public class LoanToBuyModal : MonoBehaviour
{
  [SerializeField]
  private LoanToBuyRow helperRow;

  private void Awake()
  {
    this.PopulateLoanToBuyBids(Game.CurrentUserClub.LoanToBuyDeadlineManager.GetBids());
  }

  private void OnEnable()
  {
    LoanToBuyRow.OnDealConcluded += new System.Action(this.OnDealConcluded);
    ManagedClub.OnPlayerAdded += new Action<PlayerData>(this.OnPlayerSigned);
  }

  private void OnDisable()
  {
    LoanToBuyRow.OnDealConcluded -= new System.Action(this.OnDealConcluded);
    ManagedClub.OnPlayerAdded -= new Action<PlayerData>(this.OnPlayerSigned);
  }

  private void PopulateLoanToBuyBids(List<LoanReturn> loanBids)
  {
    for (int index = 0; index < loanBids.Count; ++index)
    {
      LoanReturn loanBid = loanBids[index];
      UnityEngine.Object.Instantiate<LoanToBuyRow>(this.helperRow, this.helperRow.transform.parent).Populate(loanBid);
    }
    this.helperRow.gameObject.SetActive(false);
  }

  private void OnDealConcluded()
  {
    if (Game.CurrentUserClub.LoanToBuyDeadlineManager.GetBids().Count != 0)
      return;
    ModalController.Instance().CloseModal();
  }

  private void OnPlayerSigned(PlayerData playerData)
  {
    foreach (Transform transform in this.helperRow.transform.parent)
    {
      LoanToBuyRow component = transform.GetComponent<LoanToBuyRow>();
      if (!((UnityEngine.Object) component == (UnityEngine.Object) this.helperRow) && component.PlayerId == playerData.Id)
        transform.gameObject.SetActive(false);
    }
  }
}
