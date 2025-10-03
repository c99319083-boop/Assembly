// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.TraitsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class TraitsScreen : MonoBehaviour
{
  [Header("Manager")]
  [SerializeField]
  private ManagerTraitsInfoPanel managerInfoPanel;
  [Header("Confidence")]
  [SerializeField]
  private ConfidencePanel boardConfidencePanel;
  [Header("Skill Trees")]
  [SerializeField]
  private SkillTree trainingSkillTree;
  [SerializeField]
  private SkillTree transfersSkillTree;
  [SerializeField]
  private SkillTree squadSkillTree;
  [SerializeField]
  private TraitPreviewPanel previewPanel;

  private void Awake()
  {
    EventManager.Instance.Subscribe<OnMangerTraitPurchasedEvent>(new Action<OnMangerTraitPurchasedEvent>(this.OnMangerTraitPurchased));
    this.trainingSkillTree.OnCellSelected += new Action<ManagerTraitData, int>(this.OnCellSelected);
    this.transfersSkillTree.OnCellSelected += new Action<ManagerTraitData, int>(this.OnCellSelected);
    this.squadSkillTree.OnCellSelected += new Action<ManagerTraitData, int>(this.OnCellSelected);
    this.PopulateSkillTrees();
  }

  private void OnDestroy()
  {
    EventManager.Instance.Unsubscribe<OnMangerTraitPurchasedEvent>(new Action<OnMangerTraitPurchasedEvent>(this.OnMangerTraitPurchased));
  }

  private void OnEnable()
  {
    this.managerInfoPanel.Populate();
    this.PopulateBoardConfidence();
    this.PopulateSkillTrees();
  }

  private void PopulateBoardConfidence()
  {
    this.boardConfidencePanel.PopulateBoardConfidence(Game.instance.ManagedClubProfile.CurrentClubConfidence);
  }

  private void OnMangerTraitPurchased(OnMangerTraitPurchasedEvent eventArgs)
  {
    this.managerInfoPanel.Populate();
    this.PopulateSkillTrees();
  }

  private void PopulateSkillTrees()
  {
    ManagerTraitDataCollection traitData = ManagerTraitsController.Instance.TraitData;
    this.trainingSkillTree.Populate(traitData.TraitDatas);
    this.transfersSkillTree.Populate(traitData.TraitDatas);
    this.squadSkillTree.Populate(traitData.TraitDatas);
  }

  private void OnCellSelected(ManagerTraitData trait, int level)
  {
    this.previewPanel.Populate(trait, level);
  }
}
