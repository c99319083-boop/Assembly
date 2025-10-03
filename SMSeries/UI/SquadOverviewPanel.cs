// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SquadOverviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class SquadOverviewPanel : MonoBehaviour
{
  [SerializeField]
  private ProgressionBar averageRating;
  [SerializeField]
  private TMP_Text squadSize;
  [SerializeField]
  private TMP_Text averageAge;
  [SerializeField]
  private TMP_Text averageValue;
  [SerializeField]
  private TMP_Text totalValue;

  public void Populate(short teamID, GameMode gameMode, PlayerSquad playerSquad)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    int num4 = 0;
    for (int key = 0; key < playerSquad.Count; ++key)
    {
      PlayerData playerData = playerSquad[key];
      if (gameMode == GameMode.Club)
      {
        if ((int) playerData.ClubIDLoanParent != (int) teamID && playerData.GetFirstTeam())
        {
          ++num1;
          num2 += playerData.Age;
          num3 += playerData.DisplayRating;
          num4 += playerData.Value;
        }
      }
      else
      {
        ++num1;
        num2 += playerData.Age;
        num3 += playerData.DisplayRating;
        num4 += playerData.Value;
      }
    }
    this.squadSize.SetText("{0}", (float) num1);
    this.averageAge.SetText("{0}", (float) (num2 / num1));
    this.averageRating.Populate(0.0f, (float) (num3 / num1), 100f);
    this.averageValue.SetText(MonetaryHelpers.GetValueText((double) (num4 / num1)));
    this.totalValue.SetText(MonetaryHelpers.GetValueText((double) num4));
  }
}
