// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SquadLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SquadLogTbl : DataServiceTbl
{
  public SquadLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SquadRoleLogRec>();
    this.Command.CreateInsertCommand("SquadRoleLogRec (Season, AssociationName, CompetitionName,\r\n\t\t                            ClubName, TransferTier, Role, NumPlayers, AverageRating, Value,\r\n\t\t\t\t\t\t\t\t\tOriginalAverageAge, AverageAge, YoungestAge, OldestAge,\r\n\t\t\t\t\t\t\t\t\tNumPlayersU23, AverageRatingU23, ValueU23,\r\n\t\t\t\t\t\t\t\t\tNumPlayersO30, AverageRatingO30, ValueO30,\r\n\t\t\t\t\t\t\t\t\tKeyPlayer, FirstTeam, Rotation, Backup,\r\n\t\t\t\t\t\t\t\t\tHotProspect, Youngster, NotNeeded, None");
  }

  [Conditional("LOG_CLUB")]
  public void AddItem(SquadRoleLogRec rec) => rec.AddRow(this.Command);

  [Conditional("LOG_CLUB")]
  internal void EndOfSeasonSquadLog(short clubDataId)
  {
    string seasonId = Game.instance.g_season.SeasonID;
    Club club = Game.clubData(clubDataId);
    string name1 = club.GetName();
    string name2 = CountryData.GetName(club.AssociationId);
    string name3 = LeagueData.GetName(club.LeagueID);
    SquadRoleLogRec squadRoleLogRec1 = new SquadRoleLogRec()
    {
      Season = seasonId,
      AssociationName = name2,
      CompetitionName = name3,
      ClubName = name1,
      TransferTier = (int) club.transferTier,
      Role = "Squad",
      OriginalAverageAge = (int) club.TransferAI.SquadAnalysis.TargetStats.AverageSquadAge
    };
    SquadRoleLogRec squadRoleLogRec2 = new SquadRoleLogRec()
    {
      Season = seasonId,
      AssociationName = name2,
      CompetitionName = name3,
      ClubName = name1,
      TransferTier = (int) club.transferTier,
      Role = "Gk"
    };
    SquadRoleLogRec squadRoleLogRec3 = new SquadRoleLogRec()
    {
      Season = seasonId,
      AssociationName = name2,
      CompetitionName = name3,
      ClubName = name1,
      TransferTier = (int) club.transferTier,
      Role = "Def"
    };
    SquadRoleLogRec squadRoleLogRec4 = new SquadRoleLogRec()
    {
      Season = seasonId,
      AssociationName = name2,
      CompetitionName = name3,
      ClubName = name1,
      TransferTier = (int) club.transferTier,
      Role = "Mid"
    };
    SquadRoleLogRec squadRoleLogRec5 = new SquadRoleLogRec()
    {
      Season = seasonId,
      AssociationName = name2,
      CompetitionName = name3,
      ClubName = name1,
      TransferTier = (int) club.transferTier,
      Role = "Att"
    };
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) club.squad.Players)
    {
      switch (player.PrimaryRole)
      {
        default:
          continue;
      }
    }
  }
}
