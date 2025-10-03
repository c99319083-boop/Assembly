// Decompiled with JetBrains decompiler
// Type: ClubConfidence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ClubConfidence
{
  private const int BoardConfidenceMsgSack = 20;
  private const int BoardConfidenceMsgVeryLow = 30;
  private const int BoardConfidenceMsgLow = 40;
  private const int BoardConfidenceMsgContent = 60;
  private const int BoardConfidenceMsgHigh = 80 /*0x50*/;
  public List<global::DebugConfidenceData> DebugConfidenceData = new List<global::DebugConfidenceData>();
  private int _fanConfidence = 50;
  private const int OnTargetObjectiveConfidence = 10;
  private const int CloseTargetObjectiveConfidence = 5;
  private const int MidOffTargetObjectiveConfidence = -5;
  private const int OffTargetObjectiveConfidence = -10;
  private const int HighRatingDiff = 4;
  private const int HighMidRatingDiff = 1;
  private const int EqualRatingDiff = -1;
  private const int LowMidRatingDiff = -4;
  public const int OppLowRatedWin = 1;
  public const int OppLowMidRatedWin = 1;
  public const int OppSameRatedWin = 2;
  public const int OppHighMidRatedWin = 3;
  public const int OppHighRatedWin = 4;
  public const int OppLowRatedDraw = -2;
  public const int OppLowMidRatedDraw = -1;
  public const int OppSameRatedDraw = 0;
  public const int OppHighMidRatedDraw = 1;
  public const int OppHighRatedDraw = 2;
  public const int OppLowRatedLoss = -4;
  public const int OppLowMidRatedLoss = -3;
  public const int OppSameRatedLoss = -2;
  public const int OppHighMidRatedLoss = -1;
  public const int OppHighRatedLoss = 0;
  private const int ObjectiveShortCompleteAmount = 5;
  private const int ObjectiveLongCompleteAmount = 10;
  private const int ObjectiveShortFailAmount = -5;
  private const int ObjectiveLongFailAmount = -10;
  private const int ContWin = 20;
  private const int DomesticCup = 10;
  private const int LeagueWin = 10;

  public List<ClubConfidence.ConfidenceHighlight> BoardHighlights { get; set; } = new List<ClubConfidence.ConfidenceHighlight>();

  public List<ClubConfidence.ConfidenceHighlight> FanHighlights { get; set; } = new List<ClubConfidence.ConfidenceHighlight>();

  public DateTime BoardConfidenceMonth { get; set; }

  private int numClubs { get; set; }

  private int numTopClubs { get; set; }

  private int numTopMidClubs { get; set; }

  private int numLowMidClubs { get; set; }

  private int boardConfidence { get; set; } = 50;

  public int BoardConfidence
  {
    get => this.boardConfidence;
    set => this.boardConfidence = MathSM.Clamp<int>(value, 0, 100);
  }

  public int FanConfidence
  {
    get => this._fanConfidence;
    set
    {
      this._fanConfidence = MathSM.Clamp<int>(value, 0, 100);
      this.RefreshFanConfidenceInfo();
    }
  }

  public int ManagerRating { get; set; }

  public int CurrentFormPoints { get; set; }

  public static string GetHighlightString(ClubConfidence.ConfidenceHighlight highlight)
  {
    string highlightString;
    switch (highlight)
    {
      case ClubConfidence.ConfidenceHighlight.WonComp:
        highlightString = Translation.GetText("won-competition");
        break;
      case ClubConfidence.ConfidenceHighlight.GoodResults:
        highlightString = Translation.GetText("good-results");
        break;
      case ClubConfidence.ConfidenceHighlight.MeetingExpectations:
        highlightString = Translation.GetText("meeting-expectations");
        break;
      case ClubConfidence.ConfidenceHighlight.CompletedObjective:
        highlightString = Translation.GetText("completed-objective");
        break;
      case ClubConfidence.ConfidenceHighlight.BadResults:
        highlightString = Translation.GetText("bad-results");
        break;
      case ClubConfidence.ConfidenceHighlight.NotMeetingExpectations:
        highlightString = Translation.GetText("not-meeting-expectations");
        break;
      case ClubConfidence.ConfidenceHighlight.FailedObjective:
        highlightString = Translation.GetText("failed-objective");
        break;
      default:
        highlightString = "";
        break;
    }
    return highlightString;
  }

  private void AddBoardHighlight(ClubConfidence.ConfidenceHighlight highlight)
  {
    if (!this.BoardHighlights.Contains(highlight))
    {
      if (this.BoardHighlights.Count < 3)
        this.BoardHighlights.Add(highlight);
      else
        this.BoardHighlights.Remove(this.BoardHighlights.First<ClubConfidence.ConfidenceHighlight>());
    }
    switch (highlight)
    {
      case ClubConfidence.ConfidenceHighlight.GoodResults:
      case ClubConfidence.ConfidenceHighlight.MeetingExpectations:
        this.BoardHighlights.RemoveAll((Predicate<ClubConfidence.ConfidenceHighlight>) (i => i == ClubConfidence.ConfidenceHighlight.BadResults || i == ClubConfidence.ConfidenceHighlight.NotMeetingExpectations));
        break;
      case ClubConfidence.ConfidenceHighlight.BadResults:
      case ClubConfidence.ConfidenceHighlight.NotMeetingExpectations:
        this.BoardHighlights.RemoveAll((Predicate<ClubConfidence.ConfidenceHighlight>) (i => i == ClubConfidence.ConfidenceHighlight.GoodResults || i == ClubConfidence.ConfidenceHighlight.MeetingExpectations));
        break;
    }
  }

  private void AddFanHighlight(ClubConfidence.ConfidenceHighlight highlight)
  {
    if (!this.FanHighlights.Contains(highlight))
    {
      if (this.FanHighlights.Count < 3)
        this.FanHighlights.Add(highlight);
      else
        this.FanHighlights.Remove(this.FanHighlights.First<ClubConfidence.ConfidenceHighlight>());
    }
    switch (highlight)
    {
      case ClubConfidence.ConfidenceHighlight.GoodResults:
      case ClubConfidence.ConfidenceHighlight.MeetingExpectations:
        this.FanHighlights.RemoveAll((Predicate<ClubConfidence.ConfidenceHighlight>) (i => i == ClubConfidence.ConfidenceHighlight.BadResults || i == ClubConfidence.ConfidenceHighlight.NotMeetingExpectations));
        break;
      case ClubConfidence.ConfidenceHighlight.BadResults:
      case ClubConfidence.ConfidenceHighlight.NotMeetingExpectations:
        this.FanHighlights.RemoveAll((Predicate<ClubConfidence.ConfidenceHighlight>) (i => i == ClubConfidence.ConfidenceHighlight.GoodResults || i == ClubConfidence.ConfidenceHighlight.MeetingExpectations));
        break;
    }
  }

  private void LimitManagerRating()
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    if (this.ManagerRating > (int) currentUserClubData.AverageRating)
      this.ManagerRating = (int) currentUserClubData.AverageRating;
    if (this.ManagerRating >= 0)
      return;
    this.ManagerRating = 0;
  }

  public int GetManagerRating()
  {
    int averageRating = (int) Game.CurrentUserClubData.AverageRating;
    float playedCurrentClub = (float) Game.instance.ManagedClubProfile.GetGamesPlayedCurrentClub();
    this.ManagerRating = (double) playedCurrentClub >= 50.0 ? (int) ((double) averageRating * (0.9 + (double) (this.BoardConfidence / 100) * 0.2)) : (int) ((double) averageRating * (0.89999997615814209 + (double) (this.BoardConfidence / 100) * 0.20000000298023224) * (0.75 + (double) playedCurrentClub / 200.0));
    this.LimitManagerRating();
    return this.ManagerRating;
  }

  public void AwardCompetitionWinConfidence(eCompetitionType compType)
  {
    switch (compType)
    {
      case eCompetitionType.League:
        this.BoardConfidence += 10;
        this.FanConfidence += 20;
        break;
      case eCompetitionType.Cup:
        this.BoardConfidence += 10;
        this.FanConfidence += 20;
        break;
      case eCompetitionType.Continental:
        this.BoardConfidence += 20;
        this.FanConfidence += 20;
        break;
    }
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.WinCompetition);
    this.AddBoardHighlight(ClubConfidence.ConfidenceHighlight.WonComp);
  }

  public void CalculateObjectivesCompleteBoardConfidence(ClubObjectiveLength length)
  {
    this.BoardConfidence += length == ClubObjectiveLength.Short ? 5 : 10;
    this.AddBoardHighlight(ClubConfidence.ConfidenceHighlight.CompletedObjective);
  }

  public void CalculateObjectivesFailedBoardConfidence(ClubObjectiveLength length)
  {
    this.BoardConfidence += length == ClubObjectiveLength.Short ? -5 : -10;
    this.AddBoardHighlight(ClubConfidence.ConfidenceHighlight.FailedObjective);
  }

  public void ApplyMatchResultConfidence(int goalDiff, int ratingDiff, bool updateBoardConfidence)
  {
    int confidencePoints = this.GetMatchResultClubConfidencePoints(goalDiff, ratingDiff);
    if (updateBoardConfidence)
      this.BoardConfidence += confidencePoints;
    this.FanConfidence += confidencePoints * 2;
  }

  private int oppLowRatedWin() => Game.instance.Random.GetRand(100) < 25 ? 1 : 0;

  private int GetMatchResultClubConfidencePoints(int goalDiff, int ratingDiff)
  {
    return goalDiff > 0 ? (ratingDiff < -1 ? (ratingDiff >= -4 ? 1 : this.oppLowRatedWin()) : (ratingDiff > 4 ? 4 : (ratingDiff >= 1 ? 3 : 2))) : (goalDiff == 0 ? (ratingDiff < -1 ? (ratingDiff >= -4 ? -1 : -2) : (ratingDiff > 4 ? 2 : (ratingDiff >= 1 ? 1 : 0))) : (ratingDiff < -1 ? (ratingDiff >= -4 ? -3 : -3) : (ratingDiff > 4 ? 0 : (ratingDiff >= 1 ? -1 : -2))));
  }

  public void CalculateBoardConfidenceMonthly()
  {
    if (!(Game.instance.CurrentDate >= this.BoardConfidenceMonth))
      return;
    this.numClubs = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID())).PredictedStandings.Count;
    this.numTopClubs = (int) Math.Ceiling(0.4 * (double) this.numClubs);
    this.numTopMidClubs = (int) Math.Ceiling(0.6 * (double) this.numClubs);
    this.numLowMidClubs = (int) Math.Ceiling(0.8 * (double) this.numClubs);
    switch (Game.instance.ManagedClubProfile.SeasonObjective)
    {
      case OverallObjective.ChallengeForTitle:
        this.BoardConfidence += this.CalculateChallengeTitleBoardConfidence();
        break;
      case OverallObjective.Playoffs:
        this.BoardConfidence += this.CalculatePlayoffBoardConfidence();
        break;
      case OverallObjective.TopHalfTable:
        this.BoardConfidence += this.CalculateTopHalfBoardConfidence();
        break;
      case OverallObjective.MidTable:
        this.BoardConfidence += this.CalculateMidTableBoardConfidence();
        break;
      case OverallObjective.BattleRelegation:
        this.BoardConfidence += this.CalculateRelegationBoardConfidence();
        break;
    }
    if (this.BoardConfidence >= 50)
      this.AddBoardHighlight(ClubConfidence.ConfidenceHighlight.MeetingExpectations);
    else
      this.AddBoardHighlight(ClubConfidence.ConfidenceHighlight.NotMeetingExpectations);
    this.SendBoardConfidenceMessage();
  }

  private void SendBoardConfidenceMessage()
  {
    int boardConfidence = this.BoardConfidence;
    MessageManager.BoardConfidence(boardConfidence > 60 ? (boardConfidence <= 80 /*0x50*/ ? MessageId.Board_Confidence_5 : MessageId.Board_Confidence_6) : (boardConfidence > 30 ? (boardConfidence <= 40 ? MessageId.Board_Confidence_3 : MessageId.Board_Confidence_4) : (boardConfidence <= 20 ? MessageId.Board_Confidence_1 : MessageId.Board_Confidence_2)));
  }

  private int CalculateChallengeTitleBoardConfidence()
  {
    int leaguePosition = LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID());
    int titleBoardConfidence = 0;
    switch (leaguePosition)
    {
      case 1:
        titleBoardConfidence = 10;
        break;
      case 2:
        titleBoardConfidence = 5;
        break;
      default:
        if (leaguePosition >= this.numTopClubs && leaguePosition <= this.numTopMidClubs)
        {
          titleBoardConfidence = -5;
          break;
        }
        if (leaguePosition > this.numTopMidClubs)
        {
          titleBoardConfidence = -10;
          break;
        }
        break;
    }
    return titleBoardConfidence;
  }

  private int CalculatePlayoffBoardConfidence()
  {
    int playoffBoardConfidence = 0;
    int leaguePosition = LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID());
    if (leaguePosition == 3)
      playoffBoardConfidence = 10;
    else if (leaguePosition <= this.numTopClubs)
      playoffBoardConfidence = 5;
    else if (leaguePosition >= this.numTopClubs && leaguePosition <= this.numTopMidClubs)
      playoffBoardConfidence = -5;
    else if (leaguePosition <= this.numLowMidClubs)
      playoffBoardConfidence = -10;
    return playoffBoardConfidence;
  }

  private int CalculateTopHalfBoardConfidence()
  {
    int halfBoardConfidence = 0;
    int leaguePosition = LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID());
    if (leaguePosition <= this.numTopClubs)
      halfBoardConfidence = 10;
    else if (leaguePosition <= this.numTopMidClubs)
      halfBoardConfidence = 5;
    else if (leaguePosition <= this.numLowMidClubs)
      halfBoardConfidence = -5;
    else if (leaguePosition > this.numLowMidClubs)
      halfBoardConfidence = -10;
    return halfBoardConfidence;
  }

  private int CalculateMidTableBoardConfidence()
  {
    int tableBoardConfidence = 0;
    int leaguePosition = LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID());
    ChosenLeague currentLeague = LeagueList.FindCurrentLeague();
    if (leaguePosition <= this.numTopClubs)
      tableBoardConfidence = 10;
    else if (leaguePosition > this.numTopClubs && leaguePosition <= this.numTopMidClubs)
      tableBoardConfidence = 5;
    else if (leaguePosition <= this.numLowMidClubs)
      tableBoardConfidence = -5;
    else if (leaguePosition >= (int) currentLeague.NumClubs - (int) LeagueData.GetLeagueData(currentLeague.LeagueDataID).NumPlayoffRelegated)
      tableBoardConfidence = -10;
    return tableBoardConfidence;
  }

  private int CalculateRelegationBoardConfidence()
  {
    int relegationBoardConfidence = 0;
    int leaguePosition = LeagueList.GetLeaguePosition(Game.GetCurrentUserClubID());
    if (leaguePosition <= this.numTopMidClubs)
      relegationBoardConfidence = 10;
    else if (leaguePosition <= this.numLowMidClubs)
      relegationBoardConfidence = 5;
    else if (leaguePosition == this.numClubs)
    {
      int position = leaguePosition - 1;
      relegationBoardConfidence = LeagueList.FindCurrentLeague().PointsAwayFromRelegationPlace(position) > 11 ? -10 : -5;
    }
    return relegationBoardConfidence;
  }

  private void RefreshFanConfidenceInfo()
  {
    if (this.FanConfidence >= 50)
    {
      this.AddFanHighlight(ClubConfidence.ConfidenceHighlight.MeetingExpectations);
      this.AddFanHighlight(ClubConfidence.ConfidenceHighlight.GoodResults);
    }
    else
    {
      this.AddFanHighlight(ClubConfidence.ConfidenceHighlight.NotMeetingExpectations);
      this.AddFanHighlight(ClubConfidence.ConfidenceHighlight.BadResults);
    }
  }

  public enum ConfidenceHighlight
  {
    WonComp,
    GoodResults,
    MeetingExpectations,
    CompletedObjective,
    BadResults,
    NotMeetingExpectations,
    FailedObjective,
  }
}
