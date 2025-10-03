// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Reports.ContractPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Reports;

public class ContractPlayerRow : ReportRow
{
  [SerializeField]
  private TMP_Text description;

  public void Populate(PlayerData playerData)
  {
    this.playerID = playerData.Id;
    this.transform.name = playerData.Id.ToString();
    this.playerCard.Populate(playerData);
    this.description.text = Translation.TemplateReplace(Translation.GetText("new-contract-duration"), new Dictionary<string, string>()
    {
      {
        "Date",
        playerData.Contract.ExpiryDate.ToLongDateString()
      },
      {
        "Number",
        playerData.Contract.YearsLeft.ToString()
      }
    });
    this.gameObject.SetActive(true);
  }
}
