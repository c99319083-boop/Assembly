// Decompiled with JetBrains decompiler
// Type: StadiumBuildingTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class StadiumBuildingTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private StadiumBuildingRec stadiumBuildingRec = new StadiumBuildingRec();

  public void Add(short id, StadiumStaticData.StadiumBuilding stadiumBuilding)
  {
    this.stadiumBuildingRec.Add(id, stadiumBuilding);
    this.dbConnection.Insert((object) this.stadiumBuildingRec);
  }

  public void CreateTable() => this.dbConnection.CreateTable<StadiumBuildingRec>();

  public IEnumerable<StadiumBuildingRec> GetItems()
  {
    return (IEnumerable<StadiumBuildingRec>) this.dbConnection.Table<StadiumBuildingRec>();
  }
}
