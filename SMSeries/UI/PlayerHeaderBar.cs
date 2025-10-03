// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerHeaderBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Sorting;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class PlayerHeaderBar : MonoBehaviour
{
  public Action<PlayerSortType, bool> OnSort;
  [SerializeField]
  private List<PlayerHeaderBar.SortButton> buttons;
  [SerializeField]
  private bool hidePotential;
  private bool sortDescending;
  private PlayerSortType currentSortType;

  private void Awake()
  {
    for (int index1 = 0; index1 < this.buttons.Count; ++index1)
    {
      if (this.buttons[index1].sortType == PlayerSortType.Potential && this.hidePotential)
      {
        this.buttons[index1].button.gameObject.SetActive(false);
      }
      else
      {
        int index = index1;
        this.buttons[index].button.onClick.AddListener((UnityAction) (() => this.OnSortButtonClick(this.buttons[index].sortType)));
      }
    }
  }

  private void OnSortButtonClick(PlayerSortType sortType) => this.Sort(sortType);

  public void Sort(PlayerSortType sortType)
  {
    this.sortDescending = this.currentSortType != sortType ? !sortType.DefaultSortAscending() : !this.sortDescending;
    this.currentSortType = sortType;
    Action<PlayerSortType, bool> onSort = this.OnSort;
    if (onSort == null)
      return;
    onSort(sortType, this.sortDescending);
  }

  [Serializable]
  public class SortButton
  {
    [SerializeField]
    public Button button;
    [SerializeField]
    public PlayerSortType sortType;
  }
}
