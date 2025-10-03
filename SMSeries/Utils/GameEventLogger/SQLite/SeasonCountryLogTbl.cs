// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonCountryLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonCountryLogTbl
{
  internal List<SeasonCountryLog> records = new List<SeasonCountryLog>();

  internal SQLiteConnection DbConnection { get; set; }

  public SeasonCountryLogTbl(SQLiteConnection dbConnection)
  {
    this.DbConnection = dbConnection;
    this.DbConnection.CreateTable<SeasonCountryLog>();
  }

  public void AddCountries()
  {
    string query = "Insert Into SeasonCountryLog (Season ,Name ,Adequate, Count, CountGk, CountDef, CountMid, CountAtt) Values (?,?,?,?,?,?,?,?)";
    string str = Game.instance.CurrentDate.Year.ToString();
    foreach (CountryData countryData in Game.instance.g_CountryData.Values)
    {
      if (countryData != null)
        this.DbConnection.Execute(query, (object) str, (object) countryData.Name, (object) countryData.IsSquadAdequate, (object) (countryData.PositionCounts[0] + countryData.PositionCounts[1] + countryData.PositionCounts[2] + countryData.PositionCounts[3]), (object) countryData.PositionCounts[0], (object) countryData.PositionCounts[1], (object) countryData.PositionCounts[2], (object) countryData.PositionCounts[3]);
    }
  }
}
