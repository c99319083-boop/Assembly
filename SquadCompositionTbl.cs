// Decompiled with JetBrains decompiler
// Type: SquadCompositionTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SquadCompositionTbl : DataServiceTbl
{
  public SquadCompositionRec squadCompositionRec = new SquadCompositionRec();

  public SquadCompositionTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SquadCompositionRec>();
  }

  public void Add(int tierId, SquadComposition squadComposition)
  {
    this.squadCompositionRec.Add(tierId, squadComposition);
    this.dbConnection.Insert((object) this.squadCompositionRec);
  }

  public List<SquadCompositionRec> GetItems()
  {
    return this.dbConnection.Table<SquadCompositionRec>().ToList<SquadCompositionRec>();
  }
}
