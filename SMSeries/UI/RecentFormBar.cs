// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.RecentFormBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class RecentFormBar : MonoBehaviour
{
  [SerializeField]
  private Color winColour;
  [SerializeField]
  private Color drawColour;
  [SerializeField]
  private Color loseColour;
  [SerializeField]
  private Color undecidedColour;
  [SerializeField]
  private List<Image> recentFormIcons;

  public void Populate(Club club)
  {
    MatchResult[] form = club.FormString.Form;
    for (int index = 0; index < this.recentFormIcons.Count; ++index)
    {
      MatchResult result = index < form.Length ? form[index] : MatchResult.NotPlayed;
      this.recentFormIcons[index].color = this.GetResultColour(result);
    }
  }

  private Color GetResultColour(MatchResult result)
  {
    Color resultColour;
    switch (result)
    {
      case MatchResult.Won:
        resultColour = this.winColour;
        break;
      case MatchResult.Draw:
        resultColour = this.drawColour;
        break;
      case MatchResult.Lose:
        resultColour = this.loseColour;
        break;
      default:
        resultColour = this.undecidedColour;
        break;
    }
    return resultColour;
  }
}
