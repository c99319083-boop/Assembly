// Decompiled with JetBrains decompiler
// Type: SquadReportData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SquadReportData
{
  private List<CoachReportDataEntry> coachReportData;

  public short TeamID { get; }

  public PlayerSquad PlayerSquad { get; }

  public GameMode GameMode { get; }

  public List<PlayerData> Squad { get; set; } = new List<PlayerData>();

  public int FirstTeamPlayerCount { get; set; }

  public int FirstTeamOldPlayerCount { get; set; }

  public int FirstTeamYoungPlayerCount { get; set; }

  public int ReservePlayerCount { get; set; }

  public int OldReservePlayerCount { get; set; }

  public int PeakReservePlayerCount { get; set; }

  public List<int> RatingsGK { get; set; } = new List<int>();

  public List<int> RatingsFB { get; set; } = new List<int>();

  public List<int> RatingsCB { get; set; } = new List<int>();

  public List<int> RatingsM { get; set; } = new List<int>();

  public List<int> RatingsF { get; set; } = new List<int>();

  public int TotalAge { get; set; }

  public int TotalRating { get; set; }

  public long TotalValue { get; set; }

  public int ComparisonRatingFactor => this.PlayerSquad.Top15AverageDisplayRating;

  public List<CoachReportDataEntry> CoachReportData
  {
    get
    {
      if (this.coachReportData == null)
        this.coachReportData = this.GetCoachReportData();
      return this.coachReportData;
    }
  }

  public List<PlayerData> InjuredPlayers
  {
    get
    {
      List<PlayerData> injuredPlayers = new List<PlayerData>();
      for (int index = 0; index < this.Squad.Count; ++index)
      {
        if (this.Squad[index].IsInjured)
          injuredPlayers.Add(this.Squad[index]);
      }
      return injuredPlayers;
    }
  }

  public List<PlayerData> SuspendedPlayers
  {
    get
    {
      NextFixtureInfo nextFix = FixtureListHelpers.GetNextFixtureForTeam(this.TeamID, this.GameMode);
      if (nextFix != null)
        return this.Squad.Where<PlayerData>((Func<PlayerData, bool>) (x => x.IsSuspended(x.AssociationID, nextFix.fixture.competitiontype, nextFix.fixture.CompetitionID))).ToList<PlayerData>();
      return this.GameMode == GameMode.Club ? this.Squad.Where<PlayerData>((Func<PlayerData, bool>) (x => x.IsSuspended(x.AssociationID, eCompetitionType.League, (CompetitionID) Game.clubData(Game.instance.CurrentManagedClubId).LeagueID))).ToList<PlayerData>() : new List<PlayerData>();
    }
  }

  public List<PlayerData> ContractPlayers
  {
    get
    {
      List<PlayerData> contractPlayers = new List<PlayerData>();
      for (int index = 0; index < this.Squad.Count; ++index)
      {
        if (this.Squad[index].Contract.RemainingDays <= 365.0)
          contractPlayers.Add(this.Squad[index]);
      }
      return contractPlayers;
    }
  }

  public List<PlayerData> ConcernedPlayers
  {
    get
    {
      List<PlayerData> concernedPlayers = new List<PlayerData>();
      for (int index = 0; index < this.Squad.Count; ++index)
      {
        if (this.Squad[index].HasConcern)
          concernedPlayers.Add(this.Squad[index]);
      }
      return concernedPlayers;
    }
  }

  public List<PlayerData> ImprovedPlayers
  {
    get
    {
      List<PlayerData> improvedPlayers = new List<PlayerData>();
      for (int index = 0; index < this.Squad.Count; ++index)
      {
        if (this.Squad[index].HasPlayerRatingIncreasedRecently)
          improvedPlayers.Add(this.Squad[index]);
      }
      return improvedPlayers;
    }
  }

  public List<PlayerData> YoungPlayerPotential
  {
    get
    {
      List<PlayerData> youngPlayerPotential = new List<PlayerData>();
      for (int index = 0; index < this.Squad.Count; ++index)
      {
        if (this.Squad[index].Age <= 22 && this.Squad[index].RatingState == PlayerRatingState.INCREASING)
          youngPlayerPotential.Add(this.Squad[index]);
      }
      return youngPlayerPotential;
    }
  }

  public SquadReportData(Club clubData)
  {
    this.TeamID = clubData.ID;
    this.PlayerSquad = clubData.squad;
    this.GameMode = GameMode.Club;
    this.Squad = new List<PlayerData>(clubData.squad.Count);
    this.Squad.AddRange<PlayerData>((ReadOnlyList<PlayerData>) clubData.squad.Players);
    foreach (PlayerData playerData in this.Squad)
    {
      this.AddToAgeCounts(playerData);
      this.AddToPositionCounts(playerData);
      if (playerData.GetFirstTeam())
        this.TotalRating += playerData.DisplayRating;
    }
    this.TotalValue = this.GetTotalSquadValue(this.Squad);
  }

  public SquadReportData(InternationalTeam internationalTeam)
  {
    this.TeamID = (short) internationalTeam.AssociationID;
    this.PlayerSquad = internationalTeam.Squad;
    this.GameMode = GameMode.International;
    this.Squad = new List<PlayerData>(internationalTeam.Squad.Count);
    this.Squad.AddRange<PlayerData>((ReadOnlyList<PlayerData>) internationalTeam.Squad.Players);
    foreach (PlayerData playerData in this.Squad)
    {
      this.AddToAgeCounts(playerData, true);
      this.AddToPositionCounts(playerData);
      this.TotalRating += playerData.DisplayRating;
    }
    this.TotalValue = this.GetTotalSquadValue(this.Squad, true);
  }

  private void AddToAgeCounts(PlayerData playerData, bool isInternationalTeam = false)
  {
    int age = playerData.Age;
    if (isInternationalTeam || playerData.GetFirstTeam())
    {
      if (age <= 30)
      {
        if (age <= 23)
          ++this.FirstTeamYoungPlayerCount;
      }
      else
        ++this.FirstTeamOldPlayerCount;
      ++this.FirstTeamPlayerCount;
      this.TotalAge += age;
    }
    else
    {
      if (age <= 30)
      {
        if (age > 25)
          ++this.PeakReservePlayerCount;
      }
      else
        ++this.OldReservePlayerCount;
      ++this.ReservePlayerCount;
    }
  }

  private void AddToPositionCounts(PlayerData playerData)
  {
    switch (playerData.FavouredPosition())
    {
      case 1:
        this.RatingsGK.Add(playerData.DisplayRating);
        break;
      case 2:
      case 8:
      case 16 /*0x10*/:
      case 64 /*0x40*/:
        this.RatingsFB.Add(playerData.DisplayRating);
        break;
      case 4:
        this.RatingsCB.Add(playerData.DisplayRating);
        break;
      case 32 /*0x20*/:
      case 128 /*0x80*/:
      case 256 /*0x0100*/:
      case 512 /*0x0200*/:
      case 2048 /*0x0800*/:
        this.RatingsM.Add(playerData.DisplayRating);
        break;
      case 1024 /*0x0400*/:
      case 4096 /*0x1000*/:
      case 8192 /*0x2000*/:
      case 16384 /*0x4000*/:
      case 32768 /*0x8000*/:
        this.RatingsF.Add(playerData.DisplayRating);
        break;
    }
  }

  private long GetTotalSquadValue(List<PlayerData> squadData, bool isInternationalTeam = false)
  {
    long totalSquadValue = 0;
    for (int index = 0; index < squadData.Count; ++index)
    {
      if (isInternationalTeam || squadData[index].GetFirstTeam())
        totalSquadValue += (long) squadData[index].Value;
    }
    return totalSquadValue;
  }

  public List<PlayerData> GetTopRatedPlayers(int count, bool isInternationalTeam = false)
  {
    return isInternationalTeam ? this.Squad.OrderByDescending<PlayerData, int>((Func<PlayerData, int>) (x => x.DisplayRating)).Take<PlayerData>(count).ToList<PlayerData>() : this.Squad.OrderByDescending<PlayerData, int>((Func<PlayerData, int>) (x => x.DisplayRating)).Where<PlayerData>((Func<PlayerData, bool>) (x => x.GetFirstTeam())).Take<PlayerData>(count).ToList<PlayerData>();
  }

  public List<CoachReportDataEntry> GetCoachReportData()
  {
    List<CoachReportDataEntry> coachReportData = new List<CoachReportDataEntry>();
    string text1 = string.Empty;
    int predictedLeaguePosition = Game.CurrentUserClubData.PredictedLeaguePosition;
    short leagueNumTeams = Game.CurrentUserClubData.LeagueNumTeams;
    int num1 = this.TotalAge / this.FirstTeamPlayerCount;
    if (this.GameMode == GameMode.Club)
    {
      if ((double) predictedLeaguePosition <= (double) leagueNumTeams * 0.3)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-1")));
      else if ((double) predictedLeaguePosition >= (double) leagueNumTeams * 0.7)
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-2")));
      else
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-3")));
    }
    if (num1 < 24)
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-4")));
    else if (num1 >= 27)
    {
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-5")));
    }
    else
    {
      coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-6")));
      if (this.FirstTeamOldPlayerCount >= 5)
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-7")));
      if (this.FirstTeamYoungPlayerCount >= 5)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-8")));
      else if (this.FirstTeamYoungPlayerCount < 3)
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-9")));
    }
    if (this.OldReservePlayerCount > 0)
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-10")));
    if (this.FirstTeamPlayerCount + this.ReservePlayerCount < 20)
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-11")));
    else if (this.PeakReservePlayerCount > 5)
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-12")));
    else
      coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-13")));
    int num2 = 0;
    int index1 = 1;
    if (this.RatingsGK.Count < index1)
      index1 = this.RatingsGK.Count;
    else if (this.RatingsGK.Count >= index1 + 3)
      text1 = Translation.GetText("squad-report-14");
    this.RatingsGK.Sort();
    this.RatingsGK.Reverse();
    this.RatingsGK.RemoveRange(index1, this.RatingsGK.Count - index1);
    if (index1 > 0)
    {
      int num3 = this.RatingsGK.Sum() / index1;
      if (num3 + 2 >= this.ComparisonRatingFactor)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-15")));
      else if (num3 < this.ComparisonRatingFactor)
      {
        if (text1.Length > 0)
          text1 = $"{text1} {Translation.GetText("squad-report-16")}";
        else
          coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-16")));
      }
    }
    if (text1.Length > 0)
      coachReportData.Add(new CoachReportDataEntry(false, text1));
    string text2 = "";
    int num4 = 3;
    if (this.RatingsFB.Count < num4)
    {
      num2 = this.RatingsFB.Count;
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-17")));
    }
    else if (this.RatingsFB.Count >= num4 + 2)
      coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-18")));
    int index2 = 5;
    if (this.RatingsCB.Count < index2 + 2)
    {
      index2 = this.RatingsCB.Count;
      text2 = Translation.GetText("squad-report-19");
    }
    else if (this.RatingsCB.Count >= index2 + 4)
      text2 = Translation.GetText("squad-report-20");
    else if (this.RatingsCB.Count >= index2 + 6)
      text2 = Translation.GetText("squad-report-21");
    this.RatingsCB.Sort();
    this.RatingsCB.Reverse();
    this.RatingsCB.RemoveRange(index2, this.RatingsCB.Count - index2);
    if (index2 > 0)
    {
      if (this.RatingsCB.Sum() / index2 + 1 >= this.ComparisonRatingFactor)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-22")));
      else if (text2.Length > 0)
        text2 = $"{text2} {Translation.GetText("squad-report-23")}";
      else
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-23")));
    }
    if (text2.Length > 0)
      coachReportData.Add(new CoachReportDataEntry(false, text2));
    string text3 = "";
    int index3 = 4;
    if (this.RatingsM.Count < index3 + 2)
    {
      index3 = this.RatingsM.Count;
      text3 = Translation.GetText("squad-report-24");
    }
    else if (this.RatingsM.Count >= index3 * 2)
      text3 = Translation.GetText("squad-report-25");
    this.RatingsM.Sort();
    this.RatingsM.Reverse();
    this.RatingsM.RemoveRange(index3, this.RatingsM.Count - index3);
    if (index3 > 0)
    {
      if (this.RatingsM.Sum() / index3 >= this.ComparisonRatingFactor)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-26")));
      else if (text3.Length > 0)
        text3 = $"{text3} {Translation.GetText("squad-report-27")}";
      else
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-27")));
    }
    if (text3.Length > 0)
      coachReportData.Add(new CoachReportDataEntry(false, text3));
    string text4 = "";
    int index4 = 4;
    if (this.RatingsF.Count < index4 + 2)
    {
      index4 = this.RatingsF.Count;
      text4 = Translation.GetText("squad-report-28");
    }
    else if (this.RatingsF.Count >= index4 * 2)
      text4 = Translation.GetText("squad-report-29");
    this.RatingsF.Sort();
    this.RatingsF.Reverse();
    this.RatingsF.RemoveRange(index4, this.RatingsF.Count - index4);
    if (index4 + 1 > 0)
    {
      if (this.RatingsF.Sum() / index4 >= this.ComparisonRatingFactor)
        coachReportData.Add(new CoachReportDataEntry(true, Translation.GetText("squad-report-30")));
      else if (text4.Length > 0)
        text4 = $"{text4} {Translation.GetText("squad-report-31")}";
      else
        coachReportData.Add(new CoachReportDataEntry(false, Translation.GetText("squad-report-31")));
    }
    if (text4.Length > 0)
      coachReportData.Add(new CoachReportDataEntry(false, text4));
    return coachReportData;
  }
}
