// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchReportPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class MatchReportPlayer : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TeamShirtIcon teamShirt;
  [SerializeField]
  private RatingIcon ratingIcon;
  [SerializeField]
  private Image subbedIcon;

  public void Populate(
    PlayerData playerData,
    int matchRating,
    TeamShirtData shirtData,
    bool subbedOff)
  {
    this.playerName.text = playerData.Surname;
    this.teamShirt.Populate(shirtData);
    this.ratingIcon.PopulatePerformance(matchRating);
    this.subbedIcon.enabled = subbedOff;
  }
}
