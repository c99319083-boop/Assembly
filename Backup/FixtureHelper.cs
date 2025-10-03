// Decompiled with JetBrains decompiler
// Type: FixtureHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public abstract class FixtureHelper
{
  protected readonly Fixture fixture;

  public FixtureHelper(Fixture fixture) => this.fixture = fixture;

  public virtual TrophyType GetTrophyType() => TrophyType.Generic;

  public virtual bool IsTieBreakerRequired()
  {
    return this.IsCupTie() && (this.IsRound2Legs() && this.IsSecondLeg || !this.IsRound2Legs());
  }

  public abstract bool IsRound2Legs();

  public bool IsSecondLeg => this.fixture.leg1Score[0] > (sbyte) -1;

  public abstract bool IsCupTie();

  public abstract int GetLegOneHomeScore();

  public abstract int GetLegOneAwayScore();

  protected abstract bool ShouldGoToExtraTimeIfTieBreaker();

  public bool GoesToExtraTimeIfTied()
  {
    return this.IsTieBreakerRequired() && this.ShouldGoToExtraTimeIfTieBreaker();
  }

  public bool GoesToPenaltiesIfTied() => this.IsTieBreakerRequired();

  public bool WentToPenalties()
  {
    return this.fixture.homePenalty > (sbyte) 0 || this.fixture.awayPenalty > (sbyte) 0;
  }

  public short homeClubId => this.fixture.HomeTeamID;

  public short awayClubId => this.fixture.AwayTeamID;

  public sbyte homePenalties => this.fixture.homePenalty;

  public sbyte awayPenalties => this.fixture.awayPenalty;

  public byte homeScore => this.fixture.homeScore;

  public byte awayScore => this.fixture.awayScore;
}
