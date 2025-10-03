// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Sorting.SquadSortInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.Sorting;

public class SquadSortInfo : PlayerSortInfo
{
  public string Info { get; }

  public int Fitness { get; }

  public int Morale { get; }

  public int Chemistry { get; }

  public SquadSortInfo(PlayerData PlayerData)
    : base(PlayerData)
  {
    this.Info = Player.GetPlayerInfoString(PlayerData, PlayerData.ClubId);
    this.Fitness = (int) PlayerData.Fitness;
    this.Morale = (int) PlayerData.Morale;
    this.Chemistry = PlayerData.StatusInfo != null ? PlayerData.TeamCohesion.Total : 0;
  }

  public static void SortInfo<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      SquadSortInfo sortInfo1 = (SquadSortInfo) a.SortInfo;
      SquadSortInfo sortInfo2 = (SquadSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo1.Info.CompareTo(sortInfo2.Info) : sortInfo2.Info.CompareTo(sortInfo1.Info);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortFitness<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      SquadSortInfo sortInfo1 = (SquadSortInfo) a.SortInfo;
      SquadSortInfo sortInfo2 = (SquadSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo1.Fitness.CompareTo(sortInfo2.Fitness) : sortInfo2.Fitness.CompareTo(sortInfo1.Fitness);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortMorale<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      SquadSortInfo sortInfo1 = (SquadSortInfo) a.SortInfo;
      SquadSortInfo sortInfo2 = (SquadSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo1.Morale.CompareTo(sortInfo2.Morale) : sortInfo2.Morale.CompareTo(sortInfo1.Morale);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortChemistry<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) =>
    {
      SquadSortInfo sortInfo1 = (SquadSortInfo) a.SortInfo;
      SquadSortInfo sortInfo2 = (SquadSortInfo) b.SortInfo;
      return !sortDescending ? sortInfo1.Chemistry.CompareTo(sortInfo2.Chemistry) : sortInfo2.Chemistry.CompareTo(sortInfo1.Chemistry);
    }));
    PlayerSortInfo.SortRows<T>(sortables);
  }
}
