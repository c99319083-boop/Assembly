// Decompiled with JetBrains decompiler
// Type: InternationalFixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalFixtureHelper(Fixture fixture) : FixtureHelper(fixture)
{
  public override TrophyType GetTrophyType()
  {
    TrophyType trophyType;
    switch (this.fixture.CompetitionID)
    {
      case CompetitionID.FifaWorldCup:
        trophyType = TrophyType.World;
        break;
      case CompetitionID.Euros:
        trophyType = TrophyType.Europe;
        break;
      case CompetitionID.AfcAsianCup:
        trophyType = TrophyType.Asia;
        break;
      case CompetitionID.CopaAmerica:
        trophyType = TrophyType.America;
        break;
      case CompetitionID.AfricaCupOfNations:
        trophyType = TrophyType.Africa;
        break;
      default:
        trophyType = TrophyType.Generic;
        break;
    }
    return trophyType;
  }

  public override bool IsRound2Legs() => false;

  public override bool IsCupTie() => true;

  public override int GetLegOneHomeScore() => (int) this.fixture.leg1Score[0];

  public override int GetLegOneAwayScore() => (int) this.fixture.leg1Score[1];

  public override bool IsTieBreakerRequired() => this.fixture.StageName != "group-stage";

  protected override bool ShouldGoToExtraTimeIfTieBreaker() => true;
}
