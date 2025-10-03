// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.Finances.CompetitionRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen.Finances;

public class CompetitionRow : MonoBehaviour
{
  [SerializeField]
  private Image competitionImage;
  [SerializeField]
  private TMP_Text competitionName;
  [SerializeField]
  private TMP_Text currentPosition;
  [SerializeField]
  private TMP_Text expectedPrizeValue;
  [SerializeField]
  private TMP_Text winnersPrizeValue;

  public void Populate(CompetitionProgress competitionProgress)
  {
    bool flag = !string.IsNullOrEmpty(competitionProgress.CompetitionName);
    if (flag)
    {
      this.competitionImage.sprite = competitionProgress.CompetitionImage;
      this.competitionName.text = competitionProgress.CompetitionName;
      this.currentPosition.text = competitionProgress.CurrentPosition;
      this.expectedPrizeValue.text = competitionProgress.ExpectedPrize;
      this.winnersPrizeValue.text = competitionProgress.WinnerPrize;
    }
    this.gameObject.SetActive(flag);
  }
}
