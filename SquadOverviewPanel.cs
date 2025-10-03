// Decompiled with JetBrains decompiler
// Type: SquadOverviewPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
public class SquadOverviewPanel : MonoBehaviour
{
  private int numPlayers;
  private int TotalAge;
  private int TotalRating;
  private int TotalValue;
  private Transform list;
  private GameMode mode;

  public void Draw(PlayerSquad playerSquad, GameMode mode = GameMode.Club, int teamID = 0)
  {
    this.transform.Find("Header/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("first-team");
    this.list = this.transform.Find("List");
    this.mode = mode;
    this.CalculateStats(playerSquad, teamID);
    this.DrawSquadSize();
    this.DrawAverageAge();
    this.DrawAverageRating();
    this.DrawAverageValue();
    this.DrawTotalValue();
  }

  private void CalculateStats(PlayerSquad playerSquad, int teamID)
  {
    for (int key = 0; key < playerSquad.Count; ++key)
    {
      PlayerData playerData = playerSquad[key];
      if (this.mode == GameMode.International || playerData.GetFirstTeam() && (int) playerData.ClubIDLoanParent != teamID)
      {
        ++this.numPlayers;
        this.TotalAge += playerData.Age;
        this.TotalRating += playerData.DisplayRating;
        this.TotalValue += playerData.Value;
      }
    }
  }

  private void DrawSquadSize()
  {
    this.list.Find("SquadSize/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("squad-size");
    this.list.Find("SquadSize/Value").GetComponent<TextMeshProUGUI>().text = this.numPlayers.ToString();
  }

  private void DrawAverageAge()
  {
    this.list.Find("Age/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("average-age");
    this.list.Find("Age/Value").GetComponent<TextMeshProUGUI>().text = (this.TotalAge / this.numPlayers).ToString();
  }

  private void DrawAverageRating()
  {
    this.list.Find("Rating/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("average-rating");
    Helpers.SetPlayerRatingAndColour(this.list.Find("Rating/Value/RatingHexagon").gameObject, (float) (this.TotalRating / this.numPlayers));
  }

  private void DrawAverageValue()
  {
    this.list.Find("AverageValue/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("average-value");
    this.list.Find("AverageValue/Value").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) (this.TotalValue / this.numPlayers));
  }

  private void DrawTotalValue()
  {
    this.list.Find("TotalValue/Title").GetComponent<TextMeshProUGUI>().text = Translation.GetText("total-value");
    this.list.Find("TotalValue/Value").GetComponent<TextMeshProUGUI>().text = MonetaryHelpers.GetValueText((double) this.TotalValue);
  }
}
