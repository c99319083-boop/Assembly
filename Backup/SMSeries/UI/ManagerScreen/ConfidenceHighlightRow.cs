// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ManagerScreen.ConfidenceHighlightRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ManagerScreen;

public class ConfidenceHighlightRow : MonoBehaviour
{
  [Header("Component References")]
  [SerializeField]
  private TMP_Text text;
  [SerializeField]
  private Image resultImage;
  [Header("Data")]
  [SerializeField]
  private Sprite positiveSprite;
  [SerializeField]
  private Sprite neutralSprite;
  [SerializeField]
  private Sprite negativeSprite;

  public void Populate(ClubConfidence.ConfidenceHighlight highlight)
  {
    this.text.text = ClubConfidence.GetHighlightString(highlight);
    this.resultImage.sprite = this.SetResultSprite(highlight);
  }

  public void PopulateInactive()
  {
    this.text.text = " - ";
    this.resultImage.sprite = this.neutralSprite;
  }

  protected Sprite SetResultSprite(ClubConfidence.ConfidenceHighlight highlight)
  {
    Sprite sprite;
    switch (highlight)
    {
      case ClubConfidence.ConfidenceHighlight.WonComp:
      case ClubConfidence.ConfidenceHighlight.GoodResults:
      case ClubConfidence.ConfidenceHighlight.MeetingExpectations:
      case ClubConfidence.ConfidenceHighlight.CompletedObjective:
        sprite = this.positiveSprite;
        break;
      case ClubConfidence.ConfidenceHighlight.BadResults:
      case ClubConfidence.ConfidenceHighlight.NotMeetingExpectations:
      case ClubConfidence.ConfidenceHighlight.FailedObjective:
        sprite = this.negativeSprite;
        break;
      default:
        sprite = this.neutralSprite;
        break;
    }
    return sprite;
  }
}
