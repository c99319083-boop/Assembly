// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.DevelopmentPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class DevelopmentPlayerRow : ReportRow
{
  [SerializeField]
  private PlayerRatingProgress ratingProgress;

  public void Populate(PlayerData playerData)
  {
    this.playerID = playerData.Id;
    this.transform.name = playerData.Id.ToString();
    this.playerCard.Populate(playerData);
    this.ratingProgress.Populate(playerData.DisplayRatingPrecise, playerData.DisplayRating, playerData.DisplayRating + 1);
    this.gameObject.SetActive(true);
  }
}
