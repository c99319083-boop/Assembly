// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Tactics.RolesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Tactics;

public class RolesScreen : InstructionsScreen
{
  [Header("Rows")]
  [SerializeField]
  private RolesRow captainDropdown;
  [SerializeField]
  private RolesRow penaltyDropdown;
  [SerializeField]
  private RolesRow freeKickLeftDropdown;
  [SerializeField]
  private RolesRow freeKickRightDropdown;
  [SerializeField]
  private RolesRow cornerLeftDropdown;
  [SerializeField]
  private RolesRow cornerRightDropdown;
  private List<PlayerData> allPlayers = new List<PlayerData>();
  public bool IsMatch;
  public bool NeedsRefresh;
  private bool IsPopulated;

  public static void SetRolesScreenNeedsRefresh()
  {
    RolesScreen objectOfType = Object.FindObjectOfType<RolesScreen>(true);
    if (!objectOfType.gameObject.activeInHierarchy)
      objectOfType.NeedsRefresh = true;
    else
      objectOfType.RefreshDropdownsInMatch();
  }

  private void OnEnable()
  {
    if (TacticsController.IsMatchTactics)
    {
      if (this.NeedsRefresh)
      {
        this.captainDropdown.Clear();
        this.penaltyDropdown.Clear();
        this.freeKickLeftDropdown.Clear();
        this.freeKickRightDropdown.Clear();
        this.cornerLeftDropdown.Clear();
        this.cornerRightDropdown.Clear();
        this.IsPopulated = false;
      }
      if (this.IsPopulated)
        return;
      this.GetFirstTeamLineUp();
      this.PopulateDropdowns();
      this.PopulatePitch();
      this.IsPopulated = true;
    }
    else
    {
      this.captainDropdown.Clear();
      this.penaltyDropdown.Clear();
      this.freeKickLeftDropdown.Clear();
      this.freeKickRightDropdown.Clear();
      this.cornerLeftDropdown.Clear();
      this.cornerRightDropdown.Clear();
      this.GetFirstTeamLineUp();
      this.PopulateDropdowns();
      this.PopulatePitch();
    }
  }

  public void RefreshDropdownsInMatch()
  {
    this.captainDropdown.Clear();
    this.penaltyDropdown.Clear();
    this.freeKickLeftDropdown.Clear();
    this.freeKickRightDropdown.Clear();
    this.cornerLeftDropdown.Clear();
    this.cornerRightDropdown.Clear();
    this.GetFirstTeamLineUp();
    this.PopulateDropdowns();
    this.PopulatePitch();
    this.IsPopulated = true;
  }

  public void GetFirstTeamLineUp()
  {
    this.allPlayers = new List<PlayerData>();
    if (!TacticsController.IsMatchTactics)
    {
      int[] lineUp = TacticsController.GetInstance().GetPlayerIDTactics().lineUp;
      for (int index = 0; index < 11; ++index)
        this.allPlayers.Add(Game.playerData(lineUp[index]));
    }
    else
    {
      int[] lineUp = TacticsController.GetInstance().MatchPlayerIdTactics.lineUp;
      for (int index = 0; index < lineUp.Length; ++index)
      {
        TacticsPlayer tacticsPlayerById = TacticsController.GetInstance().GetTacticsPlayerByID(lineUp[index]);
        if (!tacticsPlayerById.SubbedOff && !tacticsPlayerById.SentOff && tacticsPlayerById.TacticsArea != TacticsController.TacticsUsage.SUB)
          this.allPlayers.Add(Game.playerData(lineUp[index]));
      }
    }
  }

  private void PopulateDropdowns()
  {
    if (TacticsController.IsMatchTactics)
    {
      cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
      this.PopulateDropdown(this.captainDropdown, (int) inst.captain.value);
      this.PopulateDropdown(this.penaltyDropdown, this.GetIndexByID(inst.penaltytakerid));
      this.PopulateDropdown(this.freeKickLeftDropdown, this.GetIndexByID(inst.deadballtakerleftid));
      this.PopulateDropdown(this.freeKickRightDropdown, this.GetIndexByID(inst.deadballtakerrightid));
      this.PopulateDropdown(this.cornerLeftDropdown, this.GetIndexByID(inst.cornertakerleftid));
      this.PopulateDropdown(this.cornerRightDropdown, this.GetIndexByID(inst.cornertakerrightid));
    }
    else
    {
      cTactics.Instructions inst = TacticsController.GetInstance().GetTacticsReference().inst;
      this.PopulateDropdown(this.captainDropdown, (int) inst.captain.value);
      this.PopulateDropdown(this.penaltyDropdown, (int) inst.penaltytaker.value);
      this.PopulateDropdown(this.freeKickLeftDropdown, (int) inst.deadballtakerleft.value);
      this.PopulateDropdown(this.freeKickRightDropdown, (int) inst.deadballtakerright.value);
      this.PopulateDropdown(this.cornerLeftDropdown, (int) inst.cornertakerleft.value);
      this.PopulateDropdown(this.cornerRightDropdown, (int) inst.cornertakerright.value);
    }
  }

  private int GetIndexByID(int id)
  {
    for (int index = 0; index < this.allPlayers.Count; ++index)
    {
      if (this.allPlayers[index].Id == id)
        return index;
    }
    return 0;
  }

  private void PopulateDropdown(RolesRow row, int startingIndex)
  {
    row.Populate(this.allPlayers, startingIndex);
  }
}
