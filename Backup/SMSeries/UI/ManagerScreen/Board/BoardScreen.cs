// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Board.BoardScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CreateClub;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Board;

public class BoardScreen : MonoBehaviour
{
  [SerializeField]
  private GameObject clubPanel;
  [SerializeField]
  private GameObject createClubPanel;
  [Header("Confidence")]
  [SerializeField]
  private ConfidencePanel boardConfidencePanel;
  [SerializeField]
  private ConfidencePanel fanConfidencePanel;
  [Header("Objectives")]
  [SerializeField]
  private ObjectiveRow helperRow;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private GameObject debugGenerateNewObjectives;
  [Header("Investor")]
  [SerializeField]
  private InvestorPanel investorPanel;
  [SerializeField]
  private GameObject investorSelectPanel;
  private Transform parent;
  private List<ClubObjectivesData> clubObjectives;
  private bool clearPrevObjectives;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable()
  {
    ManagedClubProfile.OnInvestorObjectiveSet += new Action<InvestorObjective>(this.OnInvestorObjectiveSet);
    ManagedClubProfile managedClubProfile = Game.instance.ManagedClubProfile;
    managedClubProfile.UpdateCurrentObjectiveProgress();
    this.PopulateConfidence(managedClubProfile);
    this.PopulateInvestor();
    if (this.clubObjectives != null)
      this.PopulateObjectives(this.clubObjectives);
    else
      this.PopulateObjectives(managedClubProfile.ObjectivesList.ClubObjectives);
  }

  private void OnDisable()
  {
    ManagedClubProfile.OnInvestorObjectiveSet -= new Action<InvestorObjective>(this.OnInvestorObjectiveSet);
  }

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(53);

  public void SetData(List<ClubObjectivesData> objectives, bool clearPrevObjectives)
  {
    this.clubObjectives = objectives;
    this.clearPrevObjectives = clearPrevObjectives;
  }

  private void PopulateObjectives(List<ClubObjectivesData> objectives)
  {
    if (this.clearPrevObjectives)
      this.parent.DestroyAllChildren((UnityEngine.Object) this.helperRow.transform, (UnityEngine.Object) this.noData.transform);
    else
      this.RemoveOldObjectives();
    foreach (ClubObjectivesData objective in objectives)
      this.PopulateObjective(objective);
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(objectives.Count == 0);
  }

  private void OnInvestorObjectiveSet(InvestorObjective investorObjective)
  {
    this.PopulateInvestor();
  }

  private void PopulateConfidence(ManagedClubProfile managedClubProfile)
  {
    this.boardConfidencePanel.PopulateBoardConfidence(managedClubProfile.CurrentClubConfidence);
    this.fanConfidencePanel.PopulateFanConfidence(managedClubProfile.CurrentClubConfidence);
  }

  private void PopulateObjective(ClubObjectivesData objectiveData)
  {
    string n = $"{objectiveData.SubType}-{objectiveData.Length}-{objectiveData.StartSeasonID} - {objectiveData.EndSeasonID}";
    Transform transform = this.parent.Find(n);
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
    {
      ObjectiveRow objectiveRow = UnityEngine.Object.Instantiate<ObjectiveRow>(this.helperRow, this.parent);
      objectiveRow.Populate(objectiveData);
      objectiveRow.name = n;
    }
    else
      transform.GetComponent<ObjectiveRow>().Populate(objectiveData);
  }

  private void RemoveOldObjectives()
  {
    for (int index = this.parent.childCount - 1; index >= 0; --index)
    {
      Transform child = this.parent.GetChild(index);
      List<ClubObjectivesData> clubObjectives = Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives;
      ObjectiveRow component;
      if ((UnityEngine.Object) child != (UnityEngine.Object) this.helperRow && (UnityEngine.Object) child != (UnityEngine.Object) this.noData && child.TryGetComponent<ObjectiveRow>(out component) && component.ClubObjectiveData != null && !clubObjectives.Contains(component.ClubObjectiveData))
      {
        child.parent = (Transform) null;
        UnityEngine.Object.Destroy((UnityEngine.Object) child.gameObject);
      }
    }
  }

  private void PopulateInvestor()
  {
    bool flag = Game.instance.ManagedClubProfile.UseNormalObjectives();
    this.createClubPanel.SetActive(!flag);
    this.clubPanel.SetActive(flag);
    if (flag)
      return;
    bool hasInvestor = Game.instance.ManagedClubProfile.HasInvestor;
    if (hasInvestor)
      this.investorPanel.PopulateUserInvestor(Game.instance.ManagedClubProfile.CurInvestorObjective);
    this.investorPanel.gameObject.SetActive(hasInvestor);
    this.investorSelectPanel.SetActive(!hasInvestor);
  }
}
