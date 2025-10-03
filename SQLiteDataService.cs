// Decompiled with JetBrains decompiler
// Type: SQLiteDataService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.IO;
using UnityEngine;

#nullable disable
public class SQLiteDataService
{
  internal SQLiteConnection dbConnection;
  private const string StaticDatabaseFilename = "StaticData.db";

  internal ClubArchetypeTbl clubArchetypeTbl { get; set; }

  internal ContinentalCompScheduleTbl continentalCompScheduleTbl { get; set; }

  internal CupScheduleTbl cupScheduleTbl { get; set; }

  internal FormationDataTbl formationDataTbl { get; set; }

  internal FormationPositionDataTbl formationPositionDataTbl { get; set; }

  internal FormationSquadPositionDataTbl formationSquadPositionDataTbl { get; set; }

  internal StadiumBuildingTbl stadiumBuildingTbl { get; set; }

  internal StadiumBuildTimesTbl stadiumBuildTimesTbl { get; set; }

  internal StadiumPieceCapacitiesTbl StadiumPieceCapacitiesTbl { get; set; }

  internal SuperCupEntrantDataTbl SuperCupEntrantDataTbl { get; set; }

  internal TransferWindowTbl transferWindowTbl { get; set; }

  internal TransferTierTbl transferTierTbl { get; set; }

  internal SquadCompositionTbl SquadCompositionTbl { get; set; }

  internal SquadU21CompositionTbl SquadU21CompositionTbl { get; set; }

  internal PreSeasonTournamentTierTbl preseasonTournamentTierTbl { get; set; }

  internal LeagueToLeagueTransferTbl LeagueToLeagueTransferTbl { get; set; }

  internal WeightForHeightTbl WeightForHeightTbl { get; set; }

  internal void OpenSQLite(string DatabaseName, SQLiteOpenFlags permissions = SQLiteOpenFlags.ReadOnly)
  {
    this.dbConnection = new SQLiteConnection(this.DbLocation(DatabaseName), permissions);
    this.CreateTables();
  }

  private void CreateTables()
  {
    this.clubArchetypeTbl = new ClubArchetypeTbl(this.dbConnection);
    this.continentalCompScheduleTbl = new ContinentalCompScheduleTbl(this.dbConnection);
    this.cupScheduleTbl = new CupScheduleTbl(this.dbConnection);
    this.formationDataTbl = new FormationDataTbl(this.dbConnection);
    this.formationPositionDataTbl = new FormationPositionDataTbl(this.dbConnection);
    this.formationSquadPositionDataTbl = new FormationSquadPositionDataTbl(this.dbConnection);
    this.stadiumBuildingTbl = new StadiumBuildingTbl(this.dbConnection);
    this.stadiumBuildTimesTbl = new StadiumBuildTimesTbl(this.dbConnection);
    this.StadiumPieceCapacitiesTbl = new StadiumPieceCapacitiesTbl(this.dbConnection);
    this.SuperCupEntrantDataTbl = new SuperCupEntrantDataTbl(this.dbConnection);
    this.transferWindowTbl = new TransferWindowTbl(this.dbConnection);
    this.SquadCompositionTbl = new SquadCompositionTbl(this.dbConnection);
    this.SquadU21CompositionTbl = new SquadU21CompositionTbl(this.dbConnection);
    this.transferTierTbl = new TransferTierTbl(this.dbConnection);
    this.preseasonTournamentTierTbl = new PreSeasonTournamentTierTbl(this.dbConnection);
    this.LeagueToLeagueTransferTbl = new LeagueToLeagueTransferTbl(this.dbConnection);
    this.WeightForHeightTbl = new WeightForHeightTbl(this.dbConnection);
  }

  private string DbLocation(string DatabaseName)
  {
    string destFileName = $"{Application.persistentDataPath}/{DatabaseName}";
    File.Copy($"{Application.dataPath}/StreamingAssets/{DatabaseName}", destFileName, true);
    return destFileName;
  }

  internal void Start() => this.OpenSQLite("StaticData.db");

  internal void CloseConnection()
  {
    if (this.dbConnection == null)
      return;
    this.dbConnection.Close();
    this.dbConnection = (SQLiteConnection) null;
  }

  public void BeginTransaction() => this.dbConnection.BeginTransaction();

  public void EndTransaction()
  {
    this.dbConnection.Commit();
    this.CloseConnection();
  }

  public void Restore() => Game.instance.WeightForHeight.Initialise();
}
