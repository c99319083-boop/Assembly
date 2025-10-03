// Decompiled with JetBrains decompiler
// Type: ClubZoneDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class ClubZoneDetail
{
  internal Club ClubData { get; private set; }

  public int NumHomeGames { get; private set; }

  internal int Attendance { get; private set; }

  internal double Matchday { get; private set; }

  internal double TV { get; private set; }

  internal double Merch { get; private set; }

  internal double Hospitality { get; private set; }

  internal double MatchdayBonus { get; private set; }

  internal double TvBonus { get; private set; }

  internal double MerchBonus { get; private set; }

  internal double HospitalityBonus { get; private set; }

  internal double Total { get; private set; }

  public void Populate(Club club, Sponsor sponsor)
  {
    this.ClubData = club;
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID()));
    this.NumHomeGames = (int) leagueFromSeason.NumRounds * ((int) leagueFromSeason.NumClubs - 1) / 2;
    this.Attendance = Economy.CalcClubAttendance(this.ClubData, false);
    this.Matchday = (double) Economy.CalcClubTicketPricePrecise(this.ClubData) * (double) this.Attendance * (double) this.NumHomeGames;
    this.TV = (double) (Economy.CalcWeeklyTvMoney(this.ClubData) * (this.NumHomeGames * 2));
    this.Merch = (double) (Economy.GetMerchEstimate(this.ClubData) * this.NumHomeGames);
    this.Hospitality = (double) (Economy.GetHospitalityEstimate(this.ClubData) * this.NumHomeGames);
    this.MatchdayBonus = this.Matchday - (double) Economy.CalcClubTicketPricePrecise(this.ClubData, false) * (double) this.Attendance * (double) this.NumHomeGames;
    this.TvBonus = this.TV - (double) (Economy.CalcWeeklyTvMoney(this.ClubData, false) * (this.NumHomeGames * 2));
    this.MerchBonus = this.Merch - (double) (Economy.GetMerchEstimate(this.ClubData, false) * this.NumHomeGames);
    this.HospitalityBonus = this.Hospitality - (double) (Economy.GetHospitalityEstimate(this.ClubData, false) * this.NumHomeGames);
    this.Total = this.Matchday + this.TV + this.Merch + this.Hospitality;
    if (sponsor == null)
      return;
    this.Total += (double) sponsor.GetPerSeasonAmount();
  }
}
