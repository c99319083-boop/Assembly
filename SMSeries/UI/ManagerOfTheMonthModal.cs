// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerOfTheMonthModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI;

public class ManagerOfTheMonthModal : PersonOfTheMonthModal<ManagerData>
{
  protected override void PopulateWinnerData(int winnerId)
  {
    this.winnerData = Game.managerData(winnerId);
  }

  protected override void PopulateNominations()
  {
    List<ManagerData> personDatas = new List<ManagerData>();
    for (int index = 0; index < this.nominations.Count; ++index)
      personDatas.Add(Game.managerData(this.nominations[index]));
    this.PopulateNominationCards(personDatas);
  }

  protected override void OnClickRevealAwardWinner()
  {
    ManagerData winnerData = this.winnerData;
    ImageController.GetInstance().LoadImage((int) winnerData.ClubId, this.winnerClubTeam, ImageType.Club);
    base.OnClickRevealAwardWinner();
  }
}
