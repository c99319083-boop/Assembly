// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.ConfidencePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class ConfidencePanel : MonoBehaviour
{
  [SerializeField]
  private ProgressionBar ratingBar;
  [SerializeField]
  private List<ConfidenceHighlightRow> highlightRows = new List<ConfidenceHighlightRow>();

  public void PopulateBoardConfidence(ClubConfidence clubConfidence)
  {
    this.ratingBar.Populate(0.0f, (float) clubConfidence.BoardConfidence, 100f);
    for (int index = 0; index < this.highlightRows.Count; ++index)
    {
      if (index < clubConfidence.BoardHighlights.Count)
        this.highlightRows[index].Populate(clubConfidence.BoardHighlights[index]);
      else
        this.highlightRows[index].PopulateInactive();
    }
  }

  public void PopulateFanConfidence(ClubConfidence clubConfidence)
  {
    this.ratingBar.Populate(0.0f, (float) clubConfidence.FanConfidence, 100f);
    for (int index = 0; index < this.highlightRows.Count; ++index)
    {
      if (index < clubConfidence.FanHighlights.Count)
        this.highlightRows[index].Populate(clubConfidence.FanHighlights[index]);
      else
        this.highlightRows[index].PopulateInactive();
    }
  }
}
