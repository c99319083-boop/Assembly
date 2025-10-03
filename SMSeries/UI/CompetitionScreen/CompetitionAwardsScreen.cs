// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionAwardsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionAwardsScreen : MonoBehaviour
{
  [Header("Player")]
  [SerializeField]
  private PlayerAwardRow playerHelperRow;
  [SerializeField]
  private GameObject playerNoData;
  private Transform playerParent;
  private List<PlayerAwardRow> drawnPlayerRows = new List<PlayerAwardRow>();
  [Header("Manager")]
  [SerializeField]
  private ManagerAwardRow managerHelperRow;
  [SerializeField]
  private GameObject managerNoData;
  private Transform managerParent;
  private List<ManagerAwardRow> drawnManagerRows = new List<ManagerAwardRow>();
  private CountryAssociationID selectedAssociationID;
  private DateTime seasonStartDate;

  public void OnSelectToggleTab() => global::UI.GetInstance().SetScreenId(215);

  public void Populate(
    CountryAssociationID selectedAssociationID,
    List<PlayerAwardContainer> playerAwards,
    List<ManagerAwardContainer> managerAwards)
  {
    this.selectedAssociationID = selectedAssociationID;
    this.seasonStartDate = Game.instance.g_association[selectedAssociationID].GetSeasonStartDate();
    this.PopulatePlayers(playerAwards);
    this.PopulateManagers(managerAwards);
  }

  private void PopulatePlayers(List<PlayerAwardContainer> playerAwards)
  {
    this.playerParent = this.playerHelperRow.transform.parent;
    this.playerParent.DisableAllChildren();
    int validAwards = 0;
    if (playerAwards != null && this.selectedAssociationID != CountryAssociationID.NoAssociation)
    {
      for (int index = 0; index < playerAwards.Count; ++index)
      {
        if (playerAwards[index] != null)
        {
          this.PopulatePlayerRow(playerAwards[index], validAwards);
          ++validAwards;
        }
      }
    }
    this.playerNoData.SetActive(validAwards <= 0);
  }

  private void PopulatePlayerRow(PlayerAwardContainer playerAward, int validAwards)
  {
    PlayerAwardRow playerAwardRow;
    if (validAwards < this.drawnPlayerRows.Count)
    {
      playerAwardRow = this.drawnPlayerRows[validAwards];
    }
    else
    {
      playerAwardRow = UnityEngine.Object.Instantiate<PlayerAwardRow>(this.playerHelperRow, this.playerParent);
      this.drawnPlayerRows.Add(playerAwardRow);
    }
    playerAwardRow.Populate(playerAward, this.seasonStartDate);
  }

  private void PopulateManagers(List<ManagerAwardContainer> managerAwards)
  {
    this.managerParent = this.managerHelperRow.transform.parent;
    this.managerParent.DisableAllChildren();
    int validAwards = 0;
    if (managerAwards != null && this.selectedAssociationID != CountryAssociationID.NoAssociation)
    {
      for (int index = 0; index < managerAwards.Count; ++index)
      {
        if (managerAwards[index] != null)
        {
          this.PopulateManagerRow(managerAwards[index], validAwards);
          ++validAwards;
        }
      }
    }
    this.managerNoData.SetActive(validAwards <= 0);
  }

  private void PopulateManagerRow(ManagerAwardContainer managerAward, int validAwards)
  {
    ManagerAwardRow managerAwardRow;
    if (validAwards < this.drawnManagerRows.Count)
    {
      managerAwardRow = this.drawnManagerRows[validAwards];
    }
    else
    {
      managerAwardRow = UnityEngine.Object.Instantiate<ManagerAwardRow>(this.managerHelperRow, this.managerParent);
      this.drawnManagerRows.Add(managerAwardRow);
    }
    managerAwardRow.Populate(managerAward, this.seasonStartDate);
  }
}
