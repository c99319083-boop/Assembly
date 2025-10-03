// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CreateClub.InvestorModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.CreateClub;

public class InvestorModal : MonoBehaviour
{
  [SerializeField]
  private List<InvestorPanel> investorPanels = new List<InvestorPanel>();
  [SerializeField]
  private Button confirmButton;
  private List<InvestorObjective> objectives = new List<InvestorObjective>();
  private int selectedInvestorId;

  private void Awake()
  {
    this.objectives = InvestorObjective.GenerateObjectives();
    this.PopulateObjectives();
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmObjective));
    AnalyticsController.LogEvent("investorObjective");
  }

  private void OnEnable()
  {
    InvestorPanel.OnInvestorSelected += new Action<int>(this.OnInvestorSelected);
  }

  private void OnDisable()
  {
    InvestorPanel.OnInvestorSelected -= new Action<int>(this.OnInvestorSelected);
  }

  private void PopulateObjectives()
  {
    for (int index = 0; index < this.investorPanels.Count; ++index)
      this.investorPanels[index].Populate(this.objectives[index], index);
  }

  private void OnInvestorSelected(int investorId)
  {
    this.selectedInvestorId = investorId;
    this.confirmButton.interactable = true;
  }

  private void OnClickConfirmObjective()
  {
    if (this.selectedInvestorId <= -1)
      return;
    Game.instance.ManagedClubProfile.SetInvestorObjective(this.objectives[this.selectedInvestorId]);
    this.objectives[this.selectedInvestorId].PayInitialInvestment();
    AnalyticsController.LogEvent("investorSelect", "investor", this.objectives[this.selectedInvestorId].InvestorName);
    ModalController.Instance().CloseModal();
  }
}
