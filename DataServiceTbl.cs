// Decompiled with JetBrains decompiler
// Type: DataServiceTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class DataServiceTbl
{
  internal SQLiteConnection dbConnection { get; set; }

  internal SQLiteCommand Command { get; set; }

  internal DataServiceTbl(SQLiteConnection connection)
  {
    this.dbConnection = connection;
    this.Command = new SQLiteCommand(this.dbConnection);
  }

  internal bool DoesTableExist(string tableName)
  {
    using (this.dbConnection)
    {
      List<DataServiceTbl.SQLiteMaster> sqLiteMasterList = this.dbConnection.Query<DataServiceTbl.SQLiteMaster>("select * from sqlite_master where type = 'table' and name = ?", (object) tableName);
      return sqLiteMasterList != null && sqLiteMasterList.Count != 0;
    }
  }

  private class SQLiteMaster
  {
    public string type { get; set; }

    public string name { get; set; }

    public string tbl_name { get; set; }

    public int rootpage { get; set; }

    public string sql { get; set; }
  }
}
