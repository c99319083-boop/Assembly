// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Sorting.PlayerSortInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.Sorting;

public class PlayerSortInfo
{
  public int Position { get; }

  public int SquadNo { get; }

  public string Country { get; }

  public string Name { get; }

  public string ClubName { get; }

  public int Rating { get; }

  public int Potential { get; }

  public int Age { get; }

  public int Value { get; }

  public int Wage { get; }

  public ePlayerSquadStatus SquadStatus { get; }

  public DateTime ContractLength { get; }

  public DateTime ContractExpiry { get; }

  public int TotalAppearances { get; }

  public int Goals { get; }

  public int Assists { get; }

  public int ManOfTheMatch { get; }

  public float AveragePerformance { get; }

  public int Yellows { get; }

  public int Reds { get; }

  public PlayerSortInfo(PlayerData PlayerData)
  {
    this.Position = PlayerData.FavouredPosition();
    this.SquadNo = (int) PlayerData.SquadNo;
    this.Country = PlayerData.CountryData().Name;
    this.Name = PlayerData.Surname;
    this.Rating = PlayerData.DisplayRating;
    this.Age = PlayerData.Age;
    this.Value = PlayerData.Value;
    this.SquadStatus = PlayerData.SquadStatus;
    int upper = PlayerData.ScoutsPotential.Upper;
    int num;
    switch (PlayerData.RatingState)
    {
      case PlayerRatingState.PEAK:
        num = -100;
        break;
      case PlayerRatingState.DECLINING:
        num = -200;
        break;
      default:
        num = 0;
        break;
    }
    this.Potential = upper + num;
    if (PlayerData.CareerStats != null)
    {
      StatContainer currentSeasonStats = PlayerData.CareerStats.CurrentSeasonStats;
      this.TotalAppearances = currentSeasonStats.TotalAppearances;
      this.Goals = currentSeasonStats.GetStat(StatType.Goal);
      this.Assists = currentSeasonStats.GetStat(StatType.Assist);
      this.ManOfTheMatch = currentSeasonStats.GetStat(StatType.ManOfTheMatch);
      this.AveragePerformance = currentSeasonStats.GetAveragePerformance();
      this.Yellows = currentSeasonStats.GetStat(StatType.Yellows);
      this.Reds = currentSeasonStats.GetStat(StatType.Reds);
    }
    if (PlayerData.IsFreeAgent)
    {
      this.ClubName = "";
      this.Wage = 0;
      this.ContractLength = Game.instance.CurrentDate;
      this.ContractExpiry = Game.instance.CurrentDate;
    }
    else
    {
      this.ClubName = PlayerData.ClubData.Name;
      this.Wage = PlayerData.Contract.Wage;
      this.ContractLength = PlayerData.Contract.ExpiryDate;
      this.ContractExpiry = PlayerData.Contract.ExpiryDate;
    }
  }

  public static void Sort<T>(PlayerSortType sortType, List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    switch (sortType)
    {
      case PlayerSortType.Position:
        PlayerSortInfo.SortPosition<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ShirtNumber:
        PlayerSortInfo.SortShirtNumber<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Nationality:
        PlayerSortInfo.SortNationality<T>(sortables, sortDescending);
        break;
      case PlayerSortType.PlayerName:
        PlayerSortInfo.SortPlayerName<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Rating:
        PlayerSortInfo.SortRating<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Info:
        SquadSortInfo.SortInfo<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Potential:
        PlayerSortInfo.SortPotential<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Age:
        PlayerSortInfo.SortAge<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Value:
        PlayerSortInfo.SortValue<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Fitness:
        SquadSortInfo.SortFitness<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Morale:
        SquadSortInfo.SortMorale<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Chemistry:
        SquadSortInfo.SortChemistry<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Wages:
        PlayerSortInfo.SortWage<T>(sortables, sortDescending);
        break;
      case PlayerSortType.SquadStatus:
        PlayerSortInfo.SortSquadStatus<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ContractLength:
        PlayerSortInfo.SortContractLength<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ContractExpiry:
        PlayerSortInfo.SortContractExpiry<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Appearances:
        PlayerSortInfo.SortAppearances<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Goals:
        PlayerSortInfo.SortGoals<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Assists:
        PlayerSortInfo.SortAssists<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ManOfTheMatch:
        PlayerSortInfo.SortManOfTheMatch<T>(sortables, sortDescending);
        break;
      case PlayerSortType.AveragePerformance:
        PlayerSortInfo.SortAveragePerformance<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Yellows:
        PlayerSortInfo.SortYellows<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Reds:
        PlayerSortInfo.SortReds<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ClubFrom:
        TransferSortInfo.SortClubFrom<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ClubTo:
        TransferSortInfo.SortClubTo<T>(sortables, sortDescending);
        break;
      case PlayerSortType.TransferFee:
        TransferSortInfo.SortFee<T>(sortables, sortDescending);
        break;
      case PlayerSortType.ClubName:
        PlayerSortInfo.SortClubName<T>(sortables, sortDescending);
        break;
      case PlayerSortType.Date:
        TransferSortInfo.SortDate<T>(sortables, sortDescending);
        break;
    }
  }

  public static void SortPosition<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Position.CompareTo(b.SortInfo.Position) : b.SortInfo.Position.CompareTo(a.SortInfo.Position)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortShirtNumber<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.SquadNo.CompareTo(b.SortInfo.SquadNo) : b.SortInfo.SquadNo.CompareTo(a.SortInfo.SquadNo)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortPlayerName<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Name.CompareTo(b.SortInfo.Name) : b.SortInfo.Name.CompareTo(a.SortInfo.Name)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortClubName<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.ClubName.CompareTo(b.SortInfo.ClubName) : b.SortInfo.ClubName.CompareTo(a.SortInfo.ClubName)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortNationality<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Country.CompareTo(b.SortInfo.Country) : b.SortInfo.Country.CompareTo(a.SortInfo.Country)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortRating<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Rating.CompareTo(b.SortInfo.Rating) : b.SortInfo.Rating.CompareTo(a.SortInfo.Rating)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortPotential<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Potential.CompareTo(b.SortInfo.Potential) : b.SortInfo.Potential.CompareTo(a.SortInfo.Potential)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortAge<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Age.CompareTo(b.SortInfo.Age) : b.SortInfo.Age.CompareTo(a.SortInfo.Age)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortValue<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Value.CompareTo(b.SortInfo.Value) : b.SortInfo.Value.CompareTo(a.SortInfo.Value)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortWage<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Wage.CompareTo(b.SortInfo.Wage) : b.SortInfo.Wage.CompareTo(a.SortInfo.Wage)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortSquadStatus<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.SquadStatus.CompareTo((object) b.SortInfo.SquadStatus) : b.SortInfo.SquadStatus.CompareTo((object) a.SortInfo.SquadStatus)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortContractLength<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.ContractLength.CompareTo(b.SortInfo.ContractLength) : b.SortInfo.ContractLength.CompareTo(a.SortInfo.ContractLength)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortContractExpiry<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.ContractExpiry.CompareTo(b.SortInfo.ContractExpiry) : b.SortInfo.ContractExpiry.CompareTo(a.SortInfo.ContractExpiry)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortAppearances<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.TotalAppearances.CompareTo(b.SortInfo.TotalAppearances) : b.SortInfo.TotalAppearances.CompareTo(a.SortInfo.TotalAppearances)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortGoals<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Goals.CompareTo(b.SortInfo.Goals) : b.SortInfo.Goals.CompareTo(a.SortInfo.Goals)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortAssists<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Assists.CompareTo(b.SortInfo.Assists) : b.SortInfo.Assists.CompareTo(a.SortInfo.Assists)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortAveragePerformance<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.AveragePerformance.CompareTo(b.SortInfo.AveragePerformance) : b.SortInfo.AveragePerformance.CompareTo(a.SortInfo.AveragePerformance)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortManOfTheMatch<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.ManOfTheMatch.CompareTo(b.SortInfo.ManOfTheMatch) : b.SortInfo.ManOfTheMatch.CompareTo(a.SortInfo.ManOfTheMatch)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortYellows<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Yellows.CompareTo(b.SortInfo.Yellows) : b.SortInfo.Yellows.CompareTo(a.SortInfo.Yellows)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  public static void SortReds<T>(List<T> sortables, bool sortDescending) where T : ISortablePlayer
  {
    sortables.Sort((Comparison<T>) ((a, b) => !sortDescending ? a.SortInfo.Reds.CompareTo(b.SortInfo.Reds) : b.SortInfo.Reds.CompareTo(a.SortInfo.Reds)));
    PlayerSortInfo.SortRows<T>(sortables);
  }

  protected static void SortRows<T>(List<T> playerRows) where T : ISortablePlayer
  {
    for (int index = 0; index < playerRows.Count; ++index)
      playerRows[index].transform.SetSiblingIndex(index);
  }
}
