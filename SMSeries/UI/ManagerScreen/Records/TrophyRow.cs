// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Records.TrophyRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Records;

public class TrophyRow : MonoBehaviour
{
  [SerializeField]
  private Image trophyImage;
  [SerializeField]
  private TMP_Text season;
  [SerializeField]
  private TMP_Text club;
  [SerializeField]
  private TMP_Text trophyName;

  public void Populate(short teamID, int seasonWin, Trophy trophy)
  {
    this.season.text = trophy.SeasonsWon[seasonWin];
    this.club.text = global::UI.Mode == GameMode.Club ? Club.GetName(teamID) : Game.GetInternationalTeam((int) teamID).Name;
    this.trophyName.text = trophy.TrophyName;
    this.trophyImage.sprite = trophy.GetTrophyImage();
    this.gameObject.SetActive(true);
  }
}
