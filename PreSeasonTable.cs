// Decompiled with JetBrains decompiler
// Type: PreSeasonTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Tables;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class PreSeasonTable : MonoBehaviour
{
  [SerializeField]
  private List<CompetitionTablesSimpleViewRow> rows;

  public void Awake()
  {
    int num = 0;
    foreach (KeyValuePair<short, int> keyValuePair in PreSeason.preSeasonSelectedEvent.tournamentLeagueTable)
    {
      this.rows[num].PopulatePreSeasonFull(keyValuePair.Key, keyValuePair.Value, num);
      ++num;
    }
  }
}
