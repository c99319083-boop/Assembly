// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.MoralePlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class MoralePlayerRow : ReportRow
{
  [SerializeField]
  private TMP_Text description;

  public void Populate(PlayerData playerData)
  {
    this.playerID = playerData.Id;
    this.transform.name = playerData.Id.ToString();
    this.playerCard.Populate(playerData);
    this.description.text = "";
    foreach (IMoraleHandler allConcern in PlayerConcernsManager.GetAllConcerns(playerData))
    {
      if (allConcern is PlayerConcern playerConcern && playerConcern.IsConcerned)
      {
        this.description.text += Translation.GetText(playerConcern.GetReasonTextID(playerData));
        this.description.text += "\n";
      }
    }
    this.gameObject.SetActive(true);
  }
}
