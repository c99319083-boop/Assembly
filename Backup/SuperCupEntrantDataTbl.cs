// Decompiled with JetBrains decompiler
// Type: SuperCupEntrantDataTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class SuperCupEntrantDataTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private SuperCupEntrantDataRec superCupEntrantDataRec = new SuperCupEntrantDataRec();

  public IEnumerable<SuperCupEntrantDataRec> GetItems()
  {
    return (IEnumerable<SuperCupEntrantDataRec>) this.dbConnection.Table<SuperCupEntrantDataRec>();
  }
}
