// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.PlayerRatingProgress
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class PlayerRatingProgress : MonoBehaviour
{
  [SerializeField]
  private RatingIcon lowRating;
  [SerializeField]
  private RatingIcon highRating;
  [SerializeField]
  private ProgressionBar progressionBar;

  public void Populate(double ratingPrecise, int lowRating, int highRating)
  {
    this.lowRating.Populate((float) lowRating);
    this.highRating.Populate((float) highRating);
    this.progressionBar.Populate(0.0f, (float) (ratingPrecise - Math.Truncate(ratingPrecise)), 1f);
  }
}
