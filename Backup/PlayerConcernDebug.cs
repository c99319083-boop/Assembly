// Decompiled with JetBrains decompiler
// Type: PlayerConcernDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class PlayerConcernDebug
{
  private string dataDirectoryPath = Application.persistentDataPath + "/Data";
  private List<PlayerConcernDebug.ClubConcernCount> clubConcernCountCollection = new List<PlayerConcernDebug.ClubConcernCount>();
  private List<int> playerIds = new List<int>();

  public void DebugPlayer(int playerID)
  {
    PlayerData playerData = Game.playerData(playerID);
    int clubId = (int) playerData.ClubId;
    PlayerConcernsManager playerConcernsManager = new PlayerConcernsManager();
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogClubResultsConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogClubStatusConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogColourCodeConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogContractWageConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogGameTimeConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogPlayerFormConcerns = true;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogSquadStatusConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogClubResultsConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogClubStatusConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogColourCodeConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogContractWageConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogGameTimeConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogPlayerFormConcerns = true;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogSquadStatusConcerns = true;
    if (clubId == (int) Game.instance.CurrentManagedClubId)
    {
      PlayerConcernsManagedClub concernsManagedClub = new PlayerConcernsManagedClub();
      concernsManagedClub.ContractSquadStatusExtra.Process(playerData);
      concernsManagedClub.PlayerFormExtra.Process(playerData);
      concernsManagedClub.PlayerGameTime.Process(playerData);
    }
    else
    {
      playerConcernsManager.ContractSquadStatus.Process(playerData);
      playerConcernsManager.PlayerForm.Process(playerData);
    }
    ClubResultsConcernData clubResultsConcernData = new ClubResultsConcernData((short) clubId);
    playerConcernsManager.ClubResults.Process(playerData, clubResultsConcernData);
    ClubStatusConcernData concernData = new ClubStatusConcernData((short) clubId);
    playerConcernsManager.ClubStatus.Process(playerData, concernData);
    playerConcernsManager.ColourCode.Process(playerData);
    playerConcernsManager.ContractWage.Process(playerData);
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogClubResultsConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogClubStatusConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogColourCodeConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogContractWageConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogGameTimeConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogPlayerFormConcerns = false;
    PlayerConcernsDebugger.Instance.LogAllClubConcerns.LogSquadStatusConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogClubResultsConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogClubStatusConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogColourCodeConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogContractWageConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogGameTimeConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogPlayerFormConcerns = false;
    PlayerConcernsDebugger.Instance.LogConcernsBasic.LogSquadStatusConcerns = false;
  }

  public void CreateConcernsSnapshot()
  {
    if (!Directory.Exists(this.dataDirectoryPath))
      Directory.CreateDirectory(this.dataDirectoryPath);
    using (StreamWriter streamWriter = new StreamWriter(this.dataDirectoryPath + $"/Concerns_{Game.instance.CurrentDate:yyyy_MM_dd}.csv"))
    {
      streamWriter.Write("Id,Name,Age,Rating,ClubId,ClubName,ConcernClubResults,ConcernClubStatus,ConcernColourCode,ConcernSquadStatus,ConcernWage,ConcernPlayerForm\n");
      foreach (KeyValuePair<eLeagueDataId, LeagueData> keyValuePair in Game.instance.g_LeagueData)
      {
        LeagueData leagueData = keyValuePair.Value;
        if (Game.instance.g_CountryData[(int) leagueData.AssociationID].ID == CountryAssociationID.England)
        {
          foreach (short clubId in leagueData.ClubIdList)
          {
            string name = Club.GetName(clubId);
            SortableClubPlayerList sortableListStatic = Game.clubData(clubId).squad.GetPlayersAsSortableListStatic();
            PlayerConcernDebug.ClubConcernCount clubConcernCount = new PlayerConcernDebug.ClubConcernCount();
            clubConcernCount.ClubID = clubId;
            for (int key = 0; key < sortableListStatic.Count; ++key)
            {
              PlayerData playerData = sortableListStatic[key];
              this.playerIds.Add(playerData.Id);
              if (playerData.HasConcern)
              {
                PlayerConcernsManager concerns = playerData.Concerns;
                clubConcernCount.ProcessPlayer(concerns);
                streamWriter.Write($"{playerData.WikiId.ToString()},{playerData.ShortName},{playerData.Age.ToString()},{playerData.RatingQuick.ToString()},{Club.GetClubWikiID(clubId).ToString()},{name},{(concerns.ClubResults.Concern > (sbyte) 0 ? (int) concerns.ClubResults.Concern : 0).ToString()},{(concerns.ClubStatus.Concern > (sbyte) 0 ? (int) concerns.ClubStatus.Concern : 0).ToString()},{(concerns.ColourCode.Concern > (sbyte) 0 ? (int) concerns.ColourCode.Concern : 0).ToString()},{(concerns.ContractSquadStatus.Concern > (sbyte) 0 ? (int) concerns.ContractSquadStatus.Concern : 0).ToString()},{(concerns.ContractWage.Concern > (sbyte) 0 ? (int) concerns.ContractWage.Concern : 0).ToString()},{(concerns.PlayerForm.Concern > (sbyte) 0 ? (int) concerns.PlayerForm.Concern : 0).ToString()}\n");
              }
            }
            this.clubConcernCountCollection.Add(clubConcernCount);
          }
        }
      }
    }
    this.CreateClubSummarySnaphot();
    this.CreateDetailedConcernSnapshots();
  }

  private void CreateDetailedConcernSnapshots() => this.CreateSquadStatusConcernSnapshot();

  private void CreateSquadStatusConcernSnapshot()
  {
    using (StreamWriter streamWriter = new StreamWriter(this.dataDirectoryPath + $"/SquadStatusConcerns_{Game.instance.CurrentDate:yyyy_MM_dd}.csv"))
    {
      streamWriter.Write("Id,Name,Age,Rating,ClubId,ClubName,HasConcern,SquadStatus,WantedSquadStatus,HappyWithReduced\n");
      foreach (int playerId in this.playerIds)
      {
        PlayerData playerData = Game.playerData(playerId);
        bool flag = playerData.Concerns.ContractSquadStatus.Concern > (sbyte) 0;
        ePlayerSquadStatus squadStatusForAge = playerData.GetWantedSquadStatusForAge();
        string str = "N/A";
        if (playerData.SquadStatus != ePlayerSquadStatus.NotNeeded && PlayerSquadStatus.Compare(squadStatusForAge, playerData.SquadStatus) > 0)
          str = playerData.IsPlayerHappyWithReducedSquadStatus().ToString();
        streamWriter.Write($"{playerData.WikiId.ToString()},{playerData.ShortName},{playerData.Age.ToString()},{playerData.RatingQuick.ToString()},{playerData.ClubId.ToString()},{Club.GetName(playerData.ClubId)},{flag.ToString()},{playerData.SquadStatus.ToString()},{playerData.GetWantedSquadStatusForAge().ToString()},{str}\n");
      }
    }
  }

  private void CreateClubSummarySnaphot()
  {
    using (StreamWriter streamWriter1 = new StreamWriter(this.dataDirectoryPath + $"/ConcernsSummary_{Game.instance.CurrentDate:yyyy_MM_dd}.csv"))
    {
      streamWriter1.Write("ClubId,Name,TotalCount,ClubResults,ClubStatus,ColourCode,SquadStatus,Wage,PlayerForm\n");
      foreach (PlayerConcernDebug.ClubConcernCount clubConcernCount in this.clubConcernCountCollection)
      {
        StreamWriter streamWriter2 = streamWriter1;
        string[] strArray = new string[18];
        strArray[0] = Club.GetClubWikiID(clubConcernCount.ClubID).ToString();
        strArray[1] = ",";
        strArray[2] = Club.GetName(clubConcernCount.ClubID);
        strArray[3] = ",";
        int num = clubConcernCount.TotalCount;
        strArray[4] = num.ToString();
        strArray[5] = ",";
        num = clubConcernCount.ClubResultsCount;
        strArray[6] = num.ToString();
        strArray[7] = ",";
        num = clubConcernCount.ClubStatusCount;
        strArray[8] = num.ToString();
        strArray[9] = ",";
        num = clubConcernCount.ColourCodeCount;
        strArray[10] = num.ToString();
        strArray[11] = ",";
        num = clubConcernCount.SquadStatusCount;
        strArray[12] = num.ToString();
        strArray[13] = ",";
        num = clubConcernCount.WageCount;
        strArray[14] = num.ToString();
        strArray[15] = ",";
        num = clubConcernCount.PlayerFormCount;
        strArray[16 /*0x10*/] = num.ToString();
        strArray[17] = "\n";
        string str = string.Concat(strArray);
        streamWriter2.Write(str);
      }
    }
  }

  private struct ClubConcernCount
  {
    public short ClubID { get; set; }

    public int TotalCount { get; set; }

    public int ClubResultsCount { get; set; }

    public int ClubStatusCount { get; set; }

    public int ColourCodeCount { get; set; }

    public int SquadStatusCount { get; set; }

    public int WageCount { get; set; }

    public int PlayerFormCount { get; set; }

    public void ProcessPlayer(PlayerConcernsManager playerConcerns)
    {
      bool flag = false;
      if (playerConcerns.ClubResults.Concern > (sbyte) 0)
      {
        ++this.ClubResultsCount;
        flag = true;
      }
      if (playerConcerns.ClubStatus.Concern > (sbyte) 0)
      {
        ++this.ClubStatusCount;
        flag = true;
      }
      if (playerConcerns.ColourCode.Concern > (sbyte) 0)
      {
        ++this.ColourCodeCount;
        flag = true;
      }
      if (playerConcerns.ContractSquadStatus.Concern > (sbyte) 0)
      {
        ++this.SquadStatusCount;
        flag = true;
      }
      if (playerConcerns.ContractWage.Concern > (sbyte) 0)
      {
        ++this.WageCount;
        flag = true;
      }
      if (playerConcerns.PlayerForm.Concern > (sbyte) 0)
      {
        ++this.PlayerFormCount;
        flag = true;
      }
      if (!flag)
        return;
      ++this.TotalCount;
    }
  }
}
