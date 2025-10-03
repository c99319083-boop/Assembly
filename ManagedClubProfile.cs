// Decompiled with JetBrains decompiler
// Type: ManagedClubProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ManagedClubProfile : ManagedTeamProfile
{
  public static Action<InvestorObjective> OnInvestorObjectiveSet;
  public short CurrentClubID;

  public ClubConfidence CurrentClubConfidence { get; set; } = new ClubConfidence();

  public Dictionary<int, CustomFormation> CustomFormations { get; set; } = new Dictionary<int, CustomFormation>();

  public InvestorObjective CurInvestorObjective { get; set; } = new InvestorObjective();

  public bool HasInvestor => this.CurInvestorObjective.Objective != null;

  public OverallObjective SeasonObjective { get; set; }

  public ClubObjectivesList ObjectivesList { get; set; } = new ClubObjectivesList();

  public int RecordSigningAmount { get; set; }

  public int RecordSigningPlayerId { get; set; } = -1;

  public int RecordSigningReceivedAmount { get; set; }

  public int RecordSigningReceivedPlayerId { get; set; } = -1;

  public short GoalsScoredSeason { get; set; }

  public short GoalsConcededSeason { get; set; }

  public short CleanSheetsSeason { get; set; }

  public short AverageAttendanceSeason { get; set; }

  public short HomeMatchesSeason { get; set; }

  public int BoardConfidence => this.CurrentClubConfidence.BoardConfidence;

  public int FanConfidence => this.CurrentClubConfidence.FanConfidence;

  public double ManagerRating => (double) this.CurrentClubConfidence.GetManagerRating();

  public ManagedClubProfile()
  {
  }

  public ManagedClubProfile(short clubID)
  {
    this.CurrentClubID = clubID;
    this.AddNewCareerEntry(this.CurrentClubID);
    this.CurrentClubConfidence.BoardConfidenceMonth = Game.instance.CurrentDate.AddMonths(3);
  }

  public bool HasManagedClub(short clubId) => this.CareerHistory.ContainsKey(clubId);

  public bool CanManageClub(Club club) => club.IsActive && !this.HasManagedClub(club.ID);

  public bool UseNormalObjectives()
  {
    return !App.instance.IsCreateClubSave || App.instance.NumSeasonsPlayedThisSave >= 1;
  }

  private void SetBoardConfidenceDate(DateTime date)
  {
    this.CurrentClubConfidence.BoardConfidenceMonth = date.AddMonths(3);
  }

  public void TakeJobOffer(short newClubID)
  {
    this.CareerHistory[this.CurrentClubID].EndDate = Game.instance.CurrentDate;
    this.CurrentClubID = newClubID;
    this.AddNewCareerEntry(this.CurrentClubID);
    this.ResetRecords();
    this.CurrentClubConfidence = new ClubConfidence();
    this.CreateNewObjectives(true);
  }

  public void InitNewSeason()
  {
    this.InitNewSeason(Game.GetCurrentUserClubID());
    this.SetBoardConfidenceDate(Game.CurrentUserClubAssociation.GetSeasonStartDate(Game.instance.g_season.SeasonID));
    this.ResetSeasonRecords();
    this.NewSeasonObjectives();
  }

  private void ResetRecords()
  {
    this.RecordSigningAmount = 0;
    this.RecordSigningPlayerId = -1;
    this.RecordSigningReceivedAmount = 0;
    this.RecordSigningReceivedPlayerId = -1;
    this.RecordAttendance = 0;
    this.RecordWinOppositionID = (short) -1;
    this.RecordWinScore = new int[2];
    this.RecordLossOppositionID = (short) -1;
    this.RecordLossScore = new int[2];
    this.CurrentUnbeatenStreak = 0;
    this.HighestUnbeatenStreak = 0;
    this.CurrentWinStreak = 0;
    this.HighestWinStreak = 0;
  }

  private void ResetSeasonRecords()
  {
    this.GoalsScoredSeason = (short) 0;
    this.GoalsConcededSeason = (short) 0;
    this.HomeMatchesSeason = (short) 0;
    this.AverageAttendanceSeason = (short) 0;
    this.CleanSheetsSeason = (short) 0;
  }

  public void AddLeagueTrophy(eLeagueDataId leagueID)
  {
    string trophyId = DflLicenseHelper.IsDflLicensedLeague(leagueID) ? $"League-{((int) leagueID).ToString()}-dfl" : "League - " + ((int) leagueID).ToString();
    string imagePath = "Trophies/Leagues/" + trophyId;
    Trophy trophy = new Trophy(Trophy.TrophyType.League, (CompetitionID) leagueID, trophyId, imagePath);
    this.AddOrUpdateTrophy(trophy, this.CurrentClubID);
    UserManagerProfileController.AddOrUpdateTrophy(this.CurrentClubID, new Trophy(trophy));
  }

  public void AddCupTrophy(CupData cupData)
  {
    string trophyId = $"{cupData.CountryCode} - {cupData.CupDataID.ToString()}";
    string imagePath = "Trophies/Cup/" + trophyId;
    Trophy trophy = new Trophy(Trophy.TrophyType.Cup, (CompetitionID) cupData.CupDataID, trophyId, imagePath);
    this.AddOrUpdateTrophy(trophy, this.CurrentClubID);
    UserManagerProfileController.AddOrUpdateTrophy(this.CurrentClubID, new Trophy(trophy));
  }

  public void AddContinentalTrophy(CompetitionID compID)
  {
    string trophyId = "Cont - " + ((int) compID).ToString();
    string imagePath = "Trophies/Continental/" + trophyId;
    Trophy trophy = new Trophy(Trophy.TrophyType.Continental, compID, trophyId, imagePath);
    this.AddOrUpdateTrophy(trophy, this.CurrentClubID);
    UserManagerProfileController.AddOrUpdateTrophy(this.CurrentClubID, new Trophy(trophy));
  }

  public CareerEntry GetCurrentCareerEntry() => this.CareerHistory[this.CurrentClubID];

  public SeasonHistory GetCurrentSeasonHistory()
  {
    return this.CareerHistory[this.CurrentClubID].seasonHistory[this.CurrentSeasonID];
  }

  public List<SeasonHistory> GetAllCurrentClubSeasonHistory()
  {
    return this.CareerHistory[this.CurrentClubID].seasonHistory.Values.ToList<SeasonHistory>();
  }

  public byte GetGamesPlayedCurrentClub()
  {
    int playedCurrentClub = 0;
    foreach (KeyValuePair<string, SeasonHistory> keyValuePair in this.CareerHistory[this.CurrentClubID].seasonHistory)
      playedCurrentClub += (int) keyValuePair.Value.GamesPlayed;
    return (byte) playedCurrentClub;
  }

  public byte GetGamesPlayedSeason(string seasonID)
  {
    int gamesPlayedSeason = 0;
    foreach (KeyValuePair<string, SeasonHistory> keyValuePair in this.CareerHistory[this.CurrentClubID].seasonHistory)
    {
      if (keyValuePair.Key == seasonID)
        gamesPlayedSeason += (int) keyValuePair.Value.GamesPlayed;
    }
    return (byte) gamesPlayedSeason;
  }

  public byte GetGamesWonSeason(string seasonId)
  {
    int gamesWonSeason = 0;
    foreach (KeyValuePair<string, SeasonHistory> keyValuePair in this.CareerHistory[this.CurrentClubID].seasonHistory)
    {
      if (keyValuePair.Key == seasonId)
        gamesWonSeason += (int) keyValuePair.Value.Wins;
    }
    return (byte) gamesWonSeason;
  }

  public void SetRecordSigning(int amount, int playerId)
  {
    this.RecordSigningAmount = amount;
    this.RecordSigningPlayerId = playerId;
  }

  public void CheckRecordSigning(int value, int playerId)
  {
    if (this.RecordSigningAmount >= value)
      return;
    this.SetRecordSigning(value, playerId);
  }

  public void CheckRecordSigningReceived(int value, int playerId)
  {
    if (this.RecordSigningReceivedAmount >= value)
      return;
    this.SetRecordSigningReceived(value, playerId);
  }

  public void SetRecordSigningReceived(int amount, int playerID)
  {
    this.RecordSigningReceivedAmount = amount;
    this.RecordSigningReceivedPlayerId = playerID;
  }

  public void IncreaseHomeMatches() => ++this.HomeMatchesSeason;

  public void SetGoalsScored(short goals) => this.GoalsScoredSeason += goals;

  public void SetGoalsConceded(short goals) => this.GoalsConcededSeason += goals;

  public void IncreaseCleanSheets() => ++this.CleanSheetsSeason;

  public void AddAttendance(short attendance) => this.AverageAttendanceSeason += attendance;

  public override void PlayedHomeMatch(Fixture fixture)
  {
    this.IncreaseHomeMatches();
    this.AddAttendance((short) (fixture.attendance / 1000));
    base.PlayedHomeMatch(fixture);
  }

  public int GetAverageAttendance()
  {
    return (int) this.AverageAttendanceSeason * 1000 / (int) this.HomeMatchesSeason;
  }

  internal override void PostMatch(Matchday.MatchResult result, short userClubId, short oppClubId)
  {
    base.PostMatch(result, userClubId, oppClubId);
    short goals1 = (int) Game.instance.g_matchday_nextfix.HomeTeamID == (int) userClubId ? (short) Game.instance.g_matchday_nextfix.homeScore : (short) Game.instance.g_matchday_nextfix.awayScore;
    short goals2 = (int) Game.instance.g_matchday_nextfix.HomeTeamID == (int) userClubId ? (short) Game.instance.g_matchday_nextfix.awayScore : (short) Game.instance.g_matchday_nextfix.homeScore;
    if (goals2 == (short) 0)
      this.IncreaseCleanSheets();
    this.SetGoalsScored(goals1);
    this.SetGoalsConceded(goals2);
    int goalDiff = (int) goals1 - (int) goals2;
    int ratingDiff = (int) Game.clubData(oppClubId).AverageRating - (int) Game.clubData(userClubId).AverageRating;
    bool updateBoardConfidence = this.CareerHistory[this.CurrentClubID].seasonHistory[this.CurrentSeasonID].GamesPlayed >= (byte) 10;
    UserManagerProfileController.UpdateCareerEntryGamePlayed(this.CareerHistory[this.CurrentClubID], this.CurrentSeasonID);
    this.CurrentClubConfidence.ApplyMatchResultConfidence(goalDiff, ratingDiff, updateBoardConfidence);
  }

  public void SaveCustomFormation(int formationID)
  {
    if (!this.CustomFormations.ContainsKey(formationID))
    {
      this.CustomFormations.Add(formationID, new CustomFormation());
      this.CustomFormations[formationID].Name = FormationData.Formations[(int) TacticsController.GetInstance().GetTacticsReference().inst.formationid].Name;
    }
    for (int index = 0; index < CustomFormationController.GetInstance().CurrentFormation.Length; ++index)
    {
      int po1 = CustomFormationController.GetInstance().CurrentFormation[index].pos[0];
      int po2 = CustomFormationController.GetInstance().CurrentFormation[index].pos[1];
      this.CustomFormations[formationID].Formation[index].pos[0] = po1;
      this.CustomFormations[formationID].Formation[index].pos[1] = po2;
      ME.Data.FormationPosData[] posData = FormationData.Formations[formationID].PosData;
      posData[index].pos[0] = po1;
      posData[index].pos[1] = po2;
    }
    this.CustomFormations.Remove(32 /*0x20*/);
    FormationHelperFactory.UpdateFormationHelperCustom((byte) formationID);
    TacticsController.GetInstance().GetTacticsReference().inst.formationid = (byte) formationID;
    this.CustomFormations[formationID].Instructions.copy(TacticsController.GetInstance().GetTacticsReference().inst);
    EventManager.Instance.Trigger<OnCustomFormationSavedEvent>(new OnCustomFormationSavedEvent(formationID));
    Save.SaveData(Save.CurrentSlot, false);
  }

  public void SetInvestorObjective(InvestorObjective investorObjective)
  {
    Game.instance.ManagedClubProfile.CurInvestorObjective = investorObjective;
    Action<InvestorObjective> investorObjectiveSet = ManagedClubProfile.OnInvestorObjectiveSet;
    if (investorObjectiveSet == null)
      return;
    investorObjectiveSet(investorObjective);
  }

  public void CheckInvestorObjective()
  {
    if (this.CurInvestorObjective.Objective == null)
      return;
    this.CurInvestorObjective.Objective.CheckObjectiveComplete();
  }

  public void UpdateCurrentObjectiveProgress()
  {
    for (int index = 0; index < this.ObjectivesList.ClubObjectives.Count; ++index)
      this.ObjectivesList.ClubObjectives[index].UpdateObjectiveProgress();
  }

  private void NewSeasonObjectives()
  {
    this.CurrentClubConfidence.BoardHighlights.Clear();
    this.CreateNewObjectives();
  }

  public void CreateNewObjectives(bool fullReset = false)
  {
    this.SeasonObjective = ClubObjectives.SetSeasonObjective();
    this.ObjectivesList.ClearObjectives(fullReset);
    if (Game.instance.CurrentDate.Month == (int) Game.CurrentUserClubAssociation.GetTopDivision().SeasonOneStart)
      ClubObjectives.PopulateClubObjectives(this.SeasonObjective);
    else if (Game.CurrentUserClubData.NumberOfLeagueGamesPlayed < (short) 20)
      ClubObjectives.PopulateCompObjectives(this.SeasonObjective);
    TasklistManager.CreateObjectiveTask(TaskType.ObjectiveReminder);
    MessageManager.SeasonObjectivesAnnounced();
  }

  public bool ClubHasObjective(ClubObjectiveSubType subType)
  {
    foreach (ClubObjectivesData clubObjective in this.ObjectivesList.ClubObjectives)
    {
      if (clubObjective.SubType == subType)
        return true;
    }
    return false;
  }

  public void CheckSignPlayersObjectives()
  {
    this.CheckSignPlayersObjective(ClubObjectiveSubType.SignYoungPlayersShort);
    this.CheckSignPlayersObjective(ClubObjectiveSubType.SignYoungPlayersLong);
  }

  public void CheckSignPlayersObjective(ClubObjectiveSubType subType)
  {
    if (!this.ClubHasObjective(subType))
      return;
    GrowthObjective growthObjective = (GrowthObjective) this.ObjectivesList.ClubObjectives.FirstOrDefault<ClubObjectivesData>((Func<ClubObjectivesData, bool>) (i => i.SubType == subType));
    ++growthObjective.CurrentAmount;
    growthObjective.CheckObjectiveComplete();
  }

  public void PlayerRatingIncrease(PlayerData playerData, int ratingIncrease)
  {
    ClubObjectivesData foundObjective;
    if (!this.ObjectivesList.TryGetObjective(ClubObjectiveSubType.YoungPlayerDevelopment, out foundObjective))
      return;
    ((GrowthObjective) foundObjective).OnPlayerRatingIncrease(playerData, ratingIncrease);
  }
}
