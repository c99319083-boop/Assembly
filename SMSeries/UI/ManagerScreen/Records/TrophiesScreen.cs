// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.TrophiesScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class TrophiesScreen : MonoBehaviour
{
  [SerializeField]
  private GameObject helperRow;
  [SerializeField]
  private GameObject noData;
  [SerializeField]
  private bool isInternational;
  private Transform parent;

  private void Awake() => this.parent = this.helperRow.transform.parent;

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    Dictionary<short, TrophyList> dictionary = this.isInternational ? Game.instance.ManagedInternationalTeamProfile.WonTrophies : Game.instance.ManagedClubProfile.WonTrophies;
    foreach (KeyValuePair<short, TrophyList> keyValuePair in dictionary)
      this.DrawTrophiesForClub(keyValuePair.Key, keyValuePair.Value.Trophies);
    this.helperRow.SetActive(false);
    this.noData.SetActive(dictionary.Count <= 0);
  }

  private void DrawTrophiesForClub(short clubID, List<Trophy> trophies)
  {
    for (int index = 0; index < trophies.Count; ++index)
      this.DrawTrophy(clubID, trophies[index]);
  }

  private void DrawTrophy(short clubID, Trophy trophy)
  {
    for (int index = 0; index < trophy.SeasonsWon.Count; ++index)
    {
      string n = $"{clubID} {trophy.TrophyID} - {trophy.SeasonsWon[index].Replace('/', '-')}";
      Transform transform = this.parent.Find(n);
      if ((Object) transform == (Object) null)
      {
        transform = Object.Instantiate<GameObject>(this.helperRow, this.parent).transform;
        transform.name = n;
      }
      transform.GetComponent<TrophyRow>().Populate(clubID, index, trophy);
    }
  }
}
