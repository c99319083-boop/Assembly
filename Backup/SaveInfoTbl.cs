// Decompiled with JetBrains decompiler
// Type: SaveInfoTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SaveInfoTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public void Persist(long serverTicks)
  {
    this.dbConnection.Insert((object) new SaveInfoRec()
    {
      SaveDateServerTimeTicks = serverTicks.ToString()
    });
  }

  public void CreateTable() => this.dbConnection.CreateTable<SaveInfoRec>();

  public string GetLastSaveServerTimeTicks()
  {
    string saveServerTimeTicks = (string) null;
    List<SaveInfoRec> list = this.dbConnection.Table<SaveInfoRec>().ToList<SaveInfoRec>();
    if (list.Count > 0)
    {
      List<SaveInfoRec> saveInfoRecList = list;
      saveServerTimeTicks = saveInfoRecList[saveInfoRecList.Count - 1].SaveDateServerTimeTicks;
    }
    return saveServerTimeTicks;
  }
}
