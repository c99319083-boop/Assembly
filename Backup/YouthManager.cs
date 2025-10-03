// Decompiled with JetBrains decompiler
// Type: YouthManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class YouthManager
{
  public List<YouthPlayer> CurrentIntakePlayers = new List<YouthPlayer>();
  public List<int> SignedYouthPlayers = new List<int>();
  public int YouthThisIntake;
  public int NextTemporaryPlayerId = -1;
  public DateTime NextYouthIntakeDate;
  public Dictionary<int, PredictedPotential> YouthPlayerPredictions = new Dictionary<int, PredictedPotential>();

  public int NewPromotedYouthPlayers { get; set; }

  public bool ReachedPerIntakeCap
  {
    get => this.YouthThisIntake >= YouthAcademy.GetCurrentPerIntakeAmount();
  }

  private bool IntakeContainsId(int playerId)
  {
    for (int index = 0; index < this.CurrentIntakePlayers.Count; ++index)
    {
      if (this.CurrentIntakePlayers[index].PlayerId == playerId)
        return true;
    }
    return false;
  }

  public int GetNextTemporaryPlayerId() => --this.NextTemporaryPlayerId;

  public bool IsTemporaryPlayerId(int playerId) => playerId <= 0;

  public void SignYouthPlayer(YouthPlayer player)
  {
    this.IncrementYouthSigningObjective();
    int id = player.PlayerData.Id;
    this.PromoteYouthPlayer(player.PlayerData);
    this.SignedYouthPlayers.Add(player.PlayerId);
    ++this.YouthThisIntake;
    this.CurrentIntakePlayers.Remove(player);
    PredictedPotential playerPrediction = this.YouthPlayerPredictions[id];
    this.YouthPlayerPredictions.Remove(id);
    this.YouthPlayerPredictions.Add(player.PlayerId, playerPrediction);
    EventManager.Instance.Trigger<OnSignYouthPlayerEvent>(new OnSignYouthPlayerEvent(player));
  }

  private void IncrementYouthSigningObjective()
  {
    Game.instance.ManagedClubProfile.CheckSignPlayersObjective(ClubObjectiveSubType.SignYoungPlayersShort);
    Game.instance.ManagedClubProfile.CheckSignPlayersObjective(ClubObjectiveSubType.SignYoungPlayersLong);
  }

  public void ClearPreviousYouthIntake()
  {
    this.CurrentIntakePlayers.RemoveAll((Predicate<YouthPlayer>) (p => p.IsAvailableToSign && p.AvailableToSignDate != Game.instance.CurrentDate));
    List<int> intList = new List<int>();
    foreach (int key in this.YouthPlayerPredictions.Keys)
    {
      if (!this.IntakeContainsId(key))
      {
        bool flag = false;
        if (this.IsTemporaryPlayerId(key))
          flag = true;
        else if (Game.playerData(key).Age > 22 || Facilities.GetFacilityLevel(Facility.Scouting) > Facilities.GetFacilityLevel(Facility.YouthAcademy))
          flag = true;
        if (flag)
          intList.Add(key);
      }
    }
    foreach (int key in intList)
      this.YouthPlayerPredictions.Remove(key);
  }

  public bool IsPlayerInYouthAcademy(int playerID) => this.SignedYouthPlayers.Contains(playerID);

  public void GenerateYouthIntake()
  {
    this.GenerateYouthPlayers(YouthAcademy.GetCurrentIntakeSize(), this.NextYouthIntakeDate);
  }

  public void ProcessYouthIntake()
  {
    if (!(this.NextYouthIntakeDate.Date <= Game.instance.CurrentDate))
      return;
    this.ClearPreviousYouthIntake();
    if (this.CurrentIntakePlayers.Count == 0)
      this.GenerateYouthIntake();
    int num = YouthAcademy.GetCurrentYouthIntakeWeeks() * 7;
    this.NextYouthIntakeDate = Game.instance.g_youthManager.NextYouthIntakeDate.AddDays((double) num);
    this.GenerateYouthIntake();
    this.YouthThisIntake = 0;
    AnalyticsController.LogEvent("youthIntake");
    TasklistManager.CreateTask(TaskType.YouthIntake, true, 63 /*0x3F*/);
  }

  private void GenerateYouthPlayers(int amountToGenerate, DateTime availableToSignDate)
  {
    Random rand = new Random();
    CountryAssociationID countryDataId = Game.CurrentUserClubData.CountryDataId;
    for (int index = 0; index < amountToGenerate; ++index)
      this.GenerateYouthPlayer(rand, countryDataId, availableToSignDate);
  }

  private void GenerateYouthPlayer(
    Random rand,
    CountryAssociationID userNationality,
    DateTime availableToSignDate)
  {
    PlayerData randomPlayer = Game.instance.g_PlayerData.RandomPlayer;
    byte youthPotential = PlayerRespawnController.GenerateYouthPotential();
    CountryAssociationID nationality = PlayerRespawnController.GetYouthAcademyRespawnNationality((int) youthPotential, randomPlayer.Position);
    if (nationality <= ~CountryAssociationID.Undefined)
      nationality = userNationality;
    RGYBCode colourForYouth = PlayerRespawnController.GetColourForYouth();
    PlayerData playerData = PlayerRespawnController.RespawnYouthPlayerForClub(randomPlayer, rand.Next(16 /*0x10*/, 18), nationality, youthPotential, colourForYouth);
    playerData.Id = this.GetNextTemporaryPlayerId();
    this.CurrentIntakePlayers.Add(new YouthPlayer(playerData, availableToSignDate));
    this.CreatePredictionsForPlayer(playerData);
  }

  public void CreatePredictionsForPlayer(PlayerData playerData)
  {
    PredictedPotential youth = new PredictedPotential();
    this.SetPotentialRange(playerData, youth);
    this.YouthPlayerPredictions.Add(playerData.Id, youth);
  }

  public void SetPotentialRange(PlayerData playerData, PredictedPotential youth)
  {
    PlayerRatingEstimateRange potentialRangePrediction = PlayerRatingEstimation.Create(ClubFacility.YouthAcademy).GetPotentialRangePrediction(playerData);
    youth.Lower = Math.Max(playerData.DisplayRating, potentialRangePrediction.LowerRange);
    youth.Upper = Math.Min(potentialRangePrediction.UpperRange, 99);
  }

  private void PromoteYouthPlayer(PlayerData playerData)
  {
    int id = playerData.Id;
    PlayerRespawnController.RegisterYouthAcademySigning(playerData);
    if (playerData.Id == -1)
      return;
    short currentUserClubId = Game.GetCurrentUserClubID();
    if (Game.instance.managedClub == null || Game.instance.managedClub.Length == 0)
      return;
    ManagedClub managedClub = Game.instance.managedClub[Game.instance.g_currUser];
    playerData.SetReserveTeam();
    playerData.RemoveFromShortList();
    playerData.ClubId = currentUserClubId;
    Club club = Game.instance.g_ClubData[(int) currentUserClubId];
    club.squad.AddPlayer(playerData, eSquadAction.Respawned);
    playerData.Contract.Generate(playerData, club);
    playerData.SquadStatus = ePlayerSquadStatus.Youngster;
    PlayerStatusInfo.Init(managedClub.PlayerStatus, playerData, (byte) 0, false);
  }
}
