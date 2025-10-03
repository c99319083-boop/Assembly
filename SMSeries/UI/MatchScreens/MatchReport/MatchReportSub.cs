// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.MatchReportSub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class MatchReportSub : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private RatingIcon rating;
  [SerializeField]
  private Image subbedIcon;

  public void Populate(PlayerData playerData, int matchRating, bool subbedOn)
  {
    this.playerName.text = playerData.Surname;
    this.rating.PopulatePerformance(matchRating);
    this.subbedIcon.enabled = subbedOn;
  }
}
