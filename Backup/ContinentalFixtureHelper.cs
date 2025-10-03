// Decompiled with JetBrains decompiler
// Type: ContinentalFixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ContinentalFixtureHelper : FixtureHelper
{
  private readonly Competition contiComp;
  private ContinentalSecondLegDetails roundData;
  private bool isRound2Legs;

  public ContinentalFixtureHelper(Fixture fixture)
    : base(fixture)
  {
    this.contiComp = Game.instance.g_competitions[fixture.CompetitionID];
    this.roundData = Competition.IsContinentalSecondLeg(fixture);
    this.isRound2Legs = this.IsRoundMultiLegged();
  }

  public override bool IsRound2Legs() => this.isRound2Legs;

  public override bool IsCupTie()
  {
    return this.contiComp.GetFixtureCompStage(this.fixture) != CompetitionStage.GroupStage;
  }

  public override int GetLegOneHomeScore()
  {
    return !(this.roundData.firstLegFix != (Fixture) null) ? (int) this.fixture.leg1Score[0] : (int) this.roundData.firstLegFix.homeScore;
  }

  public override int GetLegOneAwayScore()
  {
    return !(this.roundData.firstLegFix != (Fixture) null) ? (int) this.fixture.leg1Score[1] : (int) this.roundData.firstLegFix.awayScore;
  }

  protected override bool ShouldGoToExtraTimeIfTieBreaker() => true;

  private bool IsRoundMultiLegged()
  {
    return this.contiComp.GetFixtureCompStage(this.fixture) != CompetitionStage.GroupStage && !this.contiComp.IsFixtureFinal(this.fixture);
  }
}
