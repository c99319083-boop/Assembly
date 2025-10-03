// Decompiled with JetBrains decompiler
// Type: PlayOffFixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class PlayOffFixtureHelper : FixtureHelper
{
  private List<Fixture> playedLegs;
  private int totalLegs = 2;
  private int turnIx;

  public PlayOffFixtureHelper(Fixture fixture)
    : base(fixture)
  {
    if (fixture.countryid == CountryAssociationID.USA)
    {
      this.playedLegs = MLSPlayoffs.Instance.GetLegsPlayedFixture(fixture.HomeTeamID, fixture.AwayTeamID);
      this.totalLegs = (int) MLSPlayoffs.Instance.LegsForRound[MLSPlayoffs.Instance.CurrentRound];
    }
    else
      this.playedLegs = fixture.competitiontype != eCompetitionType.PromotionPlayoff ? Game.instance.g_season.Schedule.GetRelegationPlayoffPlayedLegs((eLeagueDataId) fixture.CompetitionID, fixture.AwayTeamID) : Game.instance.g_season.Schedule.GetPromotionPlayoffPlayedLegs((eLeagueDataId) fixture.CompetitionID, fixture.HomeTeamID);
    this.turnIx = fixture.finalCompetitionFixture || this.totalLegs == 1 ? 2 : this.CalcFixtureTurnIx();
    try
    {
    }
    catch
    {
    }
  }

  public override bool IsRound2Legs() => !this.IsFinal();

  public override bool IsCupTie() => true;

  public override int GetLegOneHomeScore() => (int) this.playedLegs[0].homeScore;

  public override int GetLegOneAwayScore() => (int) this.playedLegs[0].awayScore;

  protected override bool ShouldGoToExtraTimeIfTieBreaker() => true;

  private bool IsFinal() => this.turnIx == 2;

  private int CalcFixtureTurnIx()
  {
    int num = 0;
    for (int index = 0; index < this.playedLegs.Count && !(this.fixture == this.playedLegs[index]); ++index)
      ++num;
    return num;
  }
}
