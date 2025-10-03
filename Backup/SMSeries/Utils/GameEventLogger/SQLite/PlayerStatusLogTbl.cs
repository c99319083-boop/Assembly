// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerStatusLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerStatusLogTbl : DataServiceTbl
{
  private Dictionary<int, PlayerStatusLogTbl.PlayerStatusLogRec> ClubStatusLog = new Dictionary<int, PlayerStatusLogTbl.PlayerStatusLogRec>();
  private Dictionary<eLeagueDataId, PlayerStatusLogTbl.PlayerStatusLogRec> LeagueStatusLog = new Dictionary<eLeagueDataId, PlayerStatusLogTbl.PlayerStatusLogRec>();
  private Dictionary<int, PlayerStatusLogTbl.PlayerStatusLogRec> AssociationStatusLog = new Dictionary<int, PlayerStatusLogTbl.PlayerStatusLogRec>();

  public PlayerStatusLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerStatusLogTbl.PlayerStatusLogRec>();
    this.Command.CreateInsertCommand("PlayerStatusLogRec (Date, Type, Name, KeyPlayer, FirstTeam, Rotation, Backup,\r\n\t\t                            HotProspect, Youngster, NotNeeded, None");
  }

  [Conditional("LOG_PLAYER")]
  internal void Persist()
  {
    foreach (PlayerStatusLogTbl.PlayerStatusLogRec playerStatusLogRec in this.ClubStatusLog.Values)
      playerStatusLogRec.AddItem(this.Command);
    foreach (PlayerStatusLogTbl.PlayerStatusLogRec playerStatusLogRec in this.LeagueStatusLog.Values)
      playerStatusLogRec.AddItem(this.Command);
    foreach (PlayerStatusLogTbl.PlayerStatusLogRec playerStatusLogRec in this.AssociationStatusLog.Values)
      playerStatusLogRec.AddItem(this.Command);
    this.ClubStatusLog.Clear();
    this.LeagueStatusLog.Clear();
    this.AssociationStatusLog.Clear();
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData)
  {
    if (playerData.IsFreeAgent)
      return;
    PlayerStatusLogTbl.PlayerStatusLogRec playerStatusLogRec;
    if (!this.ClubStatusLog.TryGetValue((int) playerData.ClubId, out playerStatusLogRec))
    {
      playerStatusLogRec = new PlayerStatusLogTbl.PlayerStatusLogRec()
      {
        Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
        Type = "C",
        Name = playerData.ClubData.Name
      };
      this.ClubStatusLog.Add((int) playerData.ClubId, playerStatusLogRec);
    }
    playerStatusLogRec.AddStatus(playerData.SquadStatus);
    LeagueData leagueData;
    if (Game.instance.g_LeagueData.TryGetValue(playerData.ClubData.LeagueID, out leagueData))
    {
      if (!this.LeagueStatusLog.TryGetValue(playerData.ClubData.LeagueID, out playerStatusLogRec))
      {
        playerStatusLogRec = new PlayerStatusLogTbl.PlayerStatusLogRec()
        {
          Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
          Type = "L",
          Name = leagueData.Name
        };
        this.LeagueStatusLog.Add(playerData.ClubData.LeagueID, playerStatusLogRec);
      }
      playerStatusLogRec.AddStatus(playerData.SquadStatus);
    }
    if (!this.AssociationStatusLog.TryGetValue((int) playerData.ClubData.AssociationId, out playerStatusLogRec))
    {
      playerStatusLogRec = new PlayerStatusLogTbl.PlayerStatusLogRec()
      {
        Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
        Type = "A",
        Name = Game.instance.g_CountryData[(int) playerData.ClubData.AssociationId].Name
      };
      this.AssociationStatusLog.Add((int) playerData.AssociationID, playerStatusLogRec);
    }
    playerStatusLogRec.AddStatus(playerData.SquadStatus);
  }

  public class PlayerStatusLogRec
  {
    public string Date { get; set; }

    public string Type { get; set; }

    public string Name { get; set; }

    public int KeyPlayer { get; set; }

    public int FirstTeam { get; set; }

    public int Rotation { get; set; }

    public int Backup { get; set; }

    public int HotProspect { get; set; }

    public int Youngster { get; set; }

    public int NotNeeded { get; set; }

    public int None { get; set; }

    internal void AddStatus(ePlayerSquadStatus squadStatus)
    {
      switch (squadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
          ++this.KeyPlayer;
          break;
        case ePlayerSquadStatus.FirstTeam:
          ++this.FirstTeam;
          break;
        case ePlayerSquadStatus.Rotation:
          ++this.Rotation;
          break;
        case ePlayerSquadStatus.Backup:
          ++this.Backup;
          break;
        case ePlayerSquadStatus.HotProspect:
          ++this.HotProspect;
          break;
        case ePlayerSquadStatus.Youngster:
          ++this.Youngster;
          break;
        default:
          ++this.NotNeeded;
          break;
      }
    }

    public void AddItem(SQLiteCommand command)
    {
      command.AddRow((object) this.Date, (object) this.Type, (object) this.Name, (object) this.KeyPlayer, (object) this.FirstTeam, (object) this.Rotation, (object) this.Backup, (object) this.HotProspect, (object) this.Youngster, (object) this.NotNeeded, (object) this.None);
    }
  }
}
