// Decompiled with JetBrains decompiler
// Type: LeagueDataTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class LeagueDataTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private LeagueDataRec leagueDataRec = new LeagueDataRec();

  public void CreateTable() => this.dbConnection.CreateTable<LeagueDataRec>();

  public IEnumerable<LeagueDataRec> GetItems()
  {
    return (IEnumerable<LeagueDataRec>) this.dbConnection.Table<LeagueDataRec>().ToList<LeagueDataRec>();
  }
}
