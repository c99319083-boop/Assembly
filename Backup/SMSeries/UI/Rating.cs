// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Rating
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class Rating : MonoBehaviour
{
  [SerializeField]
  private List<Image> ratingSprites = new List<Image>();

  public void Populate(float rating, float minRange, float maxRange)
  {
    rating = rating.Map(minRange, maxRange, 0.0f, (float) this.ratingSprites.Count);
    for (int index = 0; index < this.ratingSprites.Count; ++index)
    {
      this.ratingSprites[index].fillAmount = rating;
      --rating;
    }
  }
}
