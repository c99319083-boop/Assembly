// Decompiled with JetBrains decompiler
// Type: Team
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System;
using System.Collections.Generic;

#nullable disable
public class Team
{
  public const byte PickStrongest = 0;
  public const byte PickNormal = 1;
  public const byte PickRest = 2;
  public const byte PickRestAll = 3;
  public const byte AimDraw = 0;
  public const byte AimWin = 1;
  public const byte AimMustWin = 2;
  public const byte AimGivenUp = 3;
  public const byte Winning = 0;
  public const byte Drawing = 1;
  public const byte Losing = 2;
  public static short[][] AimsDrawOk = new short[4][]
  {
    new short[3]{ (short) -1, (short) 0, (short) 0 },
    new short[3]{ (short) -1, (short) 0, (short) 0 },
    new short[3]{ (short) -2, (short) -1, (short) 1 },
    new short[3]{ (short) -2, (short) -1, (short) 1 }
  };
  public static short[][] AimsWin = new short[4][]
  {
    new short[3],
    new short[3],
    new short[3]{ (short) 0, (short) 0, (short) 1 },
    new short[3]{ (short) -1, (short) 1, (short) 1 }
  };
  public static short[][] AimsMustWin = new short[4][]
  {
    new short[3]{ (short) 0, (short) 1, (short) 1 },
    new short[3]{ (short) 0, (short) 1, (short) 2 },
    new short[3]{ (short) 0, (short) 2, (short) 2 },
    new short[3]{ (short) 0, (short) 2, (short) 2 }
  };

  public static void LoadInternationalTeam(
    Team team,
    int teamIndex,
    short teamID,
    bool quickLoad,
    int strength,
    int aim,
    eCompetitionType fixtureCompType,
    CompetitionID fixtureCompID,
    int oppTeamRatingDiff)
  {
    team.TeamType = 1;
    team.teamID = teamID;
    team.aim = aim;
    ManagedAssociation managedAssociation = InternationalController.Instance.ManagedAssociation;
    if ((CountryAssociationID) teamID == Game.instance.CurrentManagedAssociationId && !App.debugAutoPickTeam)
    {
      Team.LoadManagedTeamTactics(team, managedAssociation.CurrentTactics);
    }
    else
    {
      team.formationid = (byte) Game.GetInternationalTeam((int) teamID).FormationID;
      Team.TryPickCounterFormation(team, oppTeamRatingDiff);
      Team.PickInternationalTeam(team, (int) team.formationid, strength, fixtureCompType, fixtureCompID);
      Team.PickInternationalTactics(team, teamIndex, quickLoad, oppTeamRatingDiff);
      Team.PickPlayerRoles(team);
    }
  }

  public static void PickInternationalTeam(
    Team team,
    int formationId,
    int strength,
    eCompetitionType compType,
    CompetitionID compId,
    bool ignoreAvailability = false)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) team.teamID);
    CountryAssociationID associationId = internationalTeam.AssociationID;
    List<int> intList = new List<int>(internationalTeam.Squad.Players.Count);
    internationalTeam.Squad.Players.AddPlayerIdsTo(intList);
    List<int> unfitPlayers = new List<int>();
    if (!ignoreAvailability)
    {
      for (int index = intList.Count - 1; index >= 0; --index)
      {
        InternationalPlayer orGetPlayer = InternationalController.Instance.PlayerController.CreateOrGetPlayer(Game.playerData(intList[index]));
        if (orGetPlayer.IsInjured || orGetPlayer.IsSuspended(associationId, compType, compId))
          intList.Remove(orGetPlayer.ID);
        else if (orGetPlayer.Fitness < (byte) 70)
          unfitPlayers.Add(intList[index]);
      }
    }
    bool restKeeper = strength == 3;
    team.PickTeamFromPlayerList(intList, formationId, strength, restKeeper, unfitPlayers);
  }

  public static void PickInternationalTactics(
    Team team,
    int tmix,
    bool quickload,
    int oppTeamRatingDiff)
  {
    Team.PickInternationalTacticsTeamInstructions(team);
    Team.SetPlyInstructions(team, Game.GetInternationalTeam((int) team.teamID).Squad);
    Team.PickTactics(team, tmix, quickload, oppTeamRatingDiff);
  }

  private static void PickInternationalTacticsTeamInstructions(Team team)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) team.teamID);
    team.tacklingstyle = (byte) ((uint) internationalTeam.TacklingStyle + 1U);
    team.mentality = (byte) ((uint) internationalTeam.Mentality + 1U);
    team.passingstyleid = (byte) ((uint) internationalTeam.PassingStyleID + 1U);
    team.attackingstyle = (byte) ((uint) internationalTeam.AttackingStyle + 1U);
    team.tempoid = (byte) ((uint) internationalTeam.TempoID + 1U);
    team.pressingid = (byte) ((uint) internationalTeam.PressingID + 1U);
  }

  public bool IsInternationalMode => this.TeamType == 1;

  public bool IsClubMode => this.TeamType == 0;

  public int TeamType { get; set; }

  public short teamID { get; set; }

  public int aim { get; set; }

  public int[] lineup { get; set; }

  public byte[] plyrating { get; set; }

  public List<PlayerData> teamPlayers { get; set; } = new List<PlayerData>();

  public byte formationid { get; set; }

  public byte tacklingstyle { get; set; }

  public byte mentality { get; set; }

  public byte passingstyleid { get; set; }

  public byte attackingstyle { get; set; }

  public byte tempoid { get; set; }

  public byte pressingid { get; set; }

  public bool counterattack { get; set; }

  public bool menbehindball { get; set; }

  public bool tightmarking { get; set; }

  public bool playoffside { get; set; }

  public bool useplaymaker { get; set; }

  public bool usetargetman { get; set; }

  public byte captain { get; set; }

  public byte penaltytaker { get; set; }

  public byte deadballtakerleft { get; set; }

  public byte deadballtakerright { get; set; }

  public byte cornertakerleft { get; set; }

  public byte cornertakerright { get; set; }

  public byte playmaker { get; set; }

  public byte targetman { get; set; }

  public byte width { get; set; }

  public byte backline { get; set; }

  public byte creativity { get; set; }

  public byte formationFluidity { get; set; }

  public byte workrate { get; set; }

  public byte timeWasting { get; set; }

  public bool sweeperKeeper { get; set; }

  public byte attforwards { get; set; }

  public byte attmidfielders { get; set; }

  public byte attwingers { get; set; }

  public byte attbuildUpPlay { get; set; }

  public int[] plyrinst { get; set; }

  public int[] playerRoles { get; set; }

  public Team()
  {
    this.lineup = new int[18];
    this.plyrating = new byte[18];
    this.plyrinst = new int[11];
    this.playerRoles = new int[11];
    this.Initialise();
  }

  private void Initialise()
  {
    this.teamID = (short) -1;
    this.aim = 1;
    this.formationid = (byte) 0;
    this.tacklingstyle = (byte) 3;
    this.mentality = (byte) 3;
    this.passingstyleid = (byte) 2;
    this.attackingstyle = (byte) 1;
    this.tempoid = (byte) 2;
    this.pressingid = (byte) 2;
    this.counterattack = false;
    this.menbehindball = false;
    this.tightmarking = false;
    this.playoffside = false;
    this.useplaymaker = false;
    this.usetargetman = false;
    this.captain = (byte) 0;
    this.penaltytaker = (byte) 0;
    this.deadballtakerleft = (byte) 0;
    this.cornertakerleft = (byte) 0;
    this.playmaker = (byte) 0;
    this.targetman = (byte) 0;
    this.width = (byte) 2;
    this.backline = (byte) 2;
    this.creativity = (byte) 2;
    this.attforwards = (byte) 1;
    this.attmidfielders = (byte) 1;
    this.attwingers = (byte) 1;
    this.formationFluidity = (byte) 2;
    this.attbuildUpPlay = (byte) 2;
    this.timeWasting = (byte) 2;
    this.workrate = (byte) 2;
    this.sweeperKeeper = false;
  }

  public void InitialiseForClub(short clubId)
  {
    this.Initialise();
    this.teamID = clubId;
    if (!this.PickBestTeamIgnoreAvailability(Game.clubData(clubId)))
      return;
    this.BuildTeamPlayerDataList();
  }

  public static byte PickFormation(short clubId)
  {
    return Game.instance.g_ClubData[(int) clubId].TeamFormation;
  }

  public static byte GetCounterFormation(byte formationId, bool attacking)
  {
    if (attacking)
    {
      switch (formationId)
      {
        case 0:
        case 15:
        case 20:
          return 19;
        case 4:
          return 16 /*0x10*/;
        case 6:
          return 23;
        default:
          return 1;
      }
    }
    else
    {
      switch (formationId)
      {
        case 0:
        case 1:
        case 2:
        case 3:
        case 4:
          if (formationId <= (byte) 1 || formationId != (byte) 4)
            goto case 12;
          goto case 16 /*0x10*/;
        case 12:
        case 13:
        case 14:
        case 15:
        case 17:
        case 18:
        case 20:
          return 2;
        case 16 /*0x10*/:
          return 6;
        case 19:
          return 0;
        default:
          if (formationId == (byte) 23 || formationId == (byte) 27)
            goto case 16 /*0x10*/;
          goto case 12;
      }
    }
  }

  internal FormationHelper FormationHelper
  {
    get => FormationHelperFactory.GetFormationHelper(this.formationid);
  }

  public int AverageAge
  {
    get
    {
      int num = 0;
      foreach (PlayerData teamPlayer in this.teamPlayers)
        num += teamPlayer.Age;
      return num / 11;
    }
  }

  public int AverageRating
  {
    get
    {
      int num = 0;
      foreach (PlayerData teamPlayer in this.teamPlayers)
        num += (int) teamPlayer.CacheRating;
      return num / 11;
    }
  }

  public int AverageValue => this.Value / 11;

  public int Value
  {
    get
    {
      long num = 0;
      foreach (PlayerData teamPlayer in this.teamPlayers)
        num += (long) teamPlayer.Value;
      return (int) num;
    }
  }

  public bool PickBestTeamIgnoreAvailability(Club clubData)
  {
    if (!this.CanSetBestTeamIgnoringAvailability(clubData.squad))
      return false;
    this.teamID = clubData.ID;
    this.aim = 1;
    this.formationid = clubData.TeamFormation;
    this.PickClubTeam(clubData, (int) this.formationid, 0, eCompetitionType.None, CompetitionID.None, false, true);
    return true;
  }

  private bool CanSetBestTeamIgnoringAvailability(PlayerSquad clubPlayers)
  {
    int num1 = 0;
    int num2 = 0;
    for (int key = 0; key < clubPlayers.Count; ++key)
    {
      if (clubPlayers[key].IsGoalKeeper)
        ++num1;
      else
        ++num2;
    }
    return num1 > 0 && num2 >= 18;
  }

  public void PickClubTeam(Club club, int formationid, int strength = 0)
  {
    this.PickClubTeam(club, formationid, strength, eCompetitionType.None, CompetitionID.None, false);
  }

  public void PickClubTeam(
    Club club,
    int formationid,
    int strength,
    eCompetitionType compType,
    CompetitionID compID,
    bool justFirstTeam,
    bool ignoreAvailability = false)
  {
    CountryAssociationID associationId = club.AssociationId;
    List<int> intList = new List<int>(club.squad.Players.Count);
    if (justFirstTeam)
    {
      for (int index = 0; index < club.squad.Players.Count; ++index)
      {
        PlayerData player = club.squad.Players[index];
        if (player.GetFirstTeam())
          intList.Add(player.Id);
      }
    }
    else
      club.squad.Players.AddPlayerIdsTo(intList);
    List<int> unfitPlayers = new List<int>();
    if (!ignoreAvailability)
    {
      for (int index = intList.Count - 1; index >= 0; --index)
      {
        PlayerData playerData = Game.playerData(intList[index]);
        if (playerData.IsInjured || playerData.IsSuspended(associationId, compType, compID) || playerData.IsAbsentFromSquad || playerData.IsOnInternationalDuty)
          intList.Remove(playerData.Id);
        else if (playerData.Fitness < (byte) 70)
          unfitPlayers.Add(intList[index]);
      }
    }
    bool restKeeper = strength == 3 || compType == eCompetitionType.Cup;
    this.PickTeamFromPlayerList(intList, formationid, strength, restKeeper, unfitPlayers);
  }

  public void PickTeamFromPlayerList(
    List<int> players,
    int formationId,
    int strength,
    bool restKeeper,
    List<int> unfitPlayers)
  {
    int num1 = Math.Min(18, players.Count);
    players.Sort((Comparison<int>) ((a, b) =>
    {
      PlayerData playerData1 = Game.instance.g_PlayerData[a];
      PlayerData playerData2 = Game.instance.g_PlayerData[b];
      if ((int) playerData2.CacheRating < (int) playerData1.CacheRating)
        return 1;
      return (int) playerData1.CacheRating < (int) playerData2.CacheRating ? -1 : playerData1.DateOfBirth.Year.CompareTo(playerData2.DateOfBirth.Year);
    }));
    int count = players.Count;
    byte[] numArray = new byte[count];
    for (int index = 0; index < count; ++index)
      numArray[index] = Game.instance.g_PlayerData[players[index]].CacheRating;
    Span<PlayerPosition> span = stackalloc PlayerPosition[num1];
    int index1;
    for (index1 = 0; index1 < 11; ++index1)
    {
      span[index1] = (PlayerPosition) FormationHelperFactory.GetFormationHelper((byte) formationId).LineupPositions[index1];
      this.lineup[index1] = -1;
      this.plyrating[index1] = (byte) 0;
    }
    span[index1] = PlayerPosition.GK;
    this.lineup[index1] = -1;
    this.plyrating[index1] = (byte) 0;
    for (int index2 = index1 + 1; index2 < num1; ++index2)
    {
      ref PlayerPosition local = ref span[index2];
      int unmatchedValue = index2 % 3;
      PlayerPosition playerPosition;
      switch (unmatchedValue)
      {
        case 0:
          playerPosition = PlayerPosition.Def;
          break;
        case 1:
          playerPosition = PlayerPosition.AnyMid;
          break;
        case 2:
          playerPosition = PlayerPosition.AnyFwd;
          break;
        default:
          // ISSUE: reference to a compiler-generated method
          \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) unmatchedValue);
          break;
      }
      local = playerPosition;
      this.lineup[index2] = -1;
      this.plyrating[index2] = (byte) 0;
    }
    int num2;
    int num3;
    switch (strength)
    {
      case 1:
        num2 = 5;
        num3 = 3;
        break;
      case 2:
        num2 = 3;
        num3 = 5;
        break;
      case 3:
        num2 = 1;
        num3 = 14;
        break;
      default:
        num2 = 9999;
        num3 = 0;
        break;
    }
    int num4 = 0;
    int index3 = count - 1;
    Game.instance.Random.SetSeed(Game.instance.CurrentDate.DayOfYear);
    while (num4 < num1 && index3 != 0)
    {
      int index4 = 0;
      PlayerData playerData = Game.playerData(players[index3]);
      int preferredPosition = playerData.PreferredPosition;
      int position = playerData.Position;
      if (playerData.IsGoalKeeper)
      {
        if (restKeeper)
        {
          restKeeper = false;
          --index3;
          continue;
        }
      }
      else if (num3 > 0 && Game.instance.Random.GetRand() % num2 == 0)
      {
        --num3;
        --index3;
        continue;
      }
      if (!unfitPlayers.Contains(players[index3]))
      {
        for (int index5 = 0; index5 < num1; ++index5)
        {
          if (((PlayerPosition) position & span[index5]) != PlayerPosition.None && this.lineup[index5] == -1)
          {
            if (preferredPosition > 0)
            {
              if (((PlayerPosition) preferredPosition & span[index5]) != PlayerPosition.None)
              {
                this.lineup[index5] = players[index3];
                this.plyrating[index5] = numArray[index3];
                ++num4;
                break;
              }
              if (index4 == 0)
                index4 = index5;
            }
            else
            {
              this.lineup[index5] = players[index3];
              this.plyrating[index5] = numArray[index3];
              ++num4;
              break;
            }
          }
          if (index5 == 10 && index4 != 0)
          {
            this.lineup[index4] = players[index3];
            this.plyrating[index4] = numArray[index3];
            ++num4;
            break;
          }
        }
      }
      --index3;
    }
    int index6 = -1;
    while (++index6 < num1)
    {
      if (this.lineup[index6] == -1)
      {
        int index7 = count;
        while (index7-- > 0)
        {
          int index8 = Array.IndexOf<int>(this.lineup, players[index7]);
          if ((index8 == -1 || index6 < 11 && index8 >= 11) && ((PlayerPosition) Game.playerData(players[index7]).Position & span[index6]) != PlayerPosition.None)
          {
            this.lineup[index6] = players[index7];
            this.plyrating[index6] = numArray[index7];
            if (index8 != -1)
            {
              this.lineup[index8] = -1;
              this.plyrating[index8] = (byte) 0;
              break;
            }
            break;
          }
        }
      }
    }
    int index9 = -1;
    while (++index9 < num1)
    {
      if (this.lineup[index9] == -1)
      {
        int index10 = count;
        while (index10-- > 0)
        {
          int index11 = Array.IndexOf<int>(this.lineup, players[index10]);
          if (index11 == -1 || index9 < 11 && index11 >= 11)
          {
            bool isGoalKeeper = Game.playerData(players[index10]).IsGoalKeeper;
            if (index9 == 0 & isGoalKeeper || index9 != 0 && !isGoalKeeper)
            {
              this.lineup[index9] = players[index10];
              this.plyrating[index9] = numArray[index10];
              if (index11 != -1)
              {
                this.lineup[index11] = -1;
                this.plyrating[index11] = (byte) 0;
                break;
              }
              break;
            }
          }
        }
      }
    }
    int length = this.lineup.Length;
    int index12 = count;
    while (length-- > 0)
    {
      if (this.lineup[length] == -1)
      {
        while (index12-- > 0)
        {
          if (Array.IndexOf<int>(this.lineup, players[index12]) == -1)
          {
            this.lineup[length] = players[index12];
            this.plyrating[length] = numArray[index12];
            break;
          }
        }
      }
    }
    for (int index13 = 0; index13 < num1; ++index13)
    {
      Game.playerData(this.lineup[index13]);
      if (index13 != 0)
        ;
    }
  }

  public static int PickBestReplacementPlayer(PlayerData removedPlayerData)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    int position1 = removedPlayerData.FavouredPosition();
    int position2 = removedPlayerData.Position;
    int num1 = -1;
    int num2 = -1;
    int num3 = 0;
    int num4 = 0;
    int basicPositionMask = Helpers.GetPlayerBasicPositionMask(position1);
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      int num5 = Array.IndexOf<int>(currentManagedClub.currentTactics.lineUp, player.Id);
      if (num5 == -1 || num5 >= 11)
        playerDataList.Add(player);
    }
    for (int index = 0; index < playerDataList.Count; ++index)
    {
      PlayerData playerData = playerDataList[index];
      if ((playerData.IsFirstTeam || basicPositionMask == 1) && removedPlayerData.Id != playerData.Id)
      {
        int rating = (int) playerData.Rating;
        int position3 = playerData.Position;
        if ((position1 & position3) != 0)
        {
          if (rating >= num4)
          {
            num2 = playerDataList[index].Id;
            num4 = rating;
          }
        }
        else if ((basicPositionMask & position3) != 0)
        {
          if (rating >= num3)
          {
            num1 = playerDataList[index].Id;
            num3 = rating;
          }
        }
        else if ((position3 & position2) != 0 && rating >= num3)
        {
          num1 = playerDataList[index].Id;
          num3 = rating;
        }
      }
    }
    if (num2 != -1)
      return num2;
    return num1 != -1 ? num1 : -1;
  }

  public static void replaceSubstitutePlayer(
    PlayerData removedSubPlayerData,
    PlayerData removedX11PlayerData)
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    int num = Array.IndexOf<int>(currentManagedClub.currentTactics.lineUp, removedSubPlayerData.Id);
    int index = Array.LastIndexOf<int>(currentManagedClub.currentTactics.lineUp, removedSubPlayerData.Id);
    if (index == -1 || index == num)
      return;
    int playerId = Team.ReplaceDuplicate(removedSubPlayerData, removedX11PlayerData);
    if (playerId > -1)
    {
      currentManagedClub.currentTactics.lineUp[index] = playerId;
      Game.playerData(playerId).SetFirstTeam();
    }
    else
    {
      int managedClub = PlayerRespawnController.GiveRespawnToManagedClub(currentManagedClub.ClubID, removedSubPlayerData.Position);
      currentManagedClub.currentTactics.lineUp[index] = managedClub;
      Game.playerData(managedClub).SetFirstTeam();
    }
  }

  public static int ReplaceDuplicate(
    PlayerData removedSubPlayerData,
    PlayerData removedX11PlayerData)
  {
    int num1 = -1;
    List<PlayerData> playerDataList = new List<PlayerData>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
    {
      if (Array.IndexOf<int>(Game.instance.CurrentManagedClub.currentTactics.lineUp, player.Id) == -1)
        playerDataList.Add(player);
    }
    int num2 = 0;
    int position1 = removedSubPlayerData.Position;
    foreach (PlayerData playerData in playerDataList)
    {
      if (removedSubPlayerData.Id != playerData.Id && removedX11PlayerData.Id != playerData.Id)
      {
        int rating = (int) playerData.GetRating();
        int position2 = playerData.Position;
        if (rating >= num2)
        {
          num1 = playerData.Id;
          num2 = rating;
        }
        else if ((position2 & position1) != 0)
        {
          num1 = playerData.Id;
          num2 = rating;
        }
        else if (num1 == -1)
          num1 = playerData.Id;
      }
    }
    return num1;
  }

  public static void PickClubTactics(Team team, int tmix, bool quickload, int oppTeamRatingDiff)
  {
    Team.PickClubTacticsTeamInstructions(team);
    Team.SetPlyInstructions(team, Game.clubData(team.teamID).squad);
    Team.PickTactics(team, tmix, quickload, oppTeamRatingDiff);
  }

  private static void PickClubTacticsTeamInstructions(Team team)
  {
    Club club = Game.instance.g_ClubData[(int) team.teamID];
    team.tacklingstyle = (byte) ((uint) club.TacklingStyle + 1U);
    team.mentality = (byte) ((uint) club.Mentality + 1U);
    team.passingstyleid = (byte) ((uint) club.PassingStyleID + 1U);
    team.attackingstyle = (byte) ((uint) club.AttackingStyle + 1U);
    team.tempoid = (byte) ((uint) club.TempoId + 1U);
    team.pressingid = (byte) ((uint) club.PressingId + 1U);
  }

  private static void PickTactics(Team team, int tmix, bool quickload, int oppTeamRatingDiff)
  {
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    Game.instance.g_tm_aim[tmix] = team.aim;
    if (!quickload)
    {
      int num = (int) Team.SetTmInstructions(tmix, 0, 1);
      team.tacklingstyle = gTacticaction.tacklingstyle;
      team.mentality = gTacticaction.mentality;
      team.passingstyleid = gTacticaction.passingstyleid;
      team.attackingstyle = gTacticaction.attackingstyle;
      team.tempoid = gTacticaction.tempoid;
      team.pressingid = gTacticaction.pressingid;
    }
    for (int index = 0; index < 18; ++index)
      gTacticaction.plyix[index] = index;
    team.counterattack = gTacticaction.counterattack;
    team.menbehindball = gTacticaction.menbehindball;
    team.tightmarking = gTacticaction.tightmarking;
    team.playoffside = gTacticaction.playoffside;
    team.useplaymaker = gTacticaction.useplaymaker;
    team.usetargetman = gTacticaction.usetargetman;
    team.captain = gTacticaction.captain;
    team.penaltytaker = gTacticaction.penaltytaker;
    team.deadballtakerleft = gTacticaction.deadballtakerleft;
    team.cornertakerleft = gTacticaction.cornertakerleft;
    team.playmaker = gTacticaction.playmaker;
    team.targetman = gTacticaction.targetman;
    team.width = gTacticaction.width;
    team.backline = gTacticaction.backline;
    team.creativity = gTacticaction.creativity;
    team.attforwards = gTacticaction.attforwards;
    team.attmidfielders = gTacticaction.attmidfielders;
    team.attwingers = gTacticaction.attwingers;
    team.playerRoles = gTacticaction.playerRoles;
    bool flag = tmix == 0;
    team.pressingid = (byte) 3;
    if (oppTeamRatingDiff >= 15)
    {
      team.mentality = (byte) 5;
      team.pressingid = (byte) 3;
    }
    else if (oppTeamRatingDiff <= -15)
    {
      team.passingstyleid = (byte) 4;
      team.mentality = (byte) 1;
      team.pressingid = (byte) 1;
    }
    else if (oppTeamRatingDiff >= 10)
      team.mentality = (byte) 4;
    else if (oppTeamRatingDiff <= -10)
    {
      team.mentality = (byte) 2;
      team.pressingid = (byte) 2;
    }
    else
    {
      if (oppTeamRatingDiff < 1 && oppTeamRatingDiff > -1)
        return;
      if (flag)
      {
        if (oppTeamRatingDiff >= 0)
          team.mentality = (byte) 4;
        else
          team.mentality = (byte) 3;
      }
      else
        team.mentality = (byte) 3;
    }
  }

  public static TacticChange ChangeTactics(int time, int homescore, int awayscore, int tmix)
  {
    TacticInfo gTacticinfo = Game.instance.g_tacticinfo;
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    Team[] gTm = Game.instance.g_tm;
    TacticChange tacticChange1 = TacticChange.None;
    int timeseg = time >= 45 ? (time >= 60 ? (time >= 80 /*0x50*/ ? 3 : 2) : 1) : 0;
    int gamestate = homescore <= awayscore ? (homescore >= awayscore ? 1 : (tmix != 0 ? 0 : 2)) : (tmix != 0 ? 2 : 0);
    int[] gTmAim = Game.instance.g_tm_aim;
    gTmAim[tmix] = Game.instance.g_tm[tmix].aim;
    if (gTacticinfo.numreds > gTacticinfo.numreds_opp + 1)
    {
      gTmAim[tmix] = gTmAim[tmix] - 1;
      if (gTmAim[tmix] < 0)
        gTmAim[tmix] = 0;
    }
    if (gTacticinfo.numreds_opp > gTacticinfo.numreds + 1)
    {
      gTmAim[tmix] = gTmAim[tmix] + 1;
      if (gTmAim[tmix] > 2)
        gTmAim[tmix] = 2;
    }
    for (int index = 0; index < 18; ++index)
      gTacticaction.plyix[index] = gTacticinfo.plyix[index];
    for (int index = 0; index < 11; ++index)
      gTacticaction.plyrinst[index] = gTacticinfo.plyrinst[index];
    gTacticaction.formationid = gTacticinfo.formationid;
    gTacticaction.width = gTacticinfo.width;
    gTacticaction.creativity = gTacticinfo.creativity;
    gTacticaction.backline = gTacticinfo.backline;
    gTacticaction.attforwards = gTacticinfo.attforwards;
    gTacticaction.attmidfielders = gTacticinfo.attmidfielders;
    gTacticaction.attwingers = gTacticinfo.attwingers;
    TacticChange tacticChange2 = tacticChange1 | Team.SetTmInstructions(tmix, timeseg, gamestate);
    List<Formation> formations = FormationData.Formations;
    int plyoff_plyix1 = -1;
    for (int index1 = 0; index1 < gTacticinfo.numinj; ++index1)
    {
      if (gTacticinfo.injinfo[index1].time == time)
      {
        for (int index2 = 0; index2 < 11; ++index2)
        {
          if (gTacticinfo.plyix[index2] == gTacticinfo.injinfo[index1].plyoff)
          {
            plyoff_plyix1 = index2;
            break;
          }
        }
        if (plyoff_plyix1 != -1)
        {
          int bestSub = Team.GetBestSub(tmix, plyoff_plyix1);
          if (bestSub != -1)
          {
            int num = gTacticaction.plyix[plyoff_plyix1];
            gTacticaction.plyix[plyoff_plyix1] = gTacticaction.plyix[bestSub];
            gTacticaction.plyix[bestSub] = num;
            tacticChange2 |= TacticChange.Sub;
          }
        }
      }
    }
    int plyoff_plyix2 = 0;
    int num1 = 0;
    int index3 = 0;
    int[] numArray1 = new int[10];
    int[] numArray2 = new int[10];
    int[] numArray3 = new int[10];
    int index4 = 0;
    int index5 = 0;
    int index6 = 0;
    int num2 = time - 1;
    int num3 = time + 1;
    for (int index7 = 0; index7 < gTacticinfo.numreds; ++index7)
    {
      if (gTacticinfo.redinfo[index7].time <= num3 && gTacticinfo.redinfo[index7].time >= num2)
      {
        for (int plyix = 0; plyix < 11; ++plyix)
        {
          if (gTacticinfo.plyix[plyix] == gTacticinfo.redinfo[index7].plyoff)
          {
            plyoff_plyix2 = plyix;
            int po = formations[gTacticinfo.formationid].PosData[plyix].pos[1];
            num1 = po != 0 ? (po < 1 || po > 2 ? (po < 3 || po > 5 ? 57344 /*0xE000*/ : 8176) : 14) : 1;
          }
          else if (Team.IsFitToPlay(plyix))
          {
            int po = formations[gTacticinfo.formationid].PosData[plyix].pos[1];
            if (po != 0)
            {
              if (po >= 1 && po <= 2)
              {
                numArray1[index4] = plyix;
                ++index4;
              }
              else if (po >= 3 && po <= 5)
              {
                numArray2[index5] = plyix;
                ++index5;
              }
              else
              {
                numArray3[index6] = plyix;
                ++index6;
              }
            }
          }
        }
        bool flag = false;
        switch (num1)
        {
          case 14:
            if (index6 > 1)
            {
              index3 = numArray3[0];
              flag = true;
              break;
            }
            if (index5 > 1)
            {
              index3 = numArray2[0];
              flag = true;
              break;
            }
            break;
          case 8176:
            if (index6 > 1)
            {
              index3 = numArray3[0];
              flag = true;
              break;
            }
            break;
          case 57344 /*0xE000*/:
            if (index6 < 1 && index5 > 1)
            {
              index3 = numArray2[0];
              flag = true;
              break;
            }
            break;
        }
        if (flag)
        {
          int num4 = gTacticaction.plyix[index3];
          gTacticaction.plyix[index3] = gTacticaction.plyix[plyoff_plyix2];
          gTacticaction.plyix[plyoff_plyix2] = num4;
          tacticChange2 |= TacticChange.SwapPlayer;
          int bestSub = Team.GetBestSub(tmix, plyoff_plyix2);
          if (bestSub != -1)
          {
            int num5 = gTacticaction.plyix[plyoff_plyix2];
            gTacticaction.plyix[plyoff_plyix2] = bestSub;
            gTacticaction.plyix[bestSub] = num5;
            tacticChange2 |= TacticChange.Sub;
          }
        }
      }
    }
    for (int index8 = 0; index8 < 11; ++index8)
    {
      Tactics.TacticalPos tacticalPosFromPosition = Tactics.GetTacticalPosFromPosition(formations[gTacticaction.formationid].PosData[index8].pos);
      Tactics.PlayerRoles description = (Tactics.PlayerRoles) Game.playerData(gTm[tmix].lineup[gTacticaction.plyix[index8]]).GetDescription();
      int num6 = Array.IndexOf<Tactics.PlayerRoles>(Tactics.AvailableRoles[tacticalPosFromPosition], description);
      if (num6 < 0)
        num6 = 0;
      gTacticaction.playerRoles[index8] = num6;
    }
    PlayerSquad squad = gTm[tmix].IsInternationalMode ? Game.GetInternationalTeam((int) gTm[tmix].teamID).Squad : Game.instance.g_ClubData[(int) gTm[tmix].teamID].squad;
    Team.SetPlyInstructions(gTm[tmix], squad);
    return tacticChange2;
  }

  public static Dictionary<int, int> GetIndexToIDDict(TeamID team)
  {
    int index1 = 0;
    if (team == TeamID.AWAY)
      index1 = 1;
    Dictionary<int, int> indexToIdDict = new Dictionary<int, int>();
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    Team[] gTm = Game.instance.g_tm;
    for (int index2 = 0; index2 < gTacticaction.plyix.Length; ++index2)
    {
      if (!indexToIdDict.ContainsKey(gTacticaction.plyix[index2]))
        indexToIdDict.Add(gTacticaction.plyix[index2], gTm[index1].lineup[gTacticaction.plyix[index2]]);
    }
    return indexToIdDict;
  }

  public static int GetBestSub(int tmix, int plyoff_plyix, bool isOpp = false)
  {
    TacticInfo gTacticinfo = Game.instance.g_tacticinfo;
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    Team[] gTm = Game.instance.g_tm;
    int[,] gBlackGridpos = FormationData.g_black_gridpos;
    Formation formation = FormationData.Formations[gTacticinfo.formationid];
    int num1 = 0;
    int bestSub = -1;
    int maxSubsInGame = NumberOfSubs.GetMaxSubsInGame();
    if (gTacticinfo.numsubsmade < maxSubsInGame)
    {
      for (int index1 = 0; index1 < 4; ++index1)
      {
        int po1 = formation.PosData[plyoff_plyix].pos[0];
        int po2 = formation.PosData[plyoff_plyix].pos[1];
        if (index1 == 0)
          num1 = gBlackGridpos[po2, po1];
        else if (index1 == 1)
          num1 = po2 != 0 ? (po2 < 1 || po2 > 2 ? (po2 < 3 || po2 > 5 ? 57344 /*0xE000*/ : 8176) : 14) : 14;
        else if (index1 == 2)
          num1 = po2 != 0 ? (po2 < 1 || po2 > 2 ? (po2 < 3 || po2 > 5 ? 8176 : 57358) : 8176) : 65520;
        else if (index1 == 3)
          num1 = po2 < 1 || po2 > 2 ? (po2 < 3 || po2 > 5 ? 15 : 1) : 57345;
        for (int plyix = 11; plyix < 18; ++plyix)
        {
          bool flag = Team.IsFitToPlay(plyix);
          if (isOpp && TacticsOpposition.Instance.HasPlayerBeenSubbedOff(gTm[tmix].lineup[gTacticaction.plyix[plyix]]) || isOpp && TacticsOpposition.Instance.HasPlayerBeenSentOff(plyoff_plyix))
            flag = false;
          for (int index2 = 0; index2 < gTacticaction.plyix.Length; ++index2)
          {
            int num2 = gTacticaction.plyix[index2];
            int num3 = gTacticaction.plyix[plyix];
          }
          if (flag && !isOpp)
          {
            int position = Game.playerData(gTm[tmix].lineup[gTacticaction.plyix[plyix]]).Position;
            if ((num1 & position) != 0)
            {
              bestSub = plyix;
              break;
            }
          }
          else if (flag & isOpp && !cTeam.OppSubs.Contains(gTm[tmix].lineup[gTacticaction.plyix[plyix]]))
          {
            int position = Game.playerData(gTm[tmix].lineup[gTacticaction.plyix[plyix]]).Position;
            if ((num1 & position) != 0)
            {
              bestSub = plyix;
              break;
            }
          }
        }
        if (bestSub > 0)
          break;
      }
    }
    return bestSub;
  }

  public static void LoadTeam(
    Team team,
    int teamIndex,
    short clubId,
    bool quickLoad,
    int strength,
    int aim,
    eCompetitionType fixtureCompType,
    CompetitionID fixtureCompID,
    int oppTeamRatingDiff)
  {
    team.TeamType = 0;
    team.teamID = clubId;
    team.aim = aim;
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if ((int) team.teamID == (int) currentManagedClub.ClubID && !App.debugAutoPickTeam)
    {
      Team.LoadManagedTeamTactics(team, currentManagedClub.currentTactics);
    }
    else
    {
      team.formationid = Team.PickFormation(clubId);
      Team.TryPickCounterFormation(team, oppTeamRatingDiff);
      team.PickClubTeam(Game.clubData(clubId), (int) team.formationid, strength, fixtureCompType, fixtureCompID, false);
      Team.PickClubTactics(team, teamIndex, quickLoad, oppTeamRatingDiff);
      Team.PickPlayerRoles(team);
    }
  }

  private static void PickPlayerRoles(Team team)
  {
    Formation formation = FormationData.Formations[(int) team.formationid];
    for (int index = 0; index < 11; ++index)
    {
      Tactics.TacticalPos tacticalPosFromPosition = Tactics.GetTacticalPosFromPosition(formation.PosData[index].pos);
      Tactics.PlayerRoles description = (Tactics.PlayerRoles) Game.playerData(team.lineup[index]).GetDescription();
      int num = Array.IndexOf<Tactics.PlayerRoles>(Tactics.AvailableRoles[tacticalPosFromPosition], description);
      if (num < 0)
        num = 0;
      team.playerRoles[index] = num;
    }
  }

  private static void TryPickCounterFormation(Team team, int oppTeamRatingDiff)
  {
    if (oppTeamRatingDiff >= 15)
      team.formationid = Team.GetCounterFormation(team.formationid, true);
    if (oppTeamRatingDiff > -15)
      return;
    team.formationid = Team.GetCounterFormation(team.formationid, false);
  }

  private static void LoadManagedTeamTactics(Team team, cTactics tactics)
  {
    team.formationid = tactics.inst.formationid;
    tactics.lineUp.CopyTo((Array) team.lineup, 0);
    for (int index = 0; index < team.lineup.Length; ++index)
    {
      if (team.lineup[index] > 0)
        team.plyrating[index] = Game.playerData(team.lineup[index]).RatingQuick;
    }
    team.tacklingstyle = tactics.inst.tacklingstyle.value;
    team.mentality = tactics.inst.mentality.value;
    team.passingstyleid = tactics.inst.passingstyleid.value;
    team.attackingstyle = tactics.inst.attackingstyle.value;
    team.tempoid = tactics.inst.tempoid.value;
    team.pressingid = tactics.inst.pressingid.value;
    team.counterattack = tactics.inst.counterattack;
    team.menbehindball = tactics.inst.menbehindball;
    team.tightmarking = tactics.inst.tightmarking;
    team.playoffside = tactics.inst.playoffside;
    team.useplaymaker = tactics.inst.useplaymaker;
    team.usetargetman = tactics.inst.usetargetman;
    team.workrate = tactics.inst.workrateid.value;
    team.formationFluidity = tactics.inst.formationFluidityid.value;
    team.sweeperKeeper = tactics.inst.sweeperKeeper;
    team.attbuildUpPlay = tactics.inst.attbuildupplay.value;
    team.timeWasting = tactics.inst.timewasting.value;
    team.captain = tactics.inst.captain.value;
    team.penaltytaker = tactics.inst.penaltytaker.value;
    team.deadballtakerleft = tactics.inst.deadballtakerleft.value;
    team.deadballtakerright = tactics.inst.deadballtakerright.value;
    team.cornertakerleft = tactics.inst.cornertakerleft.value;
    team.cornertakerright = tactics.inst.cornertakerright.value;
    team.width = tactics.inst.width.value;
    team.backline = tactics.inst.backline.value;
    team.creativity = tactics.inst.creativity.value;
    team.attforwards = tactics.inst.attforwards.value;
    team.attmidfielders = tactics.inst.attmidfielders.value;
    team.attwingers = tactics.inst.attwingers.value;
    for (int index = 0; index < 11; ++index)
      team.plyrinst[index] = tactics.inst.plyrinst[index];
    for (int index = 0; index < 11; ++index)
      team.playerRoles[index] = tactics.inst.playerRoles[index].value;
  }

  public static bool IsFitToPlay(int plyix)
  {
    TacticInfo gTacticinfo = Game.instance.g_tacticinfo;
    int num = gTacticinfo.plyix[plyix];
    for (int index = 0; index < gTacticinfo.numsubsmade; ++index)
    {
      if (index < gTacticinfo.subsmade.Length && num == gTacticinfo.subsmade[index].plyoff)
        return false;
    }
    for (int index = 0; index < gTacticinfo.numinj; ++index)
    {
      if (num == gTacticinfo.injinfo[index].plyoff)
        return false;
    }
    for (int index = 0; index < gTacticinfo.numreds; ++index)
    {
      if (num == gTacticinfo.redinfo[index].plyoff)
        return false;
    }
    return true;
  }

  public static TacticChange SetTmInstructions(int tmix, int timeseg, int gamestate)
  {
    Team team = Game.instance.g_tm[tmix];
    TacticInfo gTacticinfo = Game.instance.g_tacticinfo;
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    gTacticaction.tacklingstyle = team.tacklingstyle;
    gTacticaction.mentality = team.mentality;
    gTacticaction.passingstyleid = team.passingstyleid;
    gTacticaction.attackingstyle = team.attackingstyle;
    gTacticaction.tempoid = team.tempoid;
    gTacticaction.pressingid = team.pressingid;
    gTacticaction.width = team.width;
    gTacticaction.creativity = team.creativity;
    gTacticaction.backline = team.backline;
    gTacticaction.attforwards = team.attforwards;
    gTacticaction.attmidfielders = team.attmidfielders;
    gTacticaction.attwingers = team.attwingers;
    gTacticaction.playerRoles = new int[11];
    for (int index = 0; index < 11; ++index)
      gTacticaction.playerRoles[index] = team.playerRoles[index];
    int[] gTmAim = Game.instance.g_tm_aim;
    if (gTmAim[tmix] == 0)
    {
      short num = Team.AimsDrawOk[timeseg][gamestate];
      if (num != (short) 0)
        gTacticaction.tacklingstyle += (byte) num;
      gTacticaction.mentality += (byte) num;
      gTacticaction.tempoid += (byte) num;
    }
    else if (gTmAim[tmix] == 1)
    {
      short num = Team.AimsWin[timeseg][gamestate];
      if (num != (short) 0)
        gTacticaction.tacklingstyle += (byte) num;
      gTacticaction.mentality += (byte) num;
      gTacticaction.tempoid += (byte) num;
    }
    else if (gTmAim[tmix] == 2)
    {
      short num = Team.AimsMustWin[timeseg][gamestate];
      if (num != (short) 0)
        gTacticaction.tacklingstyle += (byte) num;
      gTacticaction.mentality += (byte) num;
      gTacticaction.tempoid += (byte) num;
    }
    if (gTacticaction.tacklingstyle < (byte) 3)
      gTacticaction.tacklingstyle = (byte) 3;
    if (gTacticaction.tacklingstyle > (byte) 5)
      gTacticaction.tacklingstyle = (byte) 5;
    if (gTacticaction.mentality < (byte) 1)
      gTacticaction.mentality = (byte) 1;
    if (gTacticaction.mentality > (byte) 5)
      gTacticaction.mentality = (byte) 5;
    if (gTacticaction.tempoid < (byte) 1)
      gTacticaction.tempoid = (byte) 1;
    if (gTacticaction.tempoid > (byte) 3)
      gTacticaction.tempoid = (byte) 3;
    if (gTacticaction.width < (byte) 1)
      gTacticaction.width = (byte) 1;
    if (gTacticaction.width > (byte) 3)
      gTacticaction.width = (byte) 3;
    if (gTacticaction.creativity < (byte) 1)
      gTacticaction.creativity = (byte) 1;
    if (gTacticaction.creativity > (byte) 3)
      gTacticaction.creativity = (byte) 3;
    if (gTacticaction.backline < (byte) 1)
      gTacticaction.backline = (byte) 1;
    if (gTacticaction.backline > (byte) 3)
      gTacticaction.backline = (byte) 3;
    if (gTacticaction.attforwards < (byte) 1)
      gTacticaction.attforwards = (byte) 1;
    if (gTacticaction.attforwards > (byte) 2)
      gTacticaction.attforwards = (byte) 2;
    if (gTacticaction.attmidfielders < (byte) 1)
      gTacticaction.attmidfielders = (byte) 1;
    if (gTacticaction.attmidfielders > (byte) 2)
      gTacticaction.attmidfielders = (byte) 2;
    if (gTacticaction.attwingers < (byte) 1)
      gTacticaction.attwingers = (byte) 1;
    if (gTacticaction.attwingers > (byte) 2)
      gTacticaction.attwingers = (byte) 2;
    if ((int) gTacticaction.mentality > gTacticinfo.mentality)
      return TacticChange.Attacking;
    return (int) gTacticaction.mentality < gTacticinfo.mentality ? TacticChange.Defensive : TacticChange.None;
  }

  public static int SetPlyInstructions(Team tm, PlayerSquad squad)
  {
    TacticAction gTacticaction = Game.instance.g_tacticaction;
    TacticInfo gTacticinfo = Game.instance.g_tacticinfo;
    gTacticaction.counterattack = false;
    gTacticaction.menbehindball = false;
    gTacticaction.tightmarking = false;
    gTacticaction.playoffside = false;
    gTacticaction.useplaymaker = false;
    gTacticaction.usetargetman = false;
    byte num1 = 7;
    byte num2 = 7;
    byte num3 = 7;
    byte num4 = 7;
    byte num5 = 0;
    byte num6 = 0;
    byte num7 = 0;
    byte num8 = 0;
    byte num9 = 0;
    byte num10 = 0;
    ReadOnlyPlayerList players = squad.Players;
    int count = squad.Count;
    for (byte index1 = 1; index1 < (byte) 11; ++index1)
    {
      bool flag = true;
      for (int index2 = 0; index2 < gTacticinfo.numreds; ++index2)
      {
        if (gTacticinfo.redinfo[index2].plyoff == gTacticaction.plyix[(int) index1])
          flag = false;
      }
      for (int index3 = 0; index3 < gTacticinfo.numinj; ++index3)
      {
        if (gTacticinfo.injinfo[index3].plyoff == gTacticaction.plyix[(int) index1])
          flag = false;
      }
      if (flag)
      {
        for (int index4 = 0; index4 < count; ++index4)
        {
          if (tm.lineup[gTacticaction.plyix[(int) index1]] == players[index4].Id)
          {
            byte num11 = squad.MatchdayRatings(index4);
            if ((int) num11 > (int) num1)
            {
              num1 = num11;
              gTacticaction.captain = index1;
            }
            int position = Game.playerData(tm.lineup[gTacticaction.plyix[(int) index1]]).Position;
            if ((position & 57344 /*0xE000*/) != 0)
            {
              if ((int) num11 > (int) num2)
              {
                num2 = num11;
                gTacticaction.penaltytaker = index1;
              }
              if ((int) num11 > (int) num10)
              {
                num10 = num11;
                num8 = index1;
              }
            }
            if ((position & 8176) != 0)
            {
              if ((int) num11 > (int) num3)
              {
                num3 = num11;
                gTacticaction.deadballtakerleft = index1;
              }
              if ((int) num11 > (int) num4)
              {
                num4 = num11;
                gTacticaction.cornertakerleft = index1;
              }
              if ((int) num11 > (int) num9)
              {
                num9 = num11;
                num6 = index1;
              }
            }
            int description = (int) Game.playerData(tm.lineup[gTacticaction.plyix[(int) index1]]).GetDescription();
            if ((description == 21 || description == 24 || description == 28) && (int) num11 > (int) num5)
            {
              num5 = num11;
              gTacticaction.playmaker = index1;
              gTacticaction.useplaymaker = true;
            }
            if (description == 40 && (int) num11 > (int) num7)
            {
              num7 = num11;
              gTacticaction.targetman = index1;
              gTacticaction.usetargetman = true;
            }
          }
        }
      }
    }
    if (num5 == (byte) 0)
      gTacticaction.playmaker = num6;
    if (num7 == (byte) 0)
      gTacticaction.targetman = num8;
    return 0;
  }

  public static int GetStrength(short clubid)
  {
    int num = 0;
    int strength = 0;
    PlayerSquad squad = Game.instance.g_ClubData[(int) clubid].squad;
    for (int which = squad.Count - 1; num < 11 && which > 0; --which)
    {
      strength += (int) squad.MatchdayRatings(which);
      ++num;
    }
    return strength;
  }

  public static string GetName(short teamID, GameMode mode)
  {
    return mode == GameMode.Club ? Club.GetName(teamID) : Game.instance.g_association[(CountryAssociationID) teamID].Name;
  }

  public void BuildTeamPlayerDataList()
  {
    this.teamPlayers.Clear();
    for (int index = 0; index < 11; ++index)
      this.teamPlayers.Add(Game.playerData(this.lineup[index]));
  }
}
