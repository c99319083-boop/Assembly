// Decompiled with JetBrains decompiler
// Type: InternationalExpectations
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalExpectations
{
  public static void SetExpectations(Competition comp)
  {
    List<int> sortedTeamRatings = InternationalExpectations.GetSortedTeamRatings();
    ExpectationPercentiles percentiles = new ExpectationPercentiles(0.05f, 0.1f, 0.15f, 0.4f, 0.55f);
    percentiles.SetPercentiles(sortedTeamRatings);
    InternationalExpectations.SetExpectationsForTeams(comp.ClubIDs, percentiles);
  }

  private static List<int> GetSortedTeamRatings()
  {
    Dictionary<CountryAssociationID, InternationalTeam> dictionary = Game.instance.g_InternationalTeam.OrderByDescending<KeyValuePair<CountryAssociationID, InternationalTeam>, int>((Func<KeyValuePair<CountryAssociationID, InternationalTeam>, int>) (x => x.Value.Rating)).ToDictionary<KeyValuePair<CountryAssociationID, InternationalTeam>, CountryAssociationID, InternationalTeam>((Func<KeyValuePair<CountryAssociationID, InternationalTeam>, CountryAssociationID>) (x => x.Key), (Func<KeyValuePair<CountryAssociationID, InternationalTeam>, InternationalTeam>) (x => x.Value));
    List<int> sortedTeamRatings = new List<int>();
    foreach (InternationalTeam internationalTeam in dictionary.Values)
      sortedTeamRatings.Add(internationalTeam.Rating);
    return sortedTeamRatings;
  }

  public static void SetInitialExpectations()
  {
    List<int> sortedTeamRatings = InternationalExpectations.GetSortedTeamRatings();
    ExpectationPercentiles percentiles = new ExpectationPercentiles(0.05f, 0.1f, 0.15f, 0.4f, 0.55f);
    percentiles.SetPercentiles(sortedTeamRatings);
    foreach (InternationalTeam team in Game.instance.g_InternationalTeam.Values)
      team.CurrentExpectation = InternationalExpectations.ExpectationsForTeam(team, percentiles);
  }

  private static InternationalTeam.CompetitionResult ExpectationsForTeam(
    InternationalTeam team,
    ExpectationPercentiles percentiles)
  {
    double rating = (double) team.Rating;
    if (rating >= percentiles.WinPercRating)
      return InternationalTeam.CompetitionResult.WIN;
    if (rating >= percentiles.FinalsPercRating)
      return InternationalTeam.CompetitionResult.FINAL;
    if (rating >= percentiles.SFPercRating)
      return InternationalTeam.CompetitionResult.SEMI;
    if (rating >= percentiles.QFPercRating)
      return InternationalTeam.CompetitionResult.QUARTER;
    return rating >= percentiles.R16PercRating ? InternationalTeam.CompetitionResult.R16 : InternationalTeam.CompetitionResult.GROUP;
  }

  private static void SetExpectationsForTeams(List<short> teams, ExpectationPercentiles percentiles)
  {
    for (int index = 0; index < teams.Count; ++index)
    {
      InternationalTeam team = Game.instance.g_InternationalTeam[(CountryAssociationID) teams[index]];
      team.CurrentExpectation = InternationalExpectations.ExpectationsForTeam(team, percentiles);
    }
  }

  public static InternationalTeam.CompetitionResult GetExpectationsForUserManager()
  {
    InternationalTeam.CompetitionResult expectationsForUserManager = InternationalExpectations.GetExpectationForUserRating();
    if (expectationsForUserManager == InternationalTeam.CompetitionResult.NONE)
      expectationsForUserManager = InternationalTeam.CompetitionResult.GROUP;
    return expectationsForUserManager;
  }

  private static InternationalTeam.CompetitionResult GetExpectationForUserRating()
  {
    int rating = (int) Game.instance.ManagerController.UserManager.Rating;
    Dictionary<InternationalTeam.CompetitionResult, byte[]> expectationManagerRatings = InternationalExpectationManValues.ExpectationManagerRatings;
    for (int index = 0; index < expectationManagerRatings.Count; ++index)
    {
      InternationalTeam.CompetitionResult key = (InternationalTeam.CompetitionResult) index;
      foreach (int num in expectationManagerRatings[key])
      {
        if (num == rating)
          return key;
      }
    }
    return InternationalTeam.CompetitionResult.GROUP;
  }
}
