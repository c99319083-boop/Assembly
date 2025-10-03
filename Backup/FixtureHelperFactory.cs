// Decompiled with JetBrains decompiler
// Type: FixtureHelperFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FixtureHelperFactory
{
  public static FixtureHelper GetFixtureHelper(Fixture fixture)
  {
    switch (fixture.competitiontype)
    {
      case eCompetitionType.International:
        return (FixtureHelper) new InternationalFixtureHelper(fixture);
      case eCompetitionType.Cup:
        return (FixtureHelper) new CupFixtureHelper(fixture);
      case eCompetitionType.Continental:
        return (FixtureHelper) new ContinentalFixtureHelper(fixture);
      case eCompetitionType.PromotionPlayoff:
      case eCompetitionType.RelegationPlayoff:
        return (FixtureHelper) new PlayOffFixtureHelper(fixture);
      case eCompetitionType.PreSeasonComp:
        return (FixtureHelper) new PreseasonFixtureHelper(fixture);
      default:
        return (FixtureHelper) new LeagueFixtureHelper(fixture);
    }
  }
}
