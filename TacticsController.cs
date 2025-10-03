// Decompiled with JetBrains decompiler
// Type: TacticsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using SMSeries.UI.TeamScreen.Tactics;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class TacticsController
{
  public static Action<int> OnFormationChanged;
  public static TacticsController Instance;
  public static short CurrentTeamID = -1;
  public static GameMode GameMode;
  private int captainPlayerID;
  private int penaltyPlayerID;
  private int penaltyLineupIndex;
  private int freeKickLeftPlayerID;
  private int freeKickLeftLineupIndex;
  private int freeKickRightPlayerID;
  private int freeKickRightLineupIndex;
  private int cornerLeftPlayerID;
  private int cornerLeftLineupIndex;
  private int cornerRightPlayerID;
  private int cornerRightLineupIndex;
  public cTactics MainSceneTactics;
  public cPlayerStats[] MatchPlayerStats;
  public cTactics MatchTactics;
  public cTactics MatchPlayerIdTactics;
  public cTactics ModifiedMatchTacticsCache;
  public cTactics ModifiedMatchPlayerIdTacticsCache;
  public Dictionary<TacticsPlayer, int> LineupIndexCache = new Dictionary<TacticsPlayer, int>();
  private cTactics.Instructions cachedTactics;
  private List<int> cachedPendingSubs;
  private int cachedFormVal;
  public cTactics ModifiedMatchTactics;
  public cTactics ModifiedMatchPlayerIdTactics;
  public static bool IsMatchTactics = false;
  public List<int> squadPlayers = new List<int>();
  private List<int> subPlayers = new List<int>();
  private int subsUsed;
  private int pendingSubCount;
  public List<int> pendingSubs = new List<int>();
  public List<TacticsPlayer> TacticsPlayers = new List<TacticsPlayer>();
  public TacticsScreen tacticsScreen;
  public static bool ReInitialise = false;
  public static bool TacticsPending = false;
  public NextFixtureInfo NextFixture;
  public System.Action onTacticsScreenShow;
  public bool havePositionsBeenChanged;
  public bool hasLineupBeenChanged;
  public bool haveInstructionsBeenChanged;
  public bool hasFormationBeenAltered;
  private Dictionary<int, int> yellowCardCache = new Dictionary<int, int>();
  private Dictionary<int, bool> sentOffCache = new Dictionary<int, bool>();
  private List<int> subbedOnCache = new List<int>();
  private List<int> subbedOffCache = new List<int>();

  public int CachedFormation
  {
    get => this.cachedFormVal;
    set => this.cachedFormVal = value;
  }

  public static byte GetAttributeForRole(
    TacticsController.TacticsInstructionRole instructionRole)
  {
    byte attributeForRole;
    switch (instructionRole)
    {
      case TacticsController.TacticsInstructionRole.CAPTAIN:
        attributeForRole = (byte) 8;
        break;
      case TacticsController.TacticsInstructionRole.PEN_TAKER:
        attributeForRole = (byte) 24;
        break;
      case TacticsController.TacticsInstructionRole.FK_LEFT:
      case TacticsController.TacticsInstructionRole.FK_RIGHT:
        attributeForRole = (byte) 23;
        break;
      case TacticsController.TacticsInstructionRole.CORNER_LEFT:
      case TacticsController.TacticsInstructionRole.CORNER_RIGHT:
        attributeForRole = (byte) 22;
        break;
      default:
        attributeForRole = (byte) 0;
        break;
    }
    return attributeForRole;
  }

  public void CopyTacticsData(cTactics source, cTactics dest)
  {
    dest.lineUp = new int[source.lineUp.Length];
    for (int index = 0; index < dest.lineUp.Length; ++index)
    {
      int num = source.lineUp[index];
      dest.lineUp[index] = num;
    }
    dest.time = source.time;
    dest.pending = source.pending;
    if (dest.inst == null)
      dest.inst = new cTactics.Instructions();
    if (source.inst == null)
      source.inst = new cTactics.Instructions();
    dest.inst.copy(source.inst);
  }

  public void ClearTacticsCache()
  {
    this.ModifiedMatchPlayerIdTacticsCache = (cTactics) null;
    this.ModifiedMatchTacticsCache = (cTactics) null;
  }

  public void CacheModifiedTactics()
  {
    this.ModifiedMatchPlayerIdTacticsCache = new cTactics();
    this.ModifiedMatchTacticsCache = new cTactics();
    this.CopyTacticsData(this.ModifiedMatchTactics, this.ModifiedMatchTacticsCache);
    this.CopyTacticsData(this.ModifiedMatchPlayerIdTactics, this.ModifiedMatchPlayerIdTacticsCache);
    this.cachedTactics = new cTactics.Instructions();
    this.cachedTactics.copy(this.ModifiedMatchTactics.inst);
    this.cachedPendingSubs = this.pendingSubs;
    this.CachedFormation = (int) this.ModifiedMatchTactics.inst.formationid;
    this.LineupIndexCache.Clear();
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
      this.LineupIndexCache.Add(this.TacticsPlayers[index], this.TacticsPlayers[index].LineupIndex);
  }

  public bool DoWeHaveCachedTactics() => this.cachedTactics != null;

  public void ResetModifiedTacticsToCache()
  {
    if (this.ModifiedMatchTacticsCache == null)
      return;
    this.MatchPlayerIdTactics = this.ModifiedMatchPlayerIdTacticsCache;
    this.MatchTactics = this.ModifiedMatchTacticsCache;
    this.pendingSubs = this.cachedPendingSubs;
    this.ConfirmedTactics();
  }

  public bool CheckForChanges()
  {
    bool flag1 = ((IEnumerable<int>) this.MatchTactics.lineUp).SequenceEqual<int>((IEnumerable<int>) this.ModifiedMatchTactics.lineUp);
    bool flag2 = this.MatchTactics.inst.equal(this.ModifiedMatchTactics.inst);
    if (!flag1)
    {
      int[] lineUp = this.ModifiedMatchTactics.lineUp;
      for (int index = 0; index < 11; ++index)
      {
        if (lineUp[index] >= 11)
        {
          AnalyticsController.LogEvent("matchSubMade");
          break;
        }
      }
    }
    bool flag3 = false;
    if (this.hasFormationBeenAltered)
    {
      CustomFormationController.GetInstance().SoftSaveCustomFormation();
      TacticsScreen.Instance.setCustomFormation = true;
      flag3 = true;
    }
    if (((!flag1 || !flag2 ? 1 : (this.DoWeHaveSubsToMake() ? 1 : 0)) | (flag3 ? 1 : 0)) == 0)
      return false;
    TacticsController.TacticsPending = true;
    return true;
  }

  public cTactics GetModifiedTactics() => this.ModifiedMatchTactics;

  public List<int> GetSubPlayers() => this.subPlayers;

  public cTactics GetTacticsReference(bool doWeWantModified = true)
  {
    if (!TacticsController.IsMatchTactics)
      return this.MainSceneTactics;
    return doWeWantModified ? this.ModifiedMatchTactics : this.MatchTactics;
  }

  public void OnTacticsScreenShow()
  {
    System.Action tacticsScreenShow = this.onTacticsScreenShow;
    if (tacticsScreenShow == null)
      return;
    tacticsScreenShow();
  }

  public bool HaveTacticsBeenChanged()
  {
    return this.HasLineupBeenChanged() || this.HasInstructionsBeenChanged() || this.HasFormationBeenChanged() || this.havePositionsBeenChanged;
  }

  public bool DoWeHaveSubsToMake() => this.pendingSubs.Count > 0;

  public bool HasLineupBeenChanged()
  {
    return this.MatchTactics != null && this.ModifiedMatchTactics != null && this.hasLineupBeenChanged;
  }

  public bool AreInstructionsSameAsMatch()
  {
    if (!this.MatchTactics.inst.equalWithoutFormationCheck(this.ModifiedMatchTactics.inst))
      return false;
    this.MatchTactics.inst.OutputDifference(this.ModifiedMatchTactics.inst);
    return true;
  }

  public bool AreInstructionsSameAsCached()
  {
    if (this.cachedTactics == null || !this.cachedTactics.equalWithoutFormationCheck(this.ModifiedMatchTactics.inst))
      return false;
    this.cachedTactics.OutputDifference(this.ModifiedMatchTactics.inst);
    return true;
  }

  public bool HasInstructionsBeenChanged() => this.haveInstructionsBeenChanged;

  public bool HasFormationBeenChanged() => this.hasFormationBeenAltered;

  public void ResetAllChangeChecks()
  {
    this.hasFormationBeenAltered = false;
    this.hasLineupBeenChanged = false;
    this.haveInstructionsBeenChanged = false;
    this.havePositionsBeenChanged = false;
  }

  public cTactics GetPlayerIDTactics()
  {
    if (TacticsController.IsMatchTactics && this.ModifiedMatchPlayerIdTactics != null)
      return this.ModifiedMatchPlayerIdTactics;
    if (this.MainSceneTactics != null)
      return this.MainSceneTactics;
    this.MainSceneTactics = Game.instance.CurrentManagedClub.currentTactics;
    return this.MainSceneTactics;
  }

  public static TacticsController GetInstance()
  {
    if (TacticsController.Instance != null)
      return TacticsController.Instance;
    TacticsController.Instance = new TacticsController();
    return TacticsController.Instance;
  }

  private TacticsController.TacticResetReason ResetTheTacticsRequired()
  {
    if (this.MainSceneTactics == null)
      return !Game.instance.CurrentManagedClub.AssignedInitialTactics ? TacticsController.TacticResetReason.NewGame : TacticsController.TacticResetReason.SetupObject;
    if (TacticsController.GameMode != global::UI.Mode && (int) TacticsController.CurrentTeamID != (int) global::UI.GetInstance().GetUserTeamIdFromGameMode())
      return TacticsController.TacticResetReason.SwitchMode;
    return TacticsController.GameMode == global::UI.Mode && (int) TacticsController.CurrentTeamID != (int) global::UI.GetInstance().GetUserTeamIdFromGameMode() ? TacticsController.TacticResetReason.NewSession : TacticsController.TacticResetReason.None;
  }

  public void InitMainSceneTactics(bool firstLoad = false)
  {
    TacticsController.TacticResetReason tacticResetReason = this.ResetTheTacticsRequired();
    TacticsController.GameMode = global::UI.Mode;
    TacticsController.CurrentTeamID = global::UI.GetInstance().GetUserTeamIdFromGameMode();
    if ((UnityEngine.Object) this.tacticsScreen == (UnityEngine.Object) null)
      this.tacticsScreen = GameObject.Find("TacticsScreenPitch").GetComponent<TacticsScreen>();
    if (tacticResetReason != TacticsController.TacticResetReason.None)
    {
      this.MainSceneTactics = global::UI.IsClubMode ? Game.instance.CurrentManagedClub.currentTactics : InternationalController.Instance.ManagedAssociation.CurrentTactics;
      switch (tacticResetReason)
      {
        case TacticsController.TacticResetReason.NewGame:
        case TacticsController.TacticResetReason.NewSession:
          if (global::UI.IsClubMode)
          {
            this.MainSceneTactics.inst.formationid = Team.PickFormation(Game.instance.CurrentManagedClubId);
            Game.instance.CurrentManagedClub.currentTactics.inst.formationid = this.MainSceneTactics.inst.formationid;
            break;
          }
          break;
        case TacticsController.TacticResetReason.SetupObject:
        case TacticsController.TacticResetReason.SwitchMode:
          if (!firstLoad)
          {
            this.tacticsScreen.ReInitialiseTactics();
            break;
          }
          break;
      }
    }
    if (global::UI.IsClubMode && !Game.instance.CurrentManagedClub.AssignedInitialTactics)
    {
      Game.instance.CurrentManagedClub.AssignedInitialTactics = true;
      this.AutoPickTeam();
    }
    else if (!global::UI.IsClubMode && !InternationalController.Instance.ManagedAssociation.AssignedInitialTactics)
    {
      InternationalController.Instance.ManagedAssociation.AssignedInitialTactics = true;
      this.AutoPickTeam();
    }
    this.TacticsPlayers.Clear();
    if (CustomFormationController.GetInstance() != null && CustomFormationController.GetInstance().TacticSpaces != null)
      CustomFormationController.GetInstance().TacticSpaces.Clear();
    this.squadPlayers.Clear();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) (global::UI.IsClubMode ? Game.CurrentUserClubData.squad : InternationalController.Instance.ManagedAssociation.Data.Squad).Players)
    {
      if (!((IEnumerable<int>) this.MainSceneTactics.lineUp).Contains<int>(player.Id))
        this.squadPlayers.Add(player.Id);
    }
    this.squadPlayers.Sort(new Comparison<int>(CustomSort.SortByRatingQuickOnlyDesc));
    this.NextFixture = FixtureListHelpers.GetNextFixtureForTeam(TacticsController.CurrentTeamID, TacticsController.GameMode);
    this.SetupInstructionRoles();
    CustomFormationController.GetInstance().InitCurrentFormation();
  }

  public void InitMatchTactics(cTactics matchTactics, cPlayerStats[] playerStats)
  {
    this.SetMatchTacticsObjects();
    this.TacticsPlayers.Clear();
    CustomFormationController.GetInstance().TacticSpaces.Clear();
    this.MatchTactics = matchTactics;
    this.MatchPlayerStats = playerStats;
    this.MatchPlayerIdTactics = new cTactics();
    if (this.MainSceneTactics != null)
    {
      Array.Copy((Array) this.MainSceneTactics.lineUp, (Array) this.MatchPlayerIdTactics.lineUp, this.MainSceneTactics.lineUp.Length);
      this.MatchPlayerIdTactics.inst = this.MainSceneTactics.inst;
    }
    else
    {
      cTactics tacticsObjectForMatch = this.GetTacticsObjectForMatch();
      Array.Copy((Array) tacticsObjectForMatch.lineUp, (Array) this.MatchPlayerIdTactics.lineUp, tacticsObjectForMatch.lineUp.Length);
      this.MatchPlayerIdTactics.inst = tacticsObjectForMatch.inst;
    }
    this.ModifiedMatchPlayerIdTactics = new cTactics();
    Array.Copy((Array) this.MatchPlayerIdTactics.lineUp, (Array) this.ModifiedMatchPlayerIdTactics.lineUp, this.MatchPlayerIdTactics.lineUp.Length);
    this.subPlayers = ((IEnumerable<int>) this.MatchPlayerIdTactics.lineUp).Skip<int>(11).Take<int>(7).ToList<int>();
    CustomFormationController.GetInstance().InitCurrentFormation();
    this.tacticsScreen = TacticsParent.Instance.gameObject.GetComponent<TacticsScreen>();
    this.tacticsScreen.InitTacticsScreen();
    this.SetupInstructionRoles();
    this.pendingSubCount = 0;
    this.pendingSubs.Clear();
    this.subsUsed = 0;
  }

  private void SetMatchTacticsObjects()
  {
    cTactics tacticsObjectForMatch = this.GetTacticsObjectForMatch();
    this.MainSceneTactics = tacticsObjectForMatch;
    this.MatchTactics = new cTactics();
    this.CopyTacticsData(tacticsObjectForMatch, this.MatchTactics);
    this.ModifiedMatchTactics = new cTactics();
    this.CopyTacticsData(tacticsObjectForMatch, this.ModifiedMatchTactics);
    this.CachedFormation = (int) this.MatchTactics.inst.formationid;
    this.hasFormationBeenAltered = false;
  }

  private cTactics GetTacticsObjectForMatch()
  {
    return !Game.instance.g_matchday_nextfix.IsClubMode ? Game.instance.InternationalController.ManagedAssociation.CurrentTactics : Game.instance.CurrentManagedClub.currentTactics;
  }

  public void UpdateAllPlayersMatchStats()
  {
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
      this.TacticsPlayers[index].UpdateMatchStats();
  }

  public bool InStartingLineUp(int playerID)
  {
    return ((IEnumerable<int>) this.MainSceneTactics.lineUp).Contains<int>(playerID);
  }

  public void ConfirmedTactics()
  {
    if (this.pendingSubs.Count > 0)
    {
      this.subsUsed += this.pendingSubs.Count;
      for (int index = 0; index < this.pendingSubs.Count; ++index)
        this.SetSubbedOff(this.pendingSubs[index]);
      this.pendingSubs.Clear();
      this.pendingSubCount = 0;
    }
    Array.Copy((Array) this.ModifiedMatchPlayerIdTactics.lineUp, (Array) this.MatchPlayerIdTactics.lineUp, this.ModifiedMatchPlayerIdTactics.lineUp.Length);
    this.subPlayers.RemoveAll((Predicate<int>) (i => ((IEnumerable<int>) this.MatchPlayerIdTactics.lineUp).ToList<int>().GetRange(0, 11).Contains(i)));
    this.SetTacticsAreas();
    TacticsController.TacticsPending = false;
  }

  public TacticsPlayer GetTacticsPlayerByLineupNum(int lineupNum)
  {
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      if (this.TacticsPlayers[index].LineupIndex == lineupNum)
        return this.TacticsPlayers[index];
    }
    return (TacticsPlayer) null;
  }

  public TacticsPlayer GetTacticsPlayerByID(int id)
  {
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      if (this.TacticsPlayers[index].PlayerID == id)
        return this.TacticsPlayers[index];
    }
    return (TacticsPlayer) null;
  }

  public void ResetTacticsToCache()
  {
    if (this.ModifiedMatchPlayerIdTacticsCache == null || this.ModifiedMatchTacticsCache == null)
    {
      this.CancelTactics();
    }
    else
    {
      string str1 = "CACHED LINEUP ";
      for (int index = 0; index < this.ModifiedMatchTacticsCache.lineUp.Length; ++index)
        str1 = $"{str1}{this.ModifiedMatchTacticsCache.lineUp[index].ToString()}:";
      string str2 = "MOD LINEUP ";
      for (int index = 0; index < this.ModifiedMatchTactics.lineUp.Length; ++index)
        str2 = $"{str2}{this.ModifiedMatchTactics.lineUp[index].ToString()}:";
      this.pendingSubs = this.cachedPendingSubs;
      this.CopyTacticsData(this.ModifiedMatchTacticsCache, this.ModifiedMatchTactics);
      this.CopyTacticsData(this.ModifiedMatchPlayerIdTacticsCache, this.ModifiedMatchPlayerIdTactics);
      Array.Copy((Array) this.ModifiedMatchTactics.lineUp, (Array) this.MatchTactics.lineUp, this.ModifiedMatchTactics.lineUp.Length);
      Array.Copy((Array) this.ModifiedMatchPlayerIdTactics.lineUp, (Array) this.MatchPlayerIdTactics.lineUp, this.ModifiedMatchPlayerIdTactics.lineUp.Length);
      this.SetFormationID(this.CachedFormation);
      this.SetTacticsAreas();
      for (int index = 0; index < this.TacticsPlayers.Count; ++index)
      {
        this.TacticsPlayers[index].UpdateMatchStats();
        this.TacticsPlayers[index].UpdatePlayer();
        if (this.pendingSubs.Contains(this.TacticsPlayers[index].PlayerID))
          this.TacticsPlayers[index].SetSubOnImage(false);
        if (this.subPlayers.Contains(this.TacticsPlayers[index].PlayerID))
          this.TacticsPlayers[index].SetSubOffImage(false);
        if (this.TacticsPlayers[index].YellowCardCount == 1)
        {
          this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(false);
          this.TacticsPlayers[index].transform.Find("YC").gameObject.SetActive(true);
        }
        else if (this.TacticsPlayers[index].YellowCardCount > 1)
        {
          this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(true);
        }
        else
        {
          this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(false);
          this.TacticsPlayers[index].transform.Find("YC").gameObject.SetActive(false);
        }
      }
      this.pendingSubCount = 0;
      this.pendingSubs.Clear();
      TacticsController.TacticsPending = false;
      this.tacticsScreen.ReInitialiseTactics();
    }
  }

  public void CancelTactics()
  {
    this.ModifiedMatchTactics.inst.copy(this.MatchTactics.inst);
    Array.Copy((Array) this.MatchTactics.lineUp, (Array) this.ModifiedMatchTactics.lineUp, this.MatchTactics.lineUp.Length);
    Array.Copy((Array) this.MatchPlayerIdTactics.lineUp, (Array) this.ModifiedMatchPlayerIdTactics.lineUp, this.MatchPlayerIdTactics.lineUp.Length);
    this.SetFormationID((int) this.MatchTactics.inst.formationid);
    this.tacticsScreen.ReInitialiseTactics();
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      this.TacticsPlayers[index].UpdatePlayer();
      if (this.pendingSubs.Contains(this.TacticsPlayers[index].PlayerID))
        this.TacticsPlayers[index].SetSubOnImage(false);
      if (this.subPlayers.Contains(this.TacticsPlayers[index].PlayerID))
        this.TacticsPlayers[index].SetSubOffImage(false);
      if (this.TacticsPlayers[index].YellowCardCount == 1)
      {
        this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(false);
        this.TacticsPlayers[index].transform.Find("YC").gameObject.SetActive(true);
      }
      else if (this.TacticsPlayers[index].YellowCardCount > 1)
      {
        this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(true);
      }
      else
      {
        this.TacticsPlayers[index].transform.Find("RC").gameObject.SetActive(false);
        this.TacticsPlayers[index].transform.Find("YC").gameObject.SetActive(false);
      }
    }
    this.pendingSubCount = 0;
    this.pendingSubs.Clear();
    TacticsController.TacticsPending = false;
  }

  public bool MatchTacticsChanged()
  {
    int num = this.MatchTactics.inst.equal(this.ModifiedMatchTactics.inst) ? 1 : 0;
    bool flag = ((IEnumerable<int>) this.MatchTactics.lineUp).SequenceEqual<int>((IEnumerable<int>) this.ModifiedMatchTactics.lineUp);
    return num != 0 || flag;
  }

  public bool MatchLineUpChanged()
  {
    for (int index = 0; index < this.MatchTactics.lineUp.Length; ++index)
    {
      if (this.MatchTactics.lineUp[index] != this.ModifiedMatchTactics.lineUp[index])
        return true;
    }
    return false;
  }

  public bool SubsLeft()
  {
    return !TacticsController.IsMatchTactics || this.subsUsed + this.pendingSubCount < NumberOfSubs.GetMaxSubsInGame();
  }

  private bool PendingSubsLeft() => this.pendingSubCount < 3;

  public void SetPlayerYellowCards(int playerID)
  {
    bool flag = false;
    if (this.TacticsPlayers != null)
    {
      for (int index = 0; index < this.TacticsPlayers.Count; ++index)
      {
        if (this.TacticsPlayers[index].PlayerID == playerID)
        {
          flag = true;
          ++this.TacticsPlayers[index].YellowCardCount;
        }
      }
    }
    if (!flag)
    {
      string str1 = "";
      for (int index = 0; index < this.TacticsPlayers.Count; ++index)
      {
        if ((UnityEngine.Object) this.TacticsPlayers[index] != (UnityEngine.Object) null)
        {
          string[] strArray = new string[7]
          {
            str1,
            ";",
            index.ToString(),
            ",",
            null,
            null,
            null
          };
          int num = this.TacticsPlayers[index].LineupIndex;
          strArray[4] = num.ToString();
          strArray[5] = ",";
          num = this.TacticsPlayers[index].PlayerID;
          strArray[6] = num.ToString();
          str1 = string.Concat(strArray);
        }
        else
          str1 = $"{str1};{index.ToString()},NULL,NULL";
      }
      if ((UnityEngine.Object) SeController.instance != (UnityEngine.Object) null)
        str1 = $"{str1};{engineStates.GetConstantName(SeController.instance.match.currentState.engineState).ToString()}";
      string str2;
      try
      {
        str2 = Game.playerData(playerID).ShortName;
      }
      catch
      {
        str2 = "INVALID ID";
      }
      CrashReportLogging.Log($"Error finding tactics player for ID {playerID.ToString()}({str2}) CURRENT STATE {str1}");
    }
    if (!this.yellowCardCache.ContainsKey(playerID))
      this.yellowCardCache.Add(playerID, 1);
    else
      this.yellowCardCache[playerID]++;
  }

  public void SetSubbedOn(int playerID)
  {
    TacticsPlayer tacticsPlayer = this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID));
    if ((UnityEngine.Object) tacticsPlayer != (UnityEngine.Object) null)
      tacticsPlayer.SubbedOn = true;
    if (!this.subbedOnCache.Contains(playerID))
      this.subbedOnCache.Add(playerID);
    RolesScreen.SetRolesScreenNeedsRefresh();
  }

  public void SetSubbedOff(int playerID)
  {
    TacticsPlayer tacticsPlayer = this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID));
    if ((UnityEngine.Object) tacticsPlayer == (UnityEngine.Object) null)
      CrashReportLogging.Log("SetSubbedOff(). player is null for playerID: " + playerID.ToString());
    tacticsPlayer.SubbedOff = true;
    tacticsPlayer.PotentialSubOff = false;
    if (this.subbedOffCache.Contains(playerID))
      return;
    this.subbedOffCache.Add(playerID);
  }

  public bool SubOffConfirmed(int playerID)
  {
    TacticsPlayer tacticsPlayer = this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID));
    int num;
    bool flag = (num = !tacticsPlayer.PotentialSubOff ? 1 : 0) != 0;
    tacticsPlayer.SubbedOff = num != 0;
    return flag;
  }

  public void SetSubCancelled(int playerID)
  {
    this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID)).SubbedOn = false;
    if (this.subbedOnCache.Contains(playerID))
      this.subbedOnCache.Remove(playerID);
    if (!this.subbedOffCache.Contains(playerID))
      return;
    this.subbedOffCache.Remove(playerID);
  }

  public void SetPlayerSubs()
  {
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      if (this.subbedOnCache.Contains(this.TacticsPlayers[index].PlayerID))
        this.TacticsPlayers[index].SetSubOnImage(true);
      else
        this.TacticsPlayers[index].SetSubOnImage(false);
      if (this.subbedOffCache.Contains(this.TacticsPlayers[index].PlayerID))
        this.TacticsPlayers[index].SetSubOffImage(true);
      else
        this.TacticsPlayers[index].SetSubOffImage(false);
    }
  }

  public void SetPlayerYellowCards()
  {
    if (this.TacticsPlayers == null || this.yellowCardCache == null)
      return;
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      this.TacticsPlayers[index].YellowCardCount = !this.yellowCardCache.ContainsKey(this.TacticsPlayers[index].PlayerID) ? 0 : this.yellowCardCache[this.TacticsPlayers[index].PlayerID];
      this.TacticsPlayers[index].SentOff = this.sentOffCache.ContainsKey(this.TacticsPlayers[index].PlayerID);
      this.TacticsPlayers[index].UpdateMatchStats();
    }
  }

  public void SetPlayerToSentOff(int playerID)
  {
    this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID)).SentOff = true;
    if (this.sentOffCache.ContainsKey(playerID))
      return;
    this.sentOffCache.Add(playerID, true);
  }

  public void SetPlayerInjured(int playerID, TeamID team, float time)
  {
    this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID)).Injured = true;
    RatingsParent.Instance.eventsMan.AddEvent(new RatingsChangeEvent(playerID, team, time, RatingsEventType.Injury));
  }

  public void SetFormationID(int formationID)
  {
    this.GetTacticsReference().inst.formationid = (byte) formationID;
    Action<int> formationChanged = TacticsController.OnFormationChanged;
    if (formationChanged == null)
      return;
    formationChanged(formationID);
  }

  private void SetupInstructionRoles()
  {
    this.captainPlayerID = this.GetTacticsReference().inst.captainid;
    this.penaltyPlayerID = this.GetTacticsReference().inst.penaltytakerid;
    this.freeKickLeftPlayerID = this.GetTacticsReference().inst.deadballtakerleftid;
    this.freeKickRightPlayerID = this.GetTacticsReference().inst.deadballtakerrightid;
    this.cornerLeftPlayerID = this.GetTacticsReference().inst.cornertakerleftid;
    this.cornerRightPlayerID = this.GetTacticsReference().inst.cornertakerrightid;
    this.penaltyLineupIndex = Array.IndexOf<int>(this.GetTacticsReference().lineUp, this.penaltyPlayerID);
    this.freeKickLeftLineupIndex = Array.IndexOf<int>(this.GetTacticsReference().lineUp, this.freeKickLeftPlayerID);
    this.freeKickRightLineupIndex = Array.IndexOf<int>(this.GetTacticsReference().lineUp, this.freeKickRightPlayerID);
    this.cornerLeftLineupIndex = Array.IndexOf<int>(this.GetTacticsReference().lineUp, this.cornerLeftPlayerID);
    this.cornerRightLineupIndex = Array.IndexOf<int>(this.GetTacticsReference().lineUp, this.cornerRightPlayerID);
  }

  public List<global::Tactics.PlayerRoles> GetPlayerRoles(int lineupIndex)
  {
    int formationid = (int) this.GetTacticsReference().inst.formationid;
    global::Tactics.TacticalPos tacticalPosFromPosition = global::Tactics.GetTacticalPosFromPosition(FormationData.Formations[formationid].PosData[lineupIndex].pos);
    return ((IEnumerable<global::Tactics.PlayerRoles>) global::Tactics.AvailableRoles[tacticalPosFromPosition]).ToList<global::Tactics.PlayerRoles>();
  }

  public List<global::Tactics.PlayerRoles> GetUpdatedPlayerRoles(int lineupIndex)
  {
    global::Tactics.TacticalPos tacticalPosFromPosition = global::Tactics.GetTacticalPosFromPosition(CustomFormationController.GetInstance().CurrentFormation[lineupIndex].pos);
    return ((IEnumerable<global::Tactics.PlayerRoles>) global::Tactics.AvailableRoles[tacticalPosFromPosition]).ToList<global::Tactics.PlayerRoles>();
  }

  public List<TacticsController.TacticsInstructionRole> GetInstructionRoles(int playerID)
  {
    List<TacticsController.TacticsInstructionRole> instructionRoles = new List<TacticsController.TacticsInstructionRole>();
    if (this.captainPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.CAPTAIN);
    if (this.penaltyPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.PEN_TAKER);
    if (this.freeKickLeftPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.FK_LEFT);
    if (this.freeKickRightPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.FK_RIGHT);
    if (this.cornerLeftPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.CORNER_LEFT);
    if (this.cornerRightPlayerID == playerID)
      instructionRoles.Add(TacticsController.TacticsInstructionRole.CORNER_RIGHT);
    return instructionRoles;
  }

  public void AssignInstructionRole(TacticsController.TacticsInstructionRole role, int lineupIndex)
  {
    int playerID = this.GetPlayerIDTactics().lineUp[lineupIndex];
    this.AddInstructionRole(role, playerID);
    this.SetPlayerInstructionID(role, playerID);
    this.SetPlayerInstructionIndex(role, (byte) lineupIndex);
    TacticsPresetController.UpdateCustomPreset();
    int num = (UnityEngine.Object) TacticsControlsParent.Instance != (UnityEngine.Object) null ? 1 : 0;
  }

  public void AssignInstructionRole(
    int playerID,
    int lineupIndex,
    TacticsController.TacticsInstructionRole role)
  {
    this.AddInstructionRole(role, playerID);
    this.SetPlayerInstructionID(role, playerID);
    this.SetPlayerInstructionIndex(role, (byte) lineupIndex);
    TacticsPresetController.UpdateCustomPreset();
    int num = (UnityEngine.Object) TacticsControlsParent.Instance != (UnityEngine.Object) null ? 1 : 0;
  }

  public int GetPlayerRoleIndex(int lineupIndex)
  {
    return this.GetTacticsReference().inst.playerRoles[lineupIndex].value;
  }

  public void SetPlayerRole(int lineupIndex, int roleIndex)
  {
    this.GetTacticsReference().inst.playerRoles[lineupIndex].value = roleIndex;
  }

  private byte GetPlayerInstructionIndex(TacticsController.TacticsInstructionRole role)
  {
    switch (role)
    {
      case TacticsController.TacticsInstructionRole.CAPTAIN:
        return this.GetTacticsReference().inst.captain.value;
      case TacticsController.TacticsInstructionRole.PEN_TAKER:
        return this.GetTacticsReference().inst.penaltytaker.value;
      case TacticsController.TacticsInstructionRole.FK_LEFT:
        return this.GetTacticsReference().inst.deadballtakerleft.value;
      case TacticsController.TacticsInstructionRole.FK_RIGHT:
        return this.GetTacticsReference().inst.deadballtakerright.value;
      case TacticsController.TacticsInstructionRole.CORNER_LEFT:
        return this.GetTacticsReference().inst.cornertakerleft.value;
      case TacticsController.TacticsInstructionRole.CORNER_RIGHT:
        return this.GetTacticsReference().inst.cornertakerright.value;
      default:
        return 7;
    }
  }

  private int GetPlayerInstructionID(TacticsController.TacticsInstructionRole role)
  {
    switch (role)
    {
      case TacticsController.TacticsInstructionRole.CAPTAIN:
        return this.GetTacticsReference().inst.captainid;
      case TacticsController.TacticsInstructionRole.PEN_TAKER:
        return this.GetTacticsReference().inst.penaltytakerid;
      case TacticsController.TacticsInstructionRole.FK_LEFT:
        return this.GetTacticsReference().inst.deadballtakerleftid;
      case TacticsController.TacticsInstructionRole.FK_RIGHT:
        return this.GetTacticsReference().inst.deadballtakerrightid;
      case TacticsController.TacticsInstructionRole.CORNER_LEFT:
        return this.GetTacticsReference().inst.cornertakerleftid;
      case TacticsController.TacticsInstructionRole.CORNER_RIGHT:
        return this.GetTacticsReference().inst.cornertakerrightid;
      default:
        return 7;
    }
  }

  private void SetPlayerInstructionIndex(
    TacticsController.TacticsInstructionRole role,
    byte playerIx)
  {
    switch (role)
    {
      case TacticsController.TacticsInstructionRole.CAPTAIN:
        this.GetTacticsReference().inst.captain.value = playerIx;
        break;
      case TacticsController.TacticsInstructionRole.PEN_TAKER:
        this.GetTacticsReference().inst.penaltytaker.value = playerIx;
        break;
      case TacticsController.TacticsInstructionRole.FK_LEFT:
        this.GetTacticsReference().inst.deadballtakerleft.value = playerIx;
        break;
      case TacticsController.TacticsInstructionRole.FK_RIGHT:
        this.GetTacticsReference().inst.deadballtakerright.value = playerIx;
        break;
      case TacticsController.TacticsInstructionRole.CORNER_LEFT:
        this.GetTacticsReference().inst.cornertakerleft.value = playerIx;
        break;
      case TacticsController.TacticsInstructionRole.CORNER_RIGHT:
        this.GetTacticsReference().inst.cornertakerright.value = playerIx;
        break;
    }
    if (TacticsController.IsMatchTactics)
      this.haveInstructionsBeenChanged = true;
    ObjectivesController.Instance.UpdateDailyObjective(ClubObjectiveSubType.DailyAssignSetPieceTaker);
  }

  private void SetPlayerInstructionID(TacticsController.TacticsInstructionRole role, int playerID)
  {
    switch (role)
    {
      case TacticsController.TacticsInstructionRole.CAPTAIN:
        this.GetTacticsReference().inst.captainid = playerID;
        break;
      case TacticsController.TacticsInstructionRole.PEN_TAKER:
        this.GetTacticsReference().inst.penaltytakerid = playerID;
        break;
      case TacticsController.TacticsInstructionRole.FK_LEFT:
        this.GetTacticsReference().inst.deadballtakerleftid = playerID;
        break;
      case TacticsController.TacticsInstructionRole.FK_RIGHT:
        this.GetTacticsReference().inst.deadballtakerrightid = playerID;
        break;
      case TacticsController.TacticsInstructionRole.CORNER_LEFT:
        this.GetTacticsReference().inst.cornertakerleftid = playerID;
        break;
      case TacticsController.TacticsInstructionRole.CORNER_RIGHT:
        this.GetTacticsReference().inst.cornertakerrightid = playerID;
        break;
    }
    if (!TacticsController.IsMatchTactics)
      return;
    this.haveInstructionsBeenChanged = true;
  }

  private TacticsController.TacticSwapType GetSwapType(
    TacticsController.TacticsUsage player1Area,
    TacticsController.TacticsUsage player2Area)
  {
    if (player1Area == TacticsController.TacticsUsage.LINEUP && player2Area == TacticsController.TacticsUsage.LINEUP)
      return TacticsController.TacticSwapType.Lineup;
    if (player1Area == TacticsController.TacticsUsage.LINEUP && player2Area == TacticsController.TacticsUsage.SUB)
      return TacticsController.TacticSwapType.LineupSub;
    if (player1Area == TacticsController.TacticsUsage.SUB && player2Area == TacticsController.TacticsUsage.LINEUP)
      return TacticsController.TacticSwapType.SubLineup;
    if (player1Area == TacticsController.TacticsUsage.SUB && player2Area == TacticsController.TacticsUsage.SUB)
      return TacticsController.TacticSwapType.Sub;
    if (player1Area == TacticsController.TacticsUsage.SQUAD && player2Area == TacticsController.TacticsUsage.LINEUP)
      return TacticsController.TacticSwapType.SquadLineup;
    if (player1Area == TacticsController.TacticsUsage.LINEUP && player2Area == TacticsController.TacticsUsage.SQUAD)
      return TacticsController.TacticSwapType.LineupSquad;
    if (player1Area == TacticsController.TacticsUsage.SQUAD && player2Area == TacticsController.TacticsUsage.SUB)
      return TacticsController.TacticSwapType.SquadSub;
    return player1Area == TacticsController.TacticsUsage.SUB && player2Area == TacticsController.TacticsUsage.SQUAD ? TacticsController.TacticSwapType.SubSquad : TacticsController.TacticSwapType.Lineup;
  }

  public void SwapPlayer(TacticsPlayer player1, TacticsPlayer player2)
  {
    TacticsController.TacticSwapType swapType = this.GetSwapType(player1.TacticsArea, player2.TacticsArea);
    int lineupIndex1 = player1.LineupIndex;
    int lineupIndex2 = player2.LineupIndex;
    if (player1.TacticsArea != TacticsController.TacticsUsage.SQUAD && player2.TacticsArea != TacticsController.TacticsUsage.SQUAD)
    {
      this.SwapPlayerLineupValidation(player1);
      this.SwapPlayerLineupValidation(player2);
      this.MainSceneTactics.lineUp[player1.LineupIndex] = player2.PlayerID;
      this.MainSceneTactics.lineUp[player2.LineupIndex] = player1.PlayerID;
      player1.SetLineupIndex(lineupIndex2);
      player2.SetLineupIndex(lineupIndex1);
      switch (swapType)
      {
        case TacticsController.TacticSwapType.Lineup:
          this.SwapInstructionRoleIndex(player1, player2);
          break;
        case TacticsController.TacticSwapType.LineupSub:
        case TacticsController.TacticSwapType.SubLineup:
          this.SwapInstructionRoles(player1, player2);
          this.SwapTacticsArea(player1, player2);
          break;
      }
    }
    else
    {
      switch (swapType)
      {
        case TacticsController.TacticSwapType.LineupSquad:
        case TacticsController.TacticSwapType.SubSquad:
          this.AddPlayerToSquad(player1.PlayerID, player2.PlayerID);
          this.AddPlayerToLineup(player2.PlayerID, player1.LineupIndex);
          break;
        case TacticsController.TacticSwapType.SquadLineup:
        case TacticsController.TacticSwapType.SquadSub:
          this.AddPlayerToSquad(player2.PlayerID, player1.PlayerID);
          this.AddPlayerToLineup(player1.PlayerID, player2.LineupIndex);
          break;
      }
      player1.SetLineupIndex(lineupIndex2);
      player2.SetLineupIndex(lineupIndex1);
      this.SwapInstructionRoles(player1, player2);
      this.SwapTacticsArea(player1, player2);
    }
    player1.UpdatePlayer();
    player2.UpdatePlayer();
    this.tacticsScreen.UpdateTeamCohesion();
  }

  private void SwapPlayerLineupValidation(TacticsPlayer player)
  {
    if (player.LineupIndex >= 0 && player.LineupIndex < this.MainSceneTactics.lineUp.Length)
      return;
    CrashReportLogging.Log($"SM25-2112 - {Game.playerData(player.PlayerID).Name}'s lineupIndex is invalid. Index = {player.LineupIndex} | " + $"Tactics LineUp Length = {this.MainSceneTactics.lineUp.Length}");
  }

  public bool TacticsAreValid()
  {
    return TacticsController.GameMode == GameMode.Club ? this.ClubPlayersValid() : this.InternationalPlayersValid();
  }

  public bool ClubPlayersValid()
  {
    if (this.MainSceneTactics == null)
      return false;
    bool flag = true;
    for (int index = 0; index < this.MainSceneTactics.lineUp.Length; ++index)
    {
      PlayerData pd = Game.playerData(this.MainSceneTactics.lineUp[index]);
      int lineupIndex = index;
      if ((int) pd.ClubId != (int) Game.GetCurrentUserClubID())
      {
        int playerId = Team.PickBestReplacementPlayer(pd);
        CrashReportLogging.LogToConsole($"Replacing player: {pd.Id} with {playerId}");
        MessageManager.TransferCausedLineupChange(pd.Id);
        this.MainSceneTactics.lineUp[index] = playerId;
        PlayerData removedSubPlayerData = Game.playerData(playerId);
        removedSubPlayerData.SetFirstTeam();
        Team.replaceSubstitutePlayer(removedSubPlayerData, pd);
        flag = false;
      }
      if ((UnityEngine.Object) this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id && i.LineupIndex == lineupIndex)) == (UnityEngine.Object) null)
        flag = false;
      if ((UnityEngine.Object) this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id)) != (UnityEngine.Object) null && !this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id)).StatsStillValid())
        flag = false;
    }
    if (flag)
    {
      for (int index = 0; index < this.squadPlayers.Count; ++index)
      {
        PlayerData playerData = Game.playerData(this.squadPlayers[index]);
        if ((int) playerData.ClubId != (int) Game.GetCurrentUserClubID() || !Game.playerData(playerData.Id).IsFirstTeam)
          flag = false;
      }
    }
    return flag;
  }

  public bool InternationalPlayersValid()
  {
    if (this.MainSceneTactics == null)
      return false;
    bool flag1 = true;
    bool flag2 = true;
    for (int index = 0; index < this.MainSceneTactics.lineUp.Length; ++index)
    {
      int lineupIndex = index;
      PlayerData pd = Game.playerData(this.MainSceneTactics.lineUp[index]);
      if (!pd.IsInInternationalSquad)
      {
        flag1 = false;
        break;
      }
      if ((UnityEngine.Object) this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id && i.LineupIndex == lineupIndex)) == (UnityEngine.Object) null)
      {
        flag1 = false;
        break;
      }
      if ((UnityEngine.Object) this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id)) != (UnityEngine.Object) null && !this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == pd.Id)).StatsStillValid())
        flag2 = false;
    }
    if (flag1)
    {
      for (int index = 0; index < this.squadPlayers.Count; ++index)
      {
        if (!Game.playerData(this.squadPlayers[index]).IsInInternationalSquad)
          flag1 = false;
      }
    }
    if (!flag1)
      this.AutoPickTeam();
    if (!flag2)
      flag1 = false;
    return flag1;
  }

  public void AutoPickIfInvalid()
  {
    if (TacticsController.IsMatchTactics || this.MainSceneTactics == null)
      return;
    bool flag = true;
    List<int> list = ((IEnumerable<int>) this.MainSceneTactics.lineUp).ToList<int>();
    if (!Game.playerData(list[0]).IsGoalKeeper)
    {
      flag = false;
      UnityEngine.Debug.LogError((object) "TacticsController: Goalkeeper not in goal, calling AutoPick");
    }
    if (list.Count<int>((Func<int, bool>) (x => x == -1)) > 0)
    {
      flag = false;
      UnityEngine.Debug.LogError((object) "TacticsController: Player with ID 0, calling AutoPick");
    }
    if (list.Distinct<int>().Count<int>() != list.Count)
    {
      flag = false;
      UnityEngine.Debug.LogError((object) "TacticsController: players duplicated in lineup, calling AutoPick");
    }
    if (flag)
      return;
    this.AutoPickTeam();
  }

  private void AddPlayerToSquad(int addPlayerID, int removePlayerID)
  {
    this.squadPlayers[this.squadPlayers.IndexOf(removePlayerID)] = addPlayerID;
  }

  private void AddPlayerToLineup(int playerID, int lineupIndex)
  {
    this.MainSceneTactics.lineUp[lineupIndex] = playerID;
  }

  public bool SwapPlayersMatch(int player1id, int player2id)
  {
    TacticsPlayer player1 = (TacticsPlayer) null;
    TacticsPlayer tacticsPlayer = (TacticsPlayer) null;
    for (int index = 0; index < this.TacticsPlayers.Count; ++index)
    {
      if (this.TacticsPlayers[index].PlayerID == player1id)
        player1 = this.TacticsPlayers[index];
      else if (this.TacticsPlayers[index].PlayerID == player2id)
        tacticsPlayer = this.TacticsPlayers[index];
    }
    if ((UnityEngine.Object) player1 == (UnityEngine.Object) null || (UnityEngine.Object) tacticsPlayer == (UnityEngine.Object) null)
      return false;
    int num = this.SwapPlayersMatch(player1, tacticsPlayer) ? 1 : 0;
    if (num == 0)
      return num != 0;
    player1.SwapWithPlayer(tacticsPlayer);
    SeController.instance.ApplyTacticsChanges();
    return num != 0;
  }

  public bool IsPlayerSubbedOn(int playerID)
  {
    if (!TacticsController.IsMatchTactics)
      return false;
    int indexInLineup1 = TacticsScreen.Instance.GetIndexInLineup(playerID, TacticsController.Instance.MatchPlayerIdTactics.lineUp);
    int indexInLineup2 = TacticsScreen.Instance.GetIndexInLineup(playerID, TacticsController.Instance.MainSceneTactics.lineUp);
    return indexInLineup1 <= 10 && indexInLineup2 > 10;
  }

  public bool SwapPlayersMatch(TacticsPlayer player1, TacticsPlayer player2)
  {
    TacticsController.TacticSwapType swapType = this.GetSwapType(player1.TacticsArea, player2.TacticsArea);
    bool flag1 = this.pendingSubs.Contains(player1.PlayerID);
    bool flag2 = this.pendingSubs.Contains(player2.PlayerID);
    bool flag3 = this.subPlayers.Contains(player1.PlayerID);
    bool flag4 = this.subPlayers.Contains(player2.PlayerID);
    int num = player1.TacticsArea != TacticsController.TacticsUsage.LINEUP ? 0 : (player2.TacticsArea == TacticsController.TacticsUsage.LINEUP ? 1 : 0);
    bool flag5 = false;
    bool flag6 = false;
    switch (swapType)
    {
      case TacticsController.TacticSwapType.Lineup:
        flag5 = true;
        player1.PotentialSubOff = false;
        player2.PotentialSubOff = false;
        this.SwapInstructionRoleIndex(player1, player2);
        player1.SetSubOnImage(this.IsPlayerSubbedOn(player1.PlayerID) || player1.IsPotentialSubOn());
        player2.SetSubOnImage(this.IsPlayerSubbedOn(player2.PlayerID) || player2.IsPotentialSubOn());
        break;
      case TacticsController.TacticSwapType.LineupSub:
        if (flag3 & flag2)
        {
          --this.pendingSubCount;
          this.pendingSubs.Remove(player2.PlayerID);
          player2.PotentialSubOff = false;
          player1.PotentialSubOff = false;
          player1.SetSubOnImage(false);
          player2.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          break;
        }
        if (!flag3 & flag2)
        {
          this.pendingSubs[this.pendingSubs.IndexOf(player2.PlayerID)] = player1.PlayerID;
          player1.PotentialSubOff = true;
          player2.PotentialSubOff = false;
          player1.SetSubOffImage(true);
          player1.SetSubOnImage(false);
          player2.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          break;
        }
        if (flag3 & flag4)
        {
          player1.PotentialSubOff = true;
          player2.PotentialSubOff = false;
          player1.SetSubOnImage(false);
          player1.SetSubOffImage(true);
          player2.SetSubOnImage(true);
          player2.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          ++this.pendingSubCount;
          break;
        }
        if (this.SubsLeft())
        {
          ++this.pendingSubCount;
          this.pendingSubs.Add(player1.PlayerID);
          player1.PotentialSubOff = true;
          player2.PotentialSubOff = false;
          player1.SetSubOffImage(true);
          player1.SetSubOnImage(false);
          player2.SetSubOnImage(true);
          player2.SetSubOffImage(false);
          flag6 = true;
          flag5 = true;
          break;
        }
        break;
      case TacticsController.TacticSwapType.SubLineup:
        if (flag4 & flag1)
        {
          --this.pendingSubCount;
          this.pendingSubs.Remove(player1.PlayerID);
          player1.PotentialSubOff = false;
          player2.PotentialSubOff = false;
          player1.SetSubOffImage(true);
          player1.SetSubOnImage(false);
          player2.SetSubOnImage(false);
          flag5 = true;
          flag6 = true;
          break;
        }
        if (!flag4 & flag1)
        {
          this.pendingSubs[this.pendingSubs.IndexOf(player1.PlayerID)] = player2.PlayerID;
          player2.PotentialSubOff = false;
          player1.PotentialSubOff = false;
          player2.SetSubOffImage(true);
          player2.SetSubOnImage(false);
          player1.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          break;
        }
        if (!flag3 & flag2)
        {
          this.pendingSubs[this.pendingSubs.IndexOf(player2.PlayerID)] = player1.PlayerID;
          player2.PotentialSubOff = false;
          player1.PotentialSubOff = false;
          player1.SetSubOffImage(true);
          player1.SetSubOnImage(false);
          player2.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          break;
        }
        if (flag3 & flag4)
        {
          if (flag2)
          {
            player2.PotentialSubOff = true;
            player1.PotentialSubOff = false;
            player2.SetSubOnImage(false);
            player2.SetSubOffImage(true);
            player1.SetSubOnImage(true);
            player1.SetSubOffImage(false);
            flag5 = true;
            flag6 = true;
            break;
          }
          bool on = false;
          if (TacticsController.IsMatchTactics)
          {
            if (TacticsScreen.Instance.GetIndexInLineup(player2.PlayerID, TacticsController.Instance.MatchPlayerIdTactics.lineUp) <= 10)
              on = true;
            ++this.pendingSubCount;
          }
          player2.PotentialSubOff = on;
          player1.PotentialSubOff = false;
          player2.SetSubOnImage(false);
          player2.SetSubOffImage(on);
          player1.SetSubOnImage(true);
          player1.SetSubOffImage(false);
          flag5 = true;
          flag6 = true;
          TacticsController.GetInstance().SetSubCancelled(player2.PlayerID);
          break;
        }
        if (this.SubsLeft())
        {
          ++this.pendingSubCount;
          this.pendingSubs.Add(player2.PlayerID);
          player2.PotentialSubOff = true;
          player1.PotentialSubOff = false;
          player1.SetSubOnImage(true);
          player2.SetSubOffImage(true);
          player2.SetSubOnImage(false);
          player1.SetSubOffImage(false);
          flag6 = true;
          flag5 = true;
          break;
        }
        break;
      case TacticsController.TacticSwapType.Sub:
        flag5 = true;
        break;
    }
    if (flag5)
    {
      int index1 = Array.IndexOf<int>(this.ModifiedMatchTactics.lineUp, player1.LineupIndex);
      int index2 = Array.IndexOf<int>(this.ModifiedMatchTactics.lineUp, player2.LineupIndex);
      int lineupIndex1 = player1.LineupIndex;
      int lineupIndex2 = player2.LineupIndex;
      int[] numArray = new int[this.ModifiedMatchTactics.lineUp.Length];
      Array.Copy((Array) this.ModifiedMatchTactics.lineUp, (Array) numArray, this.ModifiedMatchTactics.lineUp.Length);
      numArray[index1] = player2.LineupIndex;
      numArray[index2] = player1.LineupIndex;
      this.ModifiedMatchTactics.lineUp = new int[this.ModifiedMatchTactics.lineUp.Length];
      Array.Copy((Array) numArray, (Array) this.ModifiedMatchTactics.lineUp, this.ModifiedMatchTactics.lineUp.Length);
      int[] destinationArray = new int[this.ModifiedMatchTactics.lineUp.Length];
      Array.Copy((Array) this.ModifiedMatchPlayerIdTactics.lineUp, (Array) destinationArray, destinationArray.Length);
      destinationArray[player1.LineupIndex] = player2.PlayerID;
      destinationArray[player2.LineupIndex] = player1.PlayerID;
      this.ModifiedMatchPlayerIdTactics.lineUp = destinationArray;
      player1.SetLineupIndex(lineupIndex2);
      player2.SetLineupIndex(lineupIndex1);
      if (flag6)
      {
        if (player1.PotentialSubOff)
          this.SwapInstructionRoles(player1, player2);
        else
          this.SwapInstructionRoles(player2, player1);
      }
      this.SwapTacticsArea(player1, player2);
      player1.UpdatePlayer();
      player2.UpdatePlayer();
    }
    else
      Helpers.ShowToast(Translation.GetText("swaperr-used-subs"));
    return flag5;
  }

  private void SwapInstructionRoleIndex(TacticsPlayer player1, TacticsPlayer player2)
  {
    if (player1.InstructionRoles.Count == 0 || player2.InstructionRoles.Count == 0)
      return;
    List<TacticsController.TacticsInstructionRole> list = player1.InstructionRoles.Concat<TacticsController.TacticsInstructionRole>((IEnumerable<TacticsController.TacticsInstructionRole>) player2.InstructionRoles).ToList<TacticsController.TacticsInstructionRole>();
    for (int index = 0; index < list.Count; ++index)
    {
      TacticsController.TacticsInstructionRole role = list[index];
      int playerID = 0;
      int playerIx = -1;
      if (player1.InstructionRoles.Contains(role))
      {
        playerID = player2.PlayerID;
        playerIx = player2.LineupIndex;
      }
      else if (player2.InstructionRoles.Contains(role))
      {
        playerID = player1.PlayerID;
        playerIx = player1.LineupIndex;
      }
      this.SetPlayerInstructionID(role, playerID);
      this.SetPlayerInstructionIndex(role, (byte) playerIx);
    }
  }

  private void SwapInstructionRoles(TacticsPlayer subbedOffPlayer, TacticsPlayer subbedOnPlayer)
  {
    List<TacticsController.TacticsInstructionRole> tacticsInstructionRoleList = new List<TacticsController.TacticsInstructionRole>();
    tacticsInstructionRoleList.AddRange((IEnumerable<TacticsController.TacticsInstructionRole>) subbedOffPlayer.InstructionRoles);
    for (int index = 0; index < subbedOffPlayer.InstructionRoles.Count; ++index)
      this.SetPlayerInstructionID(subbedOffPlayer.InstructionRoles[index], subbedOnPlayer.PlayerID);
    subbedOffPlayer.InstructionRoles = new List<TacticsController.TacticsInstructionRole>();
    subbedOnPlayer.InstructionRoles = tacticsInstructionRoleList;
  }

  private void AddInstructionRole(TacticsController.TacticsInstructionRole role, int playerID)
  {
    if (this.TacticsPlayers == null || this.TacticsPlayers.Count == 0)
      return;
    if (this.TacticsPlayers.Any<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.InstructionRoles.Contains(role))))
      this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.InstructionRoles.Contains(role))).InstructionRoles.Remove(role);
    this.TacticsPlayers.FirstOrDefault<TacticsPlayer>((Func<TacticsPlayer, bool>) (i => i.PlayerID == playerID)).InstructionRoles.Add(role);
  }

  private void SwapTacticsArea(TacticsPlayer player1, TacticsPlayer player2)
  {
    TacticsController.TacticsUsage tacticsArea1 = player1.TacticsArea;
    TacticsController.TacticsUsage tacticsArea2 = player2.TacticsArea;
    player1.TacticsArea = tacticsArea2;
    player2.TacticsArea = tacticsArea1;
  }

  private void SetTacticsAreas()
  {
    for (int index = 0; index < this.MatchTactics.lineUp.Length; ++index)
      this.TacticsPlayers[index].TacticsArea = this.TacticsPlayers[index].LineupIndex >= 11 ? TacticsController.TacticsUsage.SUB : TacticsController.TacticsUsage.LINEUP;
  }

  public void AutoPickTeam()
  {
    switch (TacticsController.GameMode)
    {
      case GameMode.Club:
        Game.CurrentUserClubData.SquadHealthCheck();
        break;
      case GameMode.International:
        InternationalController.Instance.SquadHealthCheck();
        CrashReportLogging.NullCheck((object) InternationalController.Instance, "InternationalController.Instance", "SM25-936");
        break;
    }
    CompetitionID competitionId = CompetitionID.None;
    eCompetitionType compType = eCompetitionType.None;
    Team team = new Team()
    {
      teamID = global::UI.GetInstance().GetUserTeamIdFromGameMode(),
      TeamType = (int) TacticsController.GameMode
    };
    CrashReportLogging.NullCheck((object) team, "tempTeam", "SM25-936");
    if (Game.instance.g_matchday_nextfix != (Fixture) null)
    {
      competitionId = Game.instance.g_matchday_nextfix.CompetitionID;
      compType = Game.instance.g_matchday_nextfix.competitiontype;
    }
    cTactics objectToCheck1 = this.GetTacticsReference();
    CrashReportLogging.NullCheck((object) objectToCheck1, "cTactics", "SM25-936");
    if (objectToCheck1 == null && App.instance.DEBUG_TOOLS_PROCESSING)
      objectToCheck1 = global::UI.IsClubMode ? Game.instance.CurrentManagedClub.currentTactics : InternationalController.Instance.ManagedAssociation.CurrentTactics;
    CrashReportLogging.NullCheck((object) objectToCheck1.inst, "cTactics.inst", "SM25-936");
    if (TacticsController.GameMode == GameMode.Club)
      team.PickClubTeam(Game.CurrentUserClubData, (int) objectToCheck1.inst.formationid, 0, compType, competitionId, false);
    else
      Team.PickInternationalTeam(team, (int) objectToCheck1.inst.formationid, 0, compType, competitionId);
    Formation formation = FormationData.Formations[(int) objectToCheck1.inst.formationid];
    CrashReportLogging.NullCheck((object) formation, "formation", "SM25-936");
    ME.Data.FormationPosData[] posData = formation.PosData;
    CrashReportLogging.NullCheck((object) posData, "formationPosData", "SM25-936");
    cTactics playerIdTactics = this.GetPlayerIDTactics();
    CrashReportLogging.NullCheck((object) playerIdTactics, "playerIdTactics", "SM25-936");
    int[] lineUp = playerIdTactics.lineUp;
    CrashReportLogging.NullCheck((object) lineUp, "lineup", "SM25-936");
    for (int index = 0; index < 18; ++index)
    {
      lineUp[index] = team.lineup[index];
      if (index < 11)
      {
        global::Tactics.TacticalPos tacticalPosFromPosition = global::Tactics.GetTacticalPosFromPosition(posData[index].pos);
        PlayerData objectToCheck2 = Game.playerData(lineUp[index]);
        CrashReportLogging.NullCheck((object) objectToCheck2, "playerData " + lineUp[index].ToString(), "SM25-936");
        global::Tactics.PlayerRoles description = (global::Tactics.PlayerRoles) objectToCheck2.GetDescription();
        int num = Array.IndexOf<global::Tactics.PlayerRoles>(global::Tactics.AvailableRoles[tacticalPosFromPosition], description);
        CrashReportLogging.NullCheck((object) objectToCheck1.inst.playerRoles, "cTactics.inst.playerRoles", "SM25-936");
        objectToCheck1.inst.playerRoles[index].value = num < 0 ? 0 : num;
      }
    }
    this.AutoPickPlayerInstructions();
    if (!((UnityEngine.Object) this.tacticsScreen != (UnityEngine.Object) null))
      return;
    CrashReportLogging.NullCheck((object) this.tacticsScreen, "tacticsScreen", "SM25-936");
    this.tacticsScreen.UpdateTacticsScreen();
  }

  internal void AutoPickPlayerInstructions()
  {
    List<PlayerAttributes> playerAttributes = new List<PlayerAttributes>();
    cTactics.Instructions inst = this.GetTacticsReference().inst;
    int[] lineUp = this.GetPlayerIDTactics().lineUp;
    for (int index = 0; index < 11; ++index)
      playerAttributes.Add(Attribs.GetAttributesForDisplay(Game.playerData(lineUp[index])));
    int playerByAttribute1 = this.GetBestStartingPlayerByAttribute(8, playerAttributes, true);
    inst.captain.value = (byte) playerByAttribute1;
    inst.captainid = lineUp[playerByAttribute1];
    int playerByAttribute2 = this.GetBestStartingPlayerByAttribute(24, playerAttributes);
    inst.penaltytaker.value = (byte) playerByAttribute2;
    inst.penaltytakerid = lineUp[playerByAttribute2];
    int playerByAttribute3 = this.GetBestStartingPlayerByAttribute(23, playerAttributes);
    inst.deadballtakerleft.value = (byte) playerByAttribute3;
    inst.deadballtakerleftid = lineUp[playerByAttribute3];
    inst.deadballtakerright.value = (byte) playerByAttribute3;
    inst.deadballtakerrightid = lineUp[playerByAttribute3];
    int playerByAttribute4 = this.GetBestStartingPlayerByAttribute(22, playerAttributes);
    inst.cornertakerleft.value = (byte) playerByAttribute4;
    inst.cornertakerleftid = lineUp[playerByAttribute4];
    inst.cornertakerright.value = (byte) playerByAttribute4;
    inst.cornertakerrightid = lineUp[playerByAttribute4];
  }

  private int GetBestStartingPlayerByAttribute(
    int attributeId,
    List<PlayerAttributes> playerAttributes,
    bool includeKeepers = false)
  {
    int index = includeKeepers ? 0 : 1;
    float num1 = -1f;
    int playerByAttribute = -1;
    for (; index < 11; ++index)
    {
      float num2 = playerAttributes[index].attrsDisplay[attributeId];
      if ((double) num2 > (double) num1)
      {
        num1 = num2;
        playerByAttribute = index;
      }
    }
    return playerByAttribute;
  }

  internal void FixFormationIfInvalid()
  {
    cTactics.Instructions instructions = global::UI.Mode == GameMode.Club ? Game.CurrentUserClub.currentTactics.inst : Game.CurrentUserManagedAssociation.CurrentTactics.inst;
    ME.Data.FormationPosData[] posData = FormationData.Formations[(int) instructions.formationid].PosData;
    bool flag = false;
    for (int index = 0; index < posData.Length; ++index)
    {
      if (posData[index].pos[0] == 0 && posData[index].pos[1] == 0)
      {
        flag = true;
        break;
      }
    }
    if (!flag)
      return;
    UnityEngine.Debug.LogError((object) "Invalid custom formation");
    instructions.formationid = (byte) 0;
  }

  public static int SwitchPosXFormationData(int posX)
  {
    switch (posX)
    {
      case 0:
        return -3;
      case 1:
        return -2;
      case 2:
        return -1;
      case 3:
        return 0;
      case 4:
        return 1;
      case 5:
        return 2;
      case 6:
        return 3;
      default:
        return 0;
    }
  }

  public int[] GetPlayerFormationPositionCounts()
  {
    int[] formationPositionCounts = new int[3];
    byte formationid = this.GetTacticsReference().inst.formationid;
    if (formationid == (byte) 32 /*0x20*/)
      return CustomFormationController.Instance.GetFormationPositionData();
    ME.Data.FormationData.FormationDataFor2DPitch formation = FormationData.GetFormation((int) formationid);
    for (int index = 0; index < formation.positions.Length; ++index)
    {
      if (formation.positions[index].pos[1] > 6)
        ++formationPositionCounts[2];
      else if (formation.positions[index].pos[1] <= 2 && formation.positions[index].pos[1] > 0)
        ++formationPositionCounts[0];
      else if (formation.positions[index].pos[1] > 0)
        ++formationPositionCounts[1];
    }
    return formationPositionCounts;
  }

  public void OnMatchResetTactics()
  {
    if (this.pendingSubs.Count <= 0)
      return;
    List<int> intList = new List<int>();
    for (int index = 0; index < this.pendingSubs.Count; ++index)
    {
      if (this.SubOffConfirmed(this.pendingSubs[index]))
        intList.Add(this.pendingSubs[index]);
    }
    this.pendingSubs = intList;
    this.pendingSubCount = intList.Count;
  }

  public static void ResetTacticsController()
  {
    TacticsController.CurrentTeamID = (short) -1;
    TacticsController.IsMatchTactics = false;
  }

  public byte GetValidFormation(byte formationID)
  {
    switch (formationID)
    {
      case 3:
      case 5:
      case 8:
        return 23;
      case 7:
        return 4;
      case 9:
        return 15;
      case 10:
      case 13:
      case 21:
        return 1;
      case 11:
        return 2;
      case 14:
        return 0;
      case 17:
        return 6;
      case 18:
        return 17;
      case 22:
        return 17;
      case 24:
        return 23;
      case 25:
        return 6;
      case 26:
        return 17;
      default:
        return 0;
    }
  }

  public enum TacticSwapType
  {
    Lineup,
    LineupSub,
    SubLineup,
    LineupSquad,
    SquadLineup,
    SubSquad,
    SquadSub,
    Sub,
    Squad,
  }

  public enum TacticsInstructionRole
  {
    NONE,
    CAPTAIN,
    PEN_TAKER,
    FK_LEFT,
    FK_RIGHT,
    CORNER_LEFT,
    CORNER_RIGHT,
  }

  public enum TacticsUsage
  {
    LINEUP,
    SUB,
    SQUAD,
    ROLES,
  }

  public enum TacticResetReason
  {
    NewGame,
    SetupObject,
    SwitchMode,
    NewSession,
    None,
  }
}
