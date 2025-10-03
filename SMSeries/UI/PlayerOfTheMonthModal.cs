// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerOfTheMonthModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class PlayerOfTheMonthModal : PersonOfTheMonthModal<PlayerData>
{
  [Header("Player Specific")]
  [SerializeField]
  private TMP_Text winningPlayerPosition;

  protected override void PopulateWinnerData(int winnerId)
  {
    this.winnerData = Game.playerData(winnerId);
  }

  protected override void PopulateNominations()
  {
    List<PlayerData> personDatas = new List<PlayerData>();
    for (int index = 0; index < this.nominations.Count; ++index)
      personDatas.Add(Game.playerData(this.nominations[index]));
    this.PopulateNominationCards(personDatas);
  }

  protected override void OnClickRevealAwardWinner()
  {
    PlayerData winnerData = this.winnerData;
    this.winningPlayerPosition.SetText(Helpers.GetPlayerPositionString(winnerData.FavouredPosition()));
    ImageController.GetInstance().LoadImage((int) winnerData.ClubId, this.winnerClubTeam, ImageType.Club);
    base.OnClickRevealAwardWinner();
  }
}
