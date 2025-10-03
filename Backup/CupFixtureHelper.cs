// Decompiled with JetBrains decompiler
// Type: CupFixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class CupFixtureHelper : FixtureHelper
{
  private readonly Cup cup;
  private readonly byte fixTurnIx;
  private readonly byte fixRoundNum;
  private readonly bool isRound2Legs;

  public CupFixtureHelper(Fixture fixture)
    : base(fixture)
  {
    this.cup = Cup.GetCupFromCompID(fixture.CompetitionID);
    this.fixTurnIx = Cup.GetTurnIxFromCupFixture(this.cup, fixture);
    this.fixRoundNum = Cup.GetRoundNumFromTurnIx(this.cup, (int) this.fixTurnIx);
    this.isRound2Legs = this.IsRoundMultiLegged();
  }

  public override bool IsRound2Legs() => this.isRound2Legs;

  public override bool IsCupTie() => true;

  public override int GetLegOneHomeScore() => (int) this.fixture.leg1Score[0];

  public override int GetLegOneAwayScore() => (int) this.fixture.leg1Score[1];

  protected override bool ShouldGoToExtraTimeIfTieBreaker()
  {
    return Cup.DoesRoundHaveExtraTime(this.cup, this.fixRoundNum);
  }

  private bool IsRoundMultiLegged() => Cup.IsRoundMultiLegged(this.cup, this.fixRoundNum);
}
