// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TransfersScreen.AdvancedSearch.PositionModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TransfersScreen.AdvancedSearch;

public class PositionModal : MonoBehaviour
{
  public Action<List<int>> OnPositionsSelected;
  [SerializeField]
  private List<PositionToggle> positionToggles;
  [SerializeField]
  private Button confirmButton;
  private List<int> selectedPositions = new List<int>();

  private void OnEnable()
  {
    PositionToggle.OnPositionToggled += new Action<global::PlayerPosition, bool>(this.OnPositionToggled);
  }

  private void OnDisable()
  {
    PositionToggle.OnPositionToggled -= new Action<global::PlayerPosition, bool>(this.OnPositionToggled);
  }

  public void Populate(List<int> previouslySelectedPositions = null)
  {
    this.selectedPositions = previouslySelectedPositions;
    for (int index = 0; index < this.positionToggles.Count; ++index)
      this.positionToggles[index].Populate(previouslySelectedPositions);
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirm));
  }

  private void OnPositionToggled(global::PlayerPosition position, bool enable)
  {
    if (enable)
      this.AddPosition(position);
    else
      this.RemovePosition(position);
  }

  private void AddPosition(global::PlayerPosition playerPos)
  {
    switch (playerPos)
    {
      case global::PlayerPosition.GK:
        this.selectedPositions.Clear();
        break;
      case global::PlayerPosition.Any:
        this.selectedPositions.Clear();
        return;
    }
    if (this.selectedPositions.Contains((int) playerPos))
      return;
    this.selectedPositions.Add((int) playerPos);
  }

  private void RemovePosition(global::PlayerPosition playerPos)
  {
    this.selectedPositions.Remove((int) playerPos);
  }

  private void OnClickConfirm()
  {
    Action<List<int>> positionsSelected = this.OnPositionsSelected;
    if (positionsSelected != null)
      positionsSelected(this.selectedPositions);
    ModalController.Instance().CloseModal();
  }
}
