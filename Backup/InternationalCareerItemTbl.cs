// Decompiled with JetBrains decompiler
// Type: InternationalCareerItemTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class InternationalCareerItemTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  private List<int> FreeRecords = new List<int>();

  public void CreateTable() => this.dbConnection.CreateTable<InternationalCareerItemRec>();

  public IEnumerable<InternationalCareerItemRec> GetCareerItems()
  {
    return (IEnumerable<InternationalCareerItemRec>) this.dbConnection.Table<InternationalCareerItemRec>();
  }

  public IEnumerable<InternationalCareerItemRec> CareersForPlayerId(int playerId)
  {
    return (IEnumerable<InternationalCareerItemRec>) this.dbConnection.Table<InternationalCareerItemRec>().Where((Expression<Func<InternationalCareerItemRec, bool>>) (x => x.PlayerId == playerId));
  }

  public IEnumerable<InternationalCareerItemRec> SeasonCareersForPlayerId(
    int playerId,
    int seasonId)
  {
    return (IEnumerable<InternationalCareerItemRec>) this.dbConnection.Table<InternationalCareerItemRec>().Where((Expression<Func<InternationalCareerItemRec, bool>>) (x => x.PlayerId == playerId && x.SeasonId == seasonId));
  }

  public List<StatContainer> SeasonCareerStatsForPlayerId(int playerId, int seasonId)
  {
    List<InternationalCareerItemRec> list = this.SeasonCareersForPlayerId(playerId, seasonId).ToList<InternationalCareerItemRec>();
    List<StatContainer> statContainerList = new List<StatContainer>();
    foreach (InternationalCareerItemRec internationalCareerItemRec in list)
      statContainerList.Add(internationalCareerItemRec.ToStatContainer());
    return statContainerList;
  }

  public void DeleteAllForPlayer(int playerId)
  {
    foreach (CareerItemRec careerItemRec in this.CareersForPlayerId(playerId))
      this.FreeRecords.Add(careerItemRec.Id);
  }

  public void AddItem(InternationalCareerItemRec _Record)
  {
    if (this.FreeRecords.Count == 0)
    {
      this.dbConnection.Insert((object) _Record);
    }
    else
    {
      _Record.Id = this.FreeRecords[0];
      this.FreeRecords.RemoveAt(0);
      this.dbConnection.Update((object) _Record);
    }
  }
}
