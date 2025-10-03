// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RatingIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class RatingIcon : MonoBehaviour
{
  [SerializeField]
  private Image border;
  [SerializeField]
  private Image image;
  [SerializeField]
  private TMP_Text text;

  public void Populate(float rating)
  {
    this.border.color = Helpers.GetColourForOutterPlayerRating(rating);
    this.image.color = Helpers.GetColourForPlayerRating(rating);
    this.text.color = Helpers.GetColourForTextPlayerRating(rating);
    this.text.text = (double) rating > 0.0 ? rating.ToString() : "-";
  }

  public void PopulatePerformance(int rating)
  {
    this.image.color = Helpers.GetColourForPlayerRating((float) (rating * 10));
    this.text.color = Helpers.GetColourForTextPlayerRating((float) (rating * 10));
    this.text.text = rating > 0 ? rating.ToString() : "-";
  }
}
