// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRetireLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRetireLogTbl : DataServiceTbl
{
  public PlayerRetireLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerRetireLogRec>();
    this.dbConnection.CreateTable<PlayerRetireNoClubLogRec>();
  }

  [Conditional("LOG_PLAYER_RESPAWN")]
  public void AddItem(PlayerData playerData)
  {
    if (playerData.HasClub)
      this.dbConnection.Insert((object) new PlayerRetireLogRec()
      {
        Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
        ClubId = (int) playerData.ClubId,
        PlayerId = playerData.Id,
        PlayerName = playerData.ShortName,
        NationalityId = (int) playerData.CountryDataId,
        Nationality = CountryData.GetName(playerData.CountryDataId),
        Position = (int) playerData.PrimaryRole,
        DateOfBirth = playerData.DateOfBirth.ToString("yy-MM-dd"),
        Age = playerData.Age,
        Skill = (int) playerData.RatingQuick,
        Potential = (int) playerData.SupposedPotential,
        Category = playerData.RetirementCategory,
        Clubs = playerData.PreviousClubs.Count
      });
    else
      this.dbConnection.Insert((object) new PlayerRetireNoClubLogRec()
      {
        Date = Game.instance.CurrentDate.ToString("yy-MM-dd"),
        PlayerId = playerData.Id,
        PlayerName = playerData.ShortName,
        DateOfBirth = playerData.DateOfBirth.ToString("yy-MM-dd"),
        Age = playerData.Age,
        Skill = (int) playerData.RatingQuick,
        Potential = (int) playerData.SupposedPotential,
        Clubs = playerData.PreviousClubs.Count,
        NationalityId = (int) playerData.CountryDataId,
        Nationality = CountryData.GetName(playerData.CountryDataId),
        Position = (int) playerData.PrimaryRole,
        Category = playerData.RetirementCategory
      });
  }
}
