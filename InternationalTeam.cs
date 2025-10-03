// Decompiled with JetBrains decompiler
// Type: InternationalTeam
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalTeam
{
  public const int MaxSquadSize = 25;
  public const int MinSquadSize = 18;
  public const int MinKeeperCount = 3;
  public InternationalTeam.CompetitionResult CurrentExpectation = InternationalTeam.CompetitionResult.NONE;

  public CountryAssociationID AssociationID { get; set; }

  public CountryData CountryData => Game.countryData(this.AssociationID);

  public string Name => this.CountryData.Name;

  public string ShortName { get; set; } = "";

  public string Code => this.CountryData.Code;

  public Continent ContinentID => this.CountryData.ContinentId;

  public int FormationID { get; set; }

  public byte TacklingStyle { get; set; }

  public byte Mentality { get; set; }

  public byte PassingStyleID { get; set; }

  public byte AttackingStyle { get; set; }

  public byte TempoID { get; set; }

  public byte PressingID { get; set; }

  public int ManagerID { get; set; }

  public InternationalManager Manager
  {
    get
    {
      return InternationalController.Instance.ManagerController.CreateOrGetManager(Game.managerData(this.ManagerID));
    }
  }

  public int Rating => this.Squad.AverageRating;

  public string HomeColour1 { get; set; }

  public string HomeColour2 { get; set; }

  public string AwayColour2 { get; set; }

  public string AwayColour1 { get; set; }

  public int KitID { get; set; }

  public int AwayKitID { get; set; }

  public int StadiumID { get; set; }

  public int CreditCost
  {
    get
    {
      return (int) (Math.Pow((double) this.Rating / 99.0, 5.0) * Math.Pow((double) InternationalController.AverageInternationalRating / 99.0, 5.0) * 1000.0).Round(5);
    }
  }

  internal PhotoFileURL photoFile { get; set; } = new PhotoFileURL();

  public string LogoFilename
  {
    get => this.photoFile.PhotoFileName;
    set => this.photoFile.PhotoFileName = value;
  }

  public PlayerSquad Squad { get; set; } = new PlayerSquad(GameMode.International);

  public SquadReportData SquadReportData => new SquadReportData(this);

  public double SquadValue => (double) this.Squad.TotalValue;

  public int SquadSize => this.Squad.Players.Count;

  public long AverageSquadValue => this.Squad.AverageSquadValue;

  public int AverageAge
  {
    get
    {
      int num = 0;
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.Squad.Players)
        num += player.Age;
      return (int) Math.Round((Decimal) num / (Decimal) this.Squad.Players.Count, 0, MidpointRounding.AwayFromZero);
    }
  }

  public byte AverageRating
  {
    get
    {
      float num1 = 0.0f;
      float a = 60f;
      if (this.Squad.Players.Count > 0)
      {
        int count = this.Squad.Players.Count;
        int num2 = Math.Min(count, 11);
        bool flag = Game.instance.CurrentManagedInternationalTeam != null && this.AssociationID == Game.instance.CurrentManagedInternationalTeam.AssociationID;
        for (int index = 1; index <= num2; ++index)
        {
          if (flag)
            num1 += (float) this.Squad.Players[count - index].GetRating();
          else
            num1 += (float) this.Squad.Players[count - index].CacheRating;
        }
        a = num1 / (float) num2;
      }
      return (byte) Math.Round((double) a);
    }
  }

  public DateTime SquadSelectionLockedEnd { get; set; } = DateTime.MinValue;

  public DateTime InternationalDutyEnd { get; set; } = DateTime.MinValue;

  public bool IsSquadSelectionLocked => Game.instance.CurrentDate < this.SquadSelectionLockedEnd;

  public bool IsOnInternationalDuty => Game.instance.CurrentDate < this.InternationalDutyEnd;

  public void LoadNamePack(string shortName, string imageUrl)
  {
    this.ShortName = shortName;
    this.LogoFilename = imageUrl;
  }

  public List<Fixture> GetFixturesBetween(DateTime dateStart, DateTime dateEnd)
  {
    List<Fixture> fixturesBetween = new List<Fixture>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (!(fixtureSet.Date < dateStart) && !(fixtureSet.Date > dateEnd))
      {
        foreach (Fixture fixture in fixtureSet.Fixtures)
        {
          if (fixture.IsInternationalMode && fixture.IsForSpecificTeam((short) this.AssociationID))
            fixturesBetween.Add(fixture);
        }
      }
    }
    return fixturesBetween;
  }

  public int NumFixturesBetween(DateTime dateStart, DateTime dateEnd)
  {
    int num = 0;
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (!(fixtureSet.Date < dateStart) && !(fixtureSet.Date > dateEnd))
      {
        foreach (Fixture fixture in fixtureSet.Fixtures)
        {
          if (fixture.IsInternationalMode && fixture.IsForSpecificTeam((short) this.AssociationID))
            ++num;
        }
      }
    }
    return num;
  }

  public void BuildSquad()
  {
    InternationalPlayerIdList internationalPlayerIdList = new InternationalPlayerIdList();
    Fixture internationalTeam = Game.instance.g_season.Schedule.GetNextFixtureForInternationalTeam(this.AssociationID);
    List<PlayerData> source = PlayerList.AvailablePlayersForAssoc(this.AssociationID, internationalTeam);
    foreach (RequiredSquadPosition requiredSquadPosition in FormationData.Formations[this.FormationID].SquadPositions.RequiredSquadPositions)
    {
      RequiredSquadPosition squadPosition = requiredSquadPosition;
      internationalPlayerIdList.AddRange(source.Where<PlayerData>((Func<PlayerData, bool>) (x => ((PlayerPosition) x.Position & squadPosition.Position) > PlayerPosition.None)).Take<PlayerData>(squadPosition.Count));
    }
    foreach (PlayerData playerData in source)
    {
      if (internationalPlayerIdList.RequiresPlayers)
        internationalPlayerIdList.Add(playerData);
      else
        break;
    }
    if (internationalPlayerIdList.RequiresPlayers)
    {
      foreach (PlayerData playerData in PlayerList.AvailablePlayersForAssoc(this.AssociationID, internationalTeam, true))
      {
        if (internationalPlayerIdList.RequiresPlayers)
          internationalPlayerIdList.Add(playerData);
        else
          break;
      }
    }
    Span<int> span1 = stackalloc int[this.Squad.Players.Count];
    for (int index = 0; index < this.Squad.Players.Count; ++index)
      span1[index] = this.Squad.Players[index].Id;
    Span<int> span2 = span1;
    for (int index = 0; index < span2.Length; ++index)
    {
      int playerId = span2[index];
      if (!internationalPlayerIdList.List.Contains(playerId))
        this.Squad.RemovePlayer(Game.playerData(playerId), eSquadAction.Ignore);
    }
    foreach (int playerId in internationalPlayerIdList.List)
    {
      PlayerData playerData = Game.playerData(playerId);
      if (!this.Squad.Players.Contains(playerData))
      {
        this.Squad.AddPlayer(playerData, eSquadAction.Ignore);
        InternationalController.Instance.PlayerController.CreatePlayerIfNeeded(playerId);
      }
    }
  }

  public void BuildSquadIfNeeded()
  {
    if (this.AssociationID == Game.instance.CurrentManagedAssociationId || this.Squad.Players.Count >= 25)
      return;
    this.BuildSquad();
  }

  public void BuildSquadIfNeeded(Fixture fixture)
  {
    this.BuildSquadIfNeeded();
    if (this.HasEnoughPlayersAvailableForMatch(fixture) || this.AssociationID == Game.instance.CurrentManagedAssociationId)
      return;
    this.BuildSquad();
  }

  public void HireManager(InternationalManager manager) => this.ManagerID = manager.ManagerID;

  public Fixture NextFixure
  {
    get => Game.instance.g_season.Schedule.GetNextFixtureForInternationalTeam(this.AssociationID);
  }

  public List<PlayerSuspension> GetSuspendedPlayers()
  {
    List<PlayerSuspension> suspendedPlayers = new List<PlayerSuspension>();
    Fixture nextFixure = this.NextFixure;
    if ((object) nextFixure != null && nextFixure.CompetitionID != CompetitionID.UefaChampionsLeague)
    {
      PlayerSuspensions suspensions = Game.instance.g_competitions[nextFixure.CompetitionID].Suspensions;
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.Squad.Players)
      {
        int num;
        if (suspensions.MatchBan.TryGetValue(player.Id, out num))
          suspendedPlayers.Add(new PlayerSuspension()
          {
            Player = player,
            BanLength = num
          });
      }
    }
    return suspendedPlayers;
  }

  public InternationalPlayer GetPlayerWithHighestStat(StatType statType, out int highestStatRecord)
  {
    InternationalPlayer playerWithHighestStat = (InternationalPlayer) null;
    highestStatRecord = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.Squad.Players)
    {
      InternationalPlayer internationalPlayer;
      if (InternationalController.Instance.PlayerController.TryGet(player, out internationalPlayer))
      {
        int stat = internationalPlayer.GetStat(statType);
        if (stat > highestStatRecord)
        {
          highestStatRecord = stat;
          playerWithHighestStat = internationalPlayer;
        }
      }
    }
    return playerWithHighestStat;
  }

  public bool HasEnoughPlayersAvailableForMatch(Fixture fixture)
  {
    return this.Squad.PlayersAvailableForNextMatchInternational(fixture) >= 18;
  }

  public int GetManagerId()
  {
    if (Game.CurrentUserClubAssociationID == this.AssociationID)
      return 0;
    return this.ManagerID <= 0 ? -1 : this.ManagerID;
  }

  public bool CurrentlyInComp() => this.CurrentCompetition() != null;

  public Competition CurrentCompetition()
  {
    foreach (Competition comp in Game.instance.g_competitions.Values)
    {
      if (this.IsCompSuitable(comp) && Game.instance.CurrentDate >= comp.StartDate && Game.instance.CurrentDate <= comp.EndDate)
        return comp;
    }
    return (Competition) null;
  }

  public Competition NextCompetition()
  {
    Competition competition = (Competition) null;
    foreach (Competition comp in Game.instance.g_competitions.Values)
    {
      if (this.IsCompSuitable(comp) && comp.StartDate > Game.instance.CurrentDate && (competition == null || comp.StartDate < competition.StartDate))
        competition = comp;
    }
    return competition;
  }

  public bool TryGetCurrentOrNextCompetition(out Competition competition)
  {
    competition = this.CurrentCompetition();
    if (competition == null)
      competition = this.NextCompetition();
    return competition != null;
  }

  public Competition CurrentOrNextCompetition()
  {
    return this.CurrentCompetition() ?? this.NextCompetition();
  }

  private bool IsCompSuitable(Competition comp)
  {
    return comp.Mode == GameMode.International && comp.ClubIDs.Contains((short) this.AssociationID);
  }

  public void ProcessCompRemoval(InternationalTeam.CompetitionResult result)
  {
    if (InternationalManagerController.IsManagerIDValid(this.ManagerID))
      this.Manager.CompEndCheck(result);
    this.InternationalDutyEnd = Game.instance.CurrentDate.AddDays(1.0);
    this.SquadSelectionLockedEnd = Game.instance.CurrentDate.AddDays(1.0);
  }

  public enum CompetitionResult
  {
    WIN,
    FINAL,
    SEMI,
    QUARTER,
    R16,
    GROUP,
    NONE,
  }
}
