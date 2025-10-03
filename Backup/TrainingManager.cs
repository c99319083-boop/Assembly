// Decompiled with JetBrains decompiler
// Type: TrainingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.Publishing.PromoEvents;
using System;
using System.Collections.Generic;

#nullable disable
public class TrainingManager
{
  public Dictionary<int, global::TrainingPlayer> TrainingPlayer = new Dictionary<int, global::TrainingPlayer>();
  public List<Training.TrainingSession> Sessions = new List<Training.TrainingSession>()
  {
    Training.TrainingSession.AVAILABLE,
    Training.TrainingSession.AVAILABLE,
    Training.TrainingSession.LOCKED,
    Training.TrainingSession.LOCKED,
    Training.TrainingSession.LOCKED,
    Training.TrainingSession.LOCKED,
    Training.TrainingSession.LOCKED
  };
  public static int TrainingCreditStartCost = 50;
  private PlayerRatingCalculator playerRatingCalculator = new PlayerRatingCalculator();

  public bool AtSessionCap => this.SessionCount >= this.SessionCap;

  public int SessionCap
  {
    get => Facilities.GetUpgradeIncrease((byte) 0, Facilities.GetFacilityLevel(Facility.Training));
  }

  public bool ManagerSlotSelected
  {
    get
    {
      return Game.instance.g_trainingManager.ManagerTraitSession != Training.TrainingSession.AVAILABLE && Game.instance.g_trainingManager.ManagerTraitSession != Training.TrainingSession.LOCKED;
    }
  }

  public Training.TrainingSession ManagerTraitSession { get; set; } = Training.TrainingSession.LOCKED;

  public DateTime LastSessionDate { get; set; }

  public int DaysUntilNextTraining
  {
    get => (this.LastSessionDate.AddDays(7.0) - Game.instance.CurrentDate).Days;
  }

  public int SessionCount { get; set; }

  public TrainingReportSummary LastReportSummary { get; set; } = new TrainingReportSummary();

  public List<TrainingPlayerChanges> PlayerChanges { get; set; } = new List<TrainingPlayerChanges>();

  public Dictionary<int, DateTime> ImprovedPlayers { get; set; } = new Dictionary<int, DateTime>();

  public int TrainingCreditCost { get; set; } = 50;

  public bool UsedRewardAd { get; set; }

  public int TotalGameTime { get; set; }

  public float CapacityPen { get; set; }

  public int DebugYouthTraining { get; set; }

  public List<LoanReport> LoanReports { get; set; } = new List<LoanReport>();

  public void ProcessDaily() => this.NormalizeTrainingEffectsForDepartedPlayers();

  public bool HasDrillBeenSelected()
  {
    int num1 = this.SessionCount > 0 ? 1 : 0;
    bool flag = false;
    if (ManagerTraitsController.Instance.UserHasTrait(TraitId.EfficientTraining) && this.ManagerSlotSelected)
      flag = true;
    int num2 = flag ? 1 : 0;
    return (num1 | num2) != 0;
  }

  public void Reset()
  {
    this.Sessions = new List<Training.TrainingSession>()
    {
      Training.TrainingSession.AVAILABLE,
      Training.TrainingSession.AVAILABLE,
      Training.TrainingSession.LOCKED,
      Training.TrainingSession.LOCKED,
      Training.TrainingSession.LOCKED,
      Training.TrainingSession.LOCKED,
      Training.TrainingSession.LOCKED
    };
    this.ManagerTraitSession = Training.TrainingSession.LOCKED;
    this.LastSessionDate = new DateTime();
    this.SessionCount = 0;
    this.LastReportSummary = new TrainingReportSummary();
    this.PlayerChanges = new List<TrainingPlayerChanges>();
    this.ImprovedPlayers = new Dictionary<int, DateTime>();
    TrainingManager.TrainingCreditStartCost = 50;
    this.TrainingCreditCost = 50;
    this.UsedRewardAd = false;
    this.TotalGameTime = 0;
    this.CapacityPen = 0.0f;
    this.DebugYouthTraining = 0;
    this.LoanReports.Clear();
  }

  public void StartLoanReport(int playerID)
  {
    this.LoanReports.Add(new LoanReport(playerID, Game.playerData(playerID).GetRatingPrecise(Game.instance.CurrentDate)));
  }

  public void RemoveLoanReport(int playerID)
  {
    LoanReport loanReport = this.LoanReports.Find((Predicate<LoanReport>) (x => x.PlayerID == playerID));
    if (loanReport == null)
      return;
    this.LoanReports.Remove(loanReport);
  }

  public void RemovePlayer(int playerId)
  {
    if (!this.TrainingPlayer.ContainsKey(playerId))
      return;
    this.TrainingPlayer.Remove(playerId);
  }

  public void TryAddTrainingPlayer(PlayerData playerData)
  {
    if (this.TrainingPlayer.ContainsKey(playerData.Id))
      return;
    Attribs.GetAttributesForDisplay(playerData);
    DateTime dateTime = playerData.IsRespawn ? playerData.RespawnDate : Game.instance.StartDate;
    TimeSpan timeSpan = Game.instance.CurrentDate - dateTime;
    this.TrainingPlayer[playerData.Id] = new global::TrainingPlayer()
    {
      DaysIncrease = (float) timeSpan.Days
    };
    if (!playerData.IsOnLoan || (int) playerData.ClubId == (int) Game.GetCurrentUserClubID())
      return;
    this.StartLoanReport(playerData.Id);
  }

  public static void CalcTotalGameTime()
  {
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID()));
    Game.instance.g_trainingManager.TotalGameTime = (int) leagueFromSeason.GamesPld(Game.GetCurrentUserClubID()) * 90;
  }

  public static void CalcCapacityPen()
  {
    Game.instance.g_trainingManager.CapacityPen = (float) (1.0 + (double) Training.GetCapacityDecrease() / 100.0);
  }

  public static bool HasUsedRewardAd() => Game.instance.g_trainingManager.UsedRewardAd;

  public static void SetUsedRewardAd(bool used)
  {
    Game.instance.g_trainingManager.UsedRewardAd = used;
  }

  public bool IsTrainingAvailable()
  {
    return (Game.instance.g_trainingManager.LastSessionDate.AddDays(7.0) - Game.instance.CurrentDate).Days <= 0;
  }

  public bool SessionAtLimit(Training.TrainingSession selectedSession)
  {
    if (selectedSession == Training.TrainingSession.AVAILABLE)
      return false;
    int num = 0;
    foreach (Training.TrainingSession session in this.Sessions)
    {
      if (session == selectedSession)
        ++num;
    }
    if (Game.instance.g_trainingManager.ManagerTraitSession == selectedSession)
      ++num;
    return num >= (int) TrainingConfig.SessionLimit;
  }

  public void SetDrillsAvailable()
  {
    for (int index = 0; index < this.SessionCap; ++index)
    {
      if (this.Sessions[index] == Training.TrainingSession.LOCKED)
        this.Sessions[index] = Training.TrainingSession.AVAILABLE;
    }
  }

  public void ResetSessions()
  {
    for (int index = 0; index < 10; ++index)
      this.Sessions[index] = index >= 3 ? Training.TrainingSession.LOCKED : Training.TrainingSession.AVAILABLE;
  }

  public static Dictionary<Training.TrainingSession, int> GetIncreaseAmounts()
  {
    Dictionary<Training.TrainingSession, int> increaseAmounts = new Dictionary<Training.TrainingSession, int>()
    {
      {
        Training.TrainingSession.ATTACKING,
        0
      },
      {
        Training.TrainingSession.DEFENDING,
        0
      },
      {
        Training.TrainingSession.GOALKEEPING,
        0
      },
      {
        Training.TrainingSession.TACTICAL,
        0
      },
      {
        Training.TrainingSession.TECHNICAL,
        0
      },
      {
        Training.TrainingSession.PHYSICAL,
        0
      }
    };
    for (int index = 0; index < Game.instance.g_trainingManager.Sessions.Count; ++index)
    {
      Training.TrainingSession session = Game.instance.g_trainingManager.Sessions[index];
      if (increaseAmounts.ContainsKey(session))
        increaseAmounts[session]++;
    }
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.EfficientTraining, out trait) && increaseAmounts.ContainsKey(Game.instance.g_trainingManager.ManagerTraitSession))
      increaseAmounts[Game.instance.g_trainingManager.ManagerTraitSession] += trait.currentTraitLevel;
    return increaseAmounts;
  }

  public int GetFitnessIncrease()
  {
    int fitnessIncrease = 2;
    for (int index = 0; index < Game.instance.g_trainingManager.Sessions.Count; ++index)
      fitnessIncrease += Training.GetSessionFitnessIncrease(Game.instance.g_trainingManager.Sessions[index]);
    if (ManagerTraitsController.Instance.UserHasTrait(TraitId.EfficientTraining) && Game.instance.g_trainingManager.ManagerTraitSession != Training.TrainingSession.AVAILABLE)
      fitnessIncrease += Training.GetSessionFitnessIncrease(Game.instance.g_trainingManager.ManagerTraitSession) * 2;
    if (fitnessIncrease > 10)
      fitnessIncrease = 10;
    if (PromoEventConfig.IsEventActive(EventTypeID.DoubleTraining))
      fitnessIncrease *= 2;
    return fitnessIncrease;
  }

  private void NormalizeTrainingEffectsForDepartedPlayers()
  {
    List<int> intList = (List<int>) null;
    foreach (KeyValuePair<int, global::TrainingPlayer> keyValuePair in this.TrainingPlayer)
    {
      PlayerData playerData = Game.playerData(keyValuePair.Key);
      global::TrainingPlayer trainingPlayer = keyValuePair.Value;
      if (playerData.IsRetired)
      {
        if (intList == null)
          intList = new List<int>();
        intList.Add(playerData.Id);
      }
      else if (!playerData.IsOwnedByManagedClub)
      {
        this.playerRatingCalculator.CalcRating(playerData, Game.instance.CurrentDate);
        float days = (float) (Game.instance.CurrentDate - this.playerRatingCalculator.GetStartDate()).Days;
        trainingPlayer.DaysIncrease = (double) trainingPlayer.DaysIncrease >= (double) days ? Math.Max(trainingPlayer.DaysIncrease - 2f, days) : Math.Min(trainingPlayer.DaysIncrease + 2f, days);
        if ((double) trainingPlayer.DeclineDelay > 0.0)
          trainingPlayer.DeclineDelay = Math.Max(trainingPlayer.DeclineDelay - 1f, 0.0f);
        if ((double) trainingPlayer.DeclineDecrease > 0.0)
          trainingPlayer.DeclineDecrease = Math.Max(trainingPlayer.DeclineDecrease - 1f, 0.0f);
        if (MathSM.NearlyEqual(trainingPlayer.DaysIncrease, days) && (double) trainingPlayer.DeclineDecrease <= 0.0 && (double) trainingPlayer.DeclineDelay <= 0.0)
        {
          if (intList == null)
            intList = new List<int>();
          intList.Add(playerData.Id);
        }
      }
    }
    if (intList == null)
      return;
    foreach (int key in intList)
      this.TrainingPlayer.Remove(key);
  }
}
