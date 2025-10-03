// Decompiled with JetBrains decompiler
// Type: Fixture2LegHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class Fixture2LegHelper
{
  protected readonly Fixture fixture;

  public Fixture2LegHelper(Fixture fixture) => this.fixture = fixture;

  public bool penaltiesRequired
  {
    get => this.homeInLeg1OverallAggregate() == this.awayInLeg1OverallAggregate();
  }

  public bool awayGoalWin()
  {
    return this.homeInLeg1Aggregate == this.awayInLeg1Aggregate && this.homeInLeg1OverallAggregate() != this.awayInLeg1OverallAggregate();
  }

  public short winningClub
  {
    get
    {
      return this.homeInLeg1OverallAggregate() < this.awayInLeg1OverallAggregate() ? this.fixture.HomeTeamID : this.fixture.AwayTeamID;
    }
  }

  public short losingClub
  {
    get
    {
      return this.homeInLeg1OverallAggregate() > this.awayInLeg1OverallAggregate() ? this.fixture.HomeTeamID : this.fixture.AwayTeamID;
    }
  }

  public int homeInLeg1OverallAggregate() => this.homeInLeg1Aggregate;

  public int awayInLeg1OverallAggregate() => this.awayInLeg1Aggregate;

  public int homeInLeg1Aggregate => (int) this.fixture.awayScore + (int) this.fixture.leg1Score[0];

  public int awayInLeg1Aggregate => (int) this.fixture.homeScore + (int) this.fixture.leg1Score[1];

  public int homeInLeg1DoubleAggregate => this.homeInLeg1Aggregate + (int) this.fixture.awayScore;

  public int awayInLeg1DoubleAggregate
  {
    get => this.awayInLeg1Aggregate + (int) this.fixture.leg1Score[1];
  }
}
