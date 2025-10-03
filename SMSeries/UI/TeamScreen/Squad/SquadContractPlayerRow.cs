// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.Squad.SquadContractPlayerRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.Squad;

public class SquadContractPlayerRow : SquadPlayerRow
{
  [SerializeField]
  private TMP_Text age;
  [SerializeField]
  private TMP_Text wages;
  [SerializeField]
  private TMP_Text playerValue;
  [SerializeField]
  private TMP_Text squadStatus;
  [SerializeField]
  private TMP_Text contractLength;
  [SerializeField]
  private TMP_Text contractExpiry;

  public override void Populate(PlayerData playerData, int clubID)
  {
    base.Populate(playerData, clubID);
    this.age.text = playerData.Age.ToString();
    this.wages.text = MonetaryHelpers.GetValueText((double) playerData.Contract.Wage);
    this.playerValue.text = MonetaryHelpers.GetValueText((double) playerData.Value);
    this.squadStatus.text = PlayerSquadStatus.GetStatusString(playerData.SquadStatus);
    this.contractLength.text = Helpers.GetTimeRemaining(Game.instance.CurrentDate, playerData.Contract.ExpiryDate);
    this.contractExpiry.text = playerData.Contract.ExpiryDate.ToLongDateString();
  }
}
