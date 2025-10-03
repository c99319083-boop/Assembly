// Decompiled with JetBrains decompiler
// Type: FixtureScheduleInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class FixtureScheduleInfo
{
  public DateTime Date { get; set; }

  public Fixture Fixture { get; set; }

  public string CompetitionName { get; set; }

  public CompetitionID CompetitionID { get; set; }

  public short OpponentID { get; set; }

  public string OpponentName { get; set; }

  public short HomeScore { get; set; }

  public short AwayScore { get; set; }

  public eCompetitionType CompetitionType => this.Fixture.competitiontype;

  public short HomeTeamID => this.Fixture.HomeTeamID;

  public short AwayTeamID => this.Fixture.AwayTeamID;

  public bool Played { get; set; }

  public CountryAssociationID CountryID => this.Fixture.countryid;

  public bool isPlaceholder { get; set; }

  private string locSymbol { get; set; }

  public string LocSymbol(short clubID)
  {
    if (string.IsNullOrEmpty(this.locSymbol))
    {
      this.locSymbol = (int) this.HomeTeamID != (int) clubID ? $"[{Translation.GetText("next-fixture-away")}]" : $"[{Translation.GetText("next-fixture-home")}]";
      if (this.Fixture.finalCompetitionFixture && this.Fixture.competitiontype != eCompetitionType.League)
        this.locSymbol = Translation.GetText("final");
    }
    return this.locSymbol;
  }

  public void UpdateFromFixture(short clubID)
  {
    this.CompetitionName = Helpers.GetCompetitionName(this.CompetitionType, this.CompetitionID);
    this.CompetitionID = this.Fixture.CompetitionID;
    this.OpponentID = (int) this.HomeTeamID != (int) clubID ? this.Fixture.HomeTeamID : this.Fixture.AwayTeamID;
    if (this.Fixture.IsPlayed)
    {
      this.HomeScore = (short) this.Fixture.homeScore;
      this.AwayScore = (short) this.Fixture.awayScore;
    }
    this.OpponentName = Game.clubData(this.OpponentID).GetName();
  }
}
