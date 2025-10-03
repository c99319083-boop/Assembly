// Decompiled with JetBrains decompiler
// Type: PreseasonFixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PreseasonFixtureHelper(Fixture fixture) : FixtureHelper(fixture)
{
  public override bool IsRound2Legs() => false;

  public override bool IsCupTie() => this.fixture.finalCompetitionFixture;

  public override int GetLegOneHomeScore() => 0;

  public override int GetLegOneAwayScore() => 0;

  protected override bool ShouldGoToExtraTimeIfTieBreaker() => this.fixture.finalCompetitionFixture;
}
