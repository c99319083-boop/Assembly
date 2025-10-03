// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchReportSpriteData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI;

[CreateAssetMenu(fileName = "Match Report Data", menuName = "UI/Data/Match/Create Match Report Sprite Data")]
public class MatchReportSpriteData : ScriptableObject
{
  [SerializeField]
  private Sprite goal;
  [SerializeField]
  private Sprite assist;
  [SerializeField]
  private Sprite injury;
  [SerializeField]
  private Sprite yellow;
  [SerializeField]
  private Sprite red;
  [SerializeField]
  private Sprite subOn;
  [SerializeField]
  private Sprite subOff;

  public Sprite GetSprite(MatchReportSpriteData.MatchReportSprite reportType)
  {
    switch (reportType)
    {
      case MatchReportSpriteData.MatchReportSprite.Goal:
        return this.goal;
      case MatchReportSpriteData.MatchReportSprite.Assist:
        return this.assist;
      case MatchReportSpriteData.MatchReportSprite.Injury:
        return this.injury;
      case MatchReportSpriteData.MatchReportSprite.Yellow:
        return this.yellow;
      case MatchReportSpriteData.MatchReportSprite.Red:
        return this.red;
      case MatchReportSpriteData.MatchReportSprite.SubOn:
        return this.subOn;
      case MatchReportSpriteData.MatchReportSprite.SubOff:
        return this.subOff;
      default:
        return (Sprite) null;
    }
  }

  public enum MatchReportSprite
  {
    Goal,
    Assist,
    Injury,
    Yellow,
    Red,
    SubOn,
    SubOff,
  }
}
