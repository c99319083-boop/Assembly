// Decompiled with JetBrains decompiler
// Type: MatchXPReward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class MatchXPReward
{
  public readonly float AwayForMultiplier = 1.2f;
  private const float AwayAgainstMultiplier = 0.8f;
  private const byte GoalAmount = 5;
  private const byte CleanSheetAmount = 10;
  private const byte HatrickAmount = 10;
  public const byte WinAmount = 10;
  public const byte DrawAmount = 5;
  public readonly byte MatchPlayedAmount = 25;
  private Fixture fixture;
  private short OppClubId;

  public float OppStrengthForMod { get; private set; }

  public float OppStrengthAgainstMod { get; private set; }

  public bool IsAway { get; private set; }

  public int GoalsForPreMod { get; private set; }

  public int GoalsAgainstPreMod { get; private set; }

  public int CleanSheetPreMod { get; private set; }

  public int HatrickPreMod { get; private set; }

  public int MatchResultPreMod { get; private set; }

  public int GoalsFor { get; private set; }

  public int GoalsAgainst { get; private set; }

  public int CleanSheet { get; private set; }

  public int Hatrick { get; private set; }

  public int MatchResult { get; private set; }

  public int PerformanceTotal { get; private set; }

  public int Total { get; private set; }

  public MatchXPReward(Fixture fix) => this.fixture = fix;

  public void CalculateXP()
  {
    this.ValidateFixture();
    this.SetHomeOrAway();
    if (this.fixture.IsClubMode)
      this.SetOppStrengthMod();
    else
      this.SetOppStrengthModInternational();
    this.SetValues();
    this.SetTotal();
    this.SavePreModdedValues();
    this.ApplyAwayMod();
    this.ApplyOppMod();
  }

  private void ValidateFixture()
  {
    if (!(this.fixture == (Fixture) null) && ((int) this.fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId || (int) this.fixture.AwayTeamID == (int) Game.instance.CurrentManagedClubId))
      return;
    List<FixtureScheduleInfo> playedFixturesSince = Game.clubData(Game.instance.CurrentManagedClubId).GetPlayedFixturesSince(Game.instance.CurrentDate.AddDays(-1.0));
    if (playedFixturesSince.Count <= 0)
      return;
    List<FixtureScheduleInfo> fixtureScheduleInfoList = playedFixturesSince;
    this.fixture = fixtureScheduleInfoList[fixtureScheduleInfoList.Count - 1].Fixture;
  }

  private void SetValues()
  {
    this.SetGoalAmounts();
    this.SetMatchResult();
  }

  private void SetMatchResult()
  {
    switch (this.fixture.GetFixtureResultForTeam(Game.instance.GetUserTeamId(this.fixture)))
    {
      case Fixture.FixtureResult.Draw:
        this.MatchResult = 5;
        break;
      case Fixture.FixtureResult.Win:
        this.MatchResult = 10;
        break;
    }
  }

  private void SetGoalAmounts()
  {
    try
    {
      this.GoalsFor = this.fixture.GetManagedClubGoals() * 5;
      this.GoalsAgainst = this.fixture.GetOppositionClubGoals() * 5;
      if (this.GoalsAgainst == 0)
        this.CleanSheet = 10;
      if (this.GoalsFor < 3 || !this.HasHatrick())
        return;
      this.Hatrick = 10;
    }
    catch
    {
    }
  }

  private bool HasHatrick()
  {
    for (int index = 0; index < this.fixture.goal.Count; ++index)
    {
      int playerid = this.fixture.goal[index].playerid;
      if ((int) Game.instance.g_PlayerData[playerid].ClubId == (int) Game.GetCurrentUserClubID() && this.fixture.goalsForPlayer(playerid) >= 3)
        return true;
    }
    return false;
  }

  private void SetOppStrengthMod()
  {
    float averageRatingPrecise1 = Game.instance.g_ClubData[(int) Game.GetCurrentUserClubID()].AverageRatingPrecise;
    float averageRatingPrecise2 = Game.instance.g_ClubData[(int) this.OppClubId].AverageRatingPrecise;
    this.OppStrengthForMod = Mathf.Pow(averageRatingPrecise2 / averageRatingPrecise1, 2f);
    this.OppStrengthAgainstMod = Mathf.Pow(averageRatingPrecise1 / averageRatingPrecise2, 2f);
  }

  private void SetOppStrengthModInternational()
  {
    float rating1 = (float) Game.instance.g_InternationalTeam[Game.CurrentUserManagedAssociation.AssociationID].Rating;
    float rating2 = (float) Game.instance.g_InternationalTeam[(CountryAssociationID) this.OppClubId].Rating;
    this.OppStrengthForMod = Mathf.Pow(rating2 / rating1, 2f);
    this.OppStrengthAgainstMod = Mathf.Pow(rating1 / rating2, 2f);
  }

  private void SetHomeOrAway()
  {
    if ((int) this.fixture.HomeTeamID == (this.fixture.IsClubMode ? (int) Game.GetCurrentUserClubID() : (int) Game.CurrentUserManagedAssociation.AssociationID))
    {
      this.IsAway = false;
      this.OppClubId = this.fixture.AwayTeamID;
    }
    else
    {
      this.IsAway = true;
      this.OppClubId = this.fixture.HomeTeamID;
    }
  }

  private void SetTotal()
  {
    this.PerformanceTotal = this.GoalsFor - this.GoalsAgainst + this.CleanSheet + this.Hatrick + this.MatchResult;
    if (this.PerformanceTotal < 0)
      this.PerformanceTotal = 0;
    this.Total = this.PerformanceTotal + (int) this.MatchPlayedAmount;
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.ManagerLevel != 0)
      return;
    this.Total += 1000;
  }

  private void SavePreModdedValues()
  {
    this.GoalsForPreMod = this.GoalsFor;
    this.GoalsAgainstPreMod = this.GoalsAgainst;
    this.CleanSheetPreMod = this.CleanSheet;
    this.HatrickPreMod = this.Hatrick;
    this.MatchResultPreMod = this.MatchResult;
  }

  private void ApplyAwayMod()
  {
    if (!this.IsAway)
      return;
    this.GoalsFor = Mathf.RoundToInt((float) this.GoalsFor * this.AwayForMultiplier);
    this.GoalsAgainst = Mathf.RoundToInt((float) this.GoalsAgainst * 0.8f);
    this.CleanSheet = Mathf.RoundToInt((float) this.CleanSheet * this.AwayForMultiplier);
    this.Hatrick = Mathf.RoundToInt((float) this.Hatrick * this.AwayForMultiplier);
    this.MatchResult = Mathf.RoundToInt((float) this.MatchResult * this.AwayForMultiplier);
    this.SetTotal();
  }

  private void ApplyOppMod()
  {
    this.GoalsFor = Mathf.RoundToInt((float) this.GoalsFor * this.OppStrengthForMod);
    this.GoalsAgainst = Mathf.RoundToInt((float) this.GoalsAgainst * this.OppStrengthAgainstMod);
    this.CleanSheet = Mathf.RoundToInt((float) this.CleanSheet * this.OppStrengthForMod);
    this.Hatrick = Mathf.RoundToInt((float) this.Hatrick * this.OppStrengthForMod);
    this.MatchResult = Mathf.RoundToInt((float) this.MatchResult * this.OppStrengthForMod);
    this.SetTotal();
  }
}
