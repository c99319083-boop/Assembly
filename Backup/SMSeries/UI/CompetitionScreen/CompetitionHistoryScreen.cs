// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionHistoryScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionHistoryScreen : MonoBehaviour
{
  [SerializeField]
  private HistoryRow helperRow;
  [SerializeField]
  private GameObject noData;
  private CompetitionType competitionType;

  public void OnSelectToggleTab()
  {
    switch (this.competitionType)
    {
      case CompetitionType.Leagues:
        global::UI.GetInstance().SetScreenId(87);
        break;
      case CompetitionType.DomesticCups:
        global::UI.GetInstance().SetScreenId(86);
        break;
      case CompetitionType.Continental:
        global::UI.GetInstance().SetScreenId(85);
        break;
      case CompetitionType.International:
        global::UI.GetInstance().SetScreenId(206);
        break;
    }
  }

  public void Populate(CompetitionType compType, Dictionary<short, short> honours)
  {
    this.competitionType = compType;
    GameMode gameMode = this.competitionType != CompetitionType.International ? GameMode.Club : GameMode.International;
    honours = honours.OrderByDescending<KeyValuePair<short, short>, short>((Func<KeyValuePair<short, short>, short>) (i => i.Key)).ToDictionary<KeyValuePair<short, short>, short, short>((Func<KeyValuePair<short, short>, short>) (i => i.Key), (Func<KeyValuePair<short, short>, short>) (x => x.Value));
    this.ClearRows();
    Transform parent = this.helperRow.transform.parent;
    foreach (KeyValuePair<short, short> honour in honours)
    {
      short key = honour.Key;
      short teamID = honour.Value;
      if (teamID != (short) -1)
        UnityEngine.Object.Instantiate<HistoryRow>(this.helperRow, parent).Populate(key, teamID, gameMode);
    }
    this.helperRow.gameObject.SetActive(false);
    this.noData.SetActive(honours.Count <= 0);
  }

  private void ClearRows()
  {
    Transform parent = this.helperRow.transform.parent;
    for (int index = parent.childCount - 1; index >= 0; --index)
    {
      Transform child = parent.GetChild(index);
      if ((UnityEngine.Object) child != (UnityEngine.Object) this.helperRow.transform && (UnityEngine.Object) child != (UnityEngine.Object) this.noData.transform)
        UnityEngine.Object.Destroy((UnityEngine.Object) child.gameObject);
    }
  }
}
