// Decompiled with JetBrains decompiler
// Type: ClubArchetypeTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class ClubArchetypeTbl : DataServiceTbl
{
  public ClubArchetypeTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("ClubArchetypeRec (ClubDataId, ArchetypeId, ClubName");
  }

  public void AddItem(int id, ClubArchetype archetype, string clubName)
  {
    this.Command.AddRow((object) id, (object) (int) archetype, (object) clubName);
  }

  public IEnumerable<ClubArchetypeRec> GetItems()
  {
    return (IEnumerable<ClubArchetypeRec>) this.dbConnection.Table<ClubArchetypeRec>();
  }

  public ClubArchetypeRec GetItemById(int id)
  {
    return this.dbConnection.Table<ClubArchetypeRec>().Where((Expression<Func<ClubArchetypeRec, bool>>) (x => x.ClubDataId == id)).FirstOrDefault();
  }

  public void DeleteAllRecords()
  {
    foreach (object objectToDelete in this.GetItems())
      this.dbConnection.Delete(objectToDelete);
  }
}
