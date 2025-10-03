// Decompiled with JetBrains decompiler
// Type: CustomFormationController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class CustomFormationController
{
  public static System.Action OnSoftSaveFormation;
  public static CustomFormationController Instance;
  public static FormationPosData[] CustomFormationSpaces = new FormationPosData[49]
  {
    new FormationPosData(0, 2),
    new FormationPosData(1, 2),
    new FormationPosData(2, 2),
    new FormationPosData(3, 2),
    new FormationPosData(4, 2),
    new FormationPosData(5, 2),
    new FormationPosData(6, 2),
    new FormationPosData(0, 3),
    new FormationPosData(1, 3),
    new FormationPosData(2, 3),
    new FormationPosData(3, 3),
    new FormationPosData(4, 3),
    new FormationPosData(5, 3),
    new FormationPosData(6, 3),
    new FormationPosData(0, 4),
    new FormationPosData(1, 4),
    new FormationPosData(2, 4),
    new FormationPosData(3, 4),
    new FormationPosData(4, 4),
    new FormationPosData(5, 4),
    new FormationPosData(6, 4),
    new FormationPosData(0, 5),
    new FormationPosData(1, 5),
    new FormationPosData(2, 5),
    new FormationPosData(3, 5),
    new FormationPosData(4, 5),
    new FormationPosData(5, 5),
    new FormationPosData(6, 5),
    new FormationPosData(0, 6),
    new FormationPosData(1, 6),
    new FormationPosData(2, 6),
    new FormationPosData(3, 6),
    new FormationPosData(4, 6),
    new FormationPosData(5, 6),
    new FormationPosData(6, 6),
    new FormationPosData(0, 7),
    new FormationPosData(1, 7),
    new FormationPosData(2, 7),
    new FormationPosData(3, 7),
    new FormationPosData(4, 7),
    new FormationPosData(5, 7),
    new FormationPosData(6, 7),
    new FormationPosData(0, 8),
    new FormationPosData(1, 8),
    new FormationPosData(2, 8),
    new FormationPosData(3, 8),
    new FormationPosData(4, 8),
    new FormationPosData(5, 8),
    new FormationPosData(6, 8)
  };
  public const int CustomFormationID1 = 29;
  public const int CustomFormationID2 = 30;
  public const int CustomFormationID3 = 31 /*0x1F*/;
  public const int CustomFormationIDSoftSave = 32 /*0x20*/;
  public static List<int> CustomFormationIDs = new List<int>()
  {
    29,
    30,
    31 /*0x1F*/
  };
  public const int MaxColumnCount = 5;
  public const int MaxWingCount = 3;
  public const int MinDefenceCount = 3;
  public const int MinMidfieldCount = 2;
  public const int MinForwardCount = 1;
  private int currLeftWingCount;
  private int currRightWingCount;
  private int currDefenceCount;
  internal int curDefenceCentral;
  private int currMidfieldCount;
  private int currForwardCount;
  public List<TacticsGridSpace> TacticSpaces = new List<TacticsGridSpace>();
  public ME.Data.FormationPosData[] CurrentFormation = new ME.Data.FormationPosData[11];
  public static bool SoftSavedFormation;
  public static bool NewSavedFormation;

  public static CustomFormationController GetInstance()
  {
    if (CustomFormationController.Instance == null)
      CustomFormationController.Instance = new CustomFormationController();
    return CustomFormationController.Instance;
  }

  public static void LoadSavedFormations()
  {
    foreach (KeyValuePair<int, CustomFormation> customFormation in Game.instance.ManagedClubProfile.CustomFormations)
      FormationData.Formations[customFormation.Key].PosData = ((IEnumerable<ME.Data.FormationPosData>) customFormation.Value.Formation).ToArray<ME.Data.FormationPosData>();
  }

  public void InitCurrentFormation()
  {
    int formationid = (int) TacticsController.GetInstance().GetTacticsReference().inst.formationid;
    ME.Data.FormationPosData[] posData = FormationData.Formations[formationid].PosData;
    CrashReportLogging.Log($"InitCurrentFormation - formationId = {formationid}");
    for (int index = 0; index < posData.Length; ++index)
    {
      int po1 = posData[index].pos[0];
      int po2 = posData[index].pos[1];
      this.CurrentFormation[index] = new ME.Data.FormationPosData(po1, po2);
    }
  }

  public int[] GetFormationPositionData()
  {
    int[] formationPositionData = new int[3];
    for (int index = 0; index < this.CurrentFormation.Length; ++index)
    {
      App.LogConsole($"CUSTOM FORMATION {this.CurrentFormation[index].pos[0].ToString()}|{this.CurrentFormation[index].pos[1].ToString()}");
      if (this.CurrentFormation[index].pos[1] > 5)
        ++formationPositionData[2];
      else if (this.CurrentFormation[index].pos[1] <= 2 && this.CurrentFormation[index].pos[1] > 0)
        ++formationPositionData[0];
      else if (this.CurrentFormation[index].pos[1] > 0)
        ++formationPositionData[1];
    }
    return formationPositionData;
  }

  public void SoftSaveCustomFormation()
  {
    if (!Game.instance.ManagedClubProfile.CustomFormations.ContainsKey(32 /*0x20*/))
      Game.instance.ManagedClubProfile.CustomFormations.Add(32 /*0x20*/, new CustomFormation());
    Game.instance.ManagedClubProfile.CustomFormations[32 /*0x20*/].Name = FormationData.Formations[(int) TacticsController.GetInstance().GetTacticsReference().inst.formationid].Name;
    ME.Data.FormationPosData[] posData = FormationData.Formations[32 /*0x20*/].PosData;
    for (int index = 0; index < this.CurrentFormation.Length; ++index)
    {
      int po1 = this.CurrentFormation[index].pos[0];
      int po2 = this.CurrentFormation[index].pos[1];
      Game.instance.ManagedClubProfile.CustomFormations[32 /*0x20*/].Formation[index].pos[0] = po1;
      Game.instance.ManagedClubProfile.CustomFormations[32 /*0x20*/].Formation[index].pos[1] = po2;
      posData[index].pos[0] = po1;
      posData[index].pos[1] = po2;
    }
    if (TacticsController.IsMatchTactics && TacticsController.GetInstance().ModifiedMatchTactics != null)
      TacticsController.GetInstance().ModifiedMatchTactics.inst.formationid = (byte) 32 /*0x20*/;
    else
      TacticsController.Instance.MainSceneTactics.inst.formationid = (byte) 32 /*0x20*/;
    Game.instance.ManagedClubProfile.CustomFormations[32 /*0x20*/].Instructions.copy(TacticsController.GetInstance().GetTacticsReference().inst);
    System.Action softSaveFormation = CustomFormationController.OnSoftSaveFormation;
    if (softSaveFormation != null)
      softSaveFormation();
    FormationHelperFactory.UpdateFormationHelperCustom((byte) 32 /*0x20*/);
  }

  private static void OutputCurrentFormation()
  {
    int num = 0;
    while (num < CustomFormationController.GetInstance().CurrentFormation.Length)
      ++num;
  }

  public void SetCurrentWingAndPositionCounts()
  {
    this.SetCurrentWingCount();
    this.SetCurrentPositionCount();
  }

  private void SetCurrentWingCount()
  {
    this.currLeftWingCount = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.AssignedGridSection == TacticsGridSpace.GridSection.Left));
    this.currRightWingCount = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.AssignedGridSection == TacticsGridSpace.GridSection.Right));
  }

  private void SetCurrentPositionCount()
  {
    this.currDefenceCount = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.AssignedPositionSection == TacticsGridSpace.PositionSection.Defence));
    this.curDefenceCentral = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.positionY == 2 && i.positionX > 0 && i.positionX < 6));
    this.currMidfieldCount = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.AssignedPositionSection == TacticsGridSpace.PositionSection.Midfielder));
    this.currForwardCount = this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.AssignedPositionSection == TacticsGridSpace.PositionSection.Forward));
  }

  public int GetColumnCount(int column)
  {
    return this.TacticSpaces.Count<TacticsGridSpace>((Func<TacticsGridSpace, bool>) (i => i.occupied && i.positionY == column));
  }

  public int GetWingCount(TacticsGridSpace.GridSection gridSection)
  {
    if (gridSection == TacticsGridSpace.GridSection.Left)
      return this.currLeftWingCount;
    return gridSection == TacticsGridSpace.GridSection.Right ? this.currRightWingCount : 0;
  }

  public int GetMinimumPositionCount(TacticsGridSpace.PositionSection positionSection)
  {
    int minimumPositionCount;
    switch (positionSection)
    {
      case TacticsGridSpace.PositionSection.Defence:
        minimumPositionCount = 3;
        break;
      case TacticsGridSpace.PositionSection.Midfielder:
        minimumPositionCount = 2;
        break;
      case TacticsGridSpace.PositionSection.Forward:
        minimumPositionCount = 1;
        break;
      default:
        minimumPositionCount = 0;
        break;
    }
    return minimumPositionCount;
  }

  public int GetPositionCount(TacticsGridSpace.PositionSection positionSection)
  {
    int positionCount;
    switch (positionSection)
    {
      case TacticsGridSpace.PositionSection.Defence:
        positionCount = this.currDefenceCount;
        break;
      case TacticsGridSpace.PositionSection.Midfielder:
        positionCount = this.currMidfieldCount;
        break;
      case TacticsGridSpace.PositionSection.Forward:
        positionCount = this.currForwardCount;
        break;
      default:
        positionCount = 0;
        break;
    }
    return positionCount;
  }

  public void UpdateCurrentFormation(int formationIndex, TacticsGridSpace tacticSpace)
  {
    this.CurrentFormation[formationIndex].pos[0] = tacticSpace.positionX;
    this.CurrentFormation[formationIndex].pos[1] = tacticSpace.positionY;
    this.SetCurrentWingCount();
    this.SetCurrentPositionCount();
    this.CheckFormationExists();
  }

  public void CheckFormationExists()
  {
    bool flag = false;
    for (int index1 = 0; index1 < FormationData.Formations.Count - 1; ++index1)
    {
      ME.Data.FormationPosData[] posData = FormationData.Formations[index1].PosData;
      if (posData.Length != 0)
      {
        for (int index2 = 0; index2 < posData.Length; ++index2)
        {
          for (int index3 = 0; index3 < 11; ++index3)
          {
            flag = ((IEnumerable<int>) posData[index2].pos).SequenceEqual<int>((IEnumerable<int>) this.CurrentFormation[index3].pos);
            if (flag)
              break;
          }
          if (!flag)
            break;
        }
        if (flag)
        {
          if (!TacticsController.IsMatchTactics)
          {
            Game.instance.ManagedClubProfile.CustomFormations.Remove(32 /*0x20*/);
            TacticsController.GetInstance().SetFormationID(index1);
            break;
          }
          TacticsScreen.Instance.OverrideUIFormationName(FormationData.Formations[index1].Name);
          break;
        }
      }
    }
    if (flag || TacticsController.IsMatchTactics)
      return;
    this.SoftSaveCustomFormation();
  }

  public void ShowDefenceCenterError()
  {
    Helpers.ShowToast($"{Translation.GetText("cust-tactics-defence").Replace("{x}", "2")} ({Translation.GetText("pos-Centre")})");
  }

  public void ShowPositionError(TacticsGridSpace.PositionSection positionSection)
  {
    switch (positionSection)
    {
      case TacticsGridSpace.PositionSection.Defence:
        Helpers.ShowToast(Translation.GetText("cust-tactics-defence").Replace("{x}", 3.ToString()));
        break;
      case TacticsGridSpace.PositionSection.Midfielder:
        Helpers.ShowToast(Translation.GetText("cust-tactics-midfield").Replace("{x}", 2.ToString()));
        break;
      case TacticsGridSpace.PositionSection.Forward:
        Helpers.ShowToast(Translation.GetText("cust-tactics-forward").Replace("{x}", 1.ToString()));
        break;
    }
  }

  public void ShowWingError(TacticsGridSpace.GridSection gridSection)
  {
    if (gridSection != TacticsGridSpace.GridSection.Left)
    {
      if (gridSection != TacticsGridSpace.GridSection.Right)
        return;
      Helpers.ShowToast(Translation.GetText("cust-tactics-players-right"));
    }
    else
      Helpers.ShowToast(Translation.GetText("cust-tactics-players-left"));
  }

  public static void ShowColumnError()
  {
    Helpers.ShowToast(Translation.GetText("cust-tactics-players-line"));
  }

  public enum CustomFormationError
  {
    LeftWing,
    RightWing,
    Column,
    Defence,
    Midfield,
    Forward,
  }
}
