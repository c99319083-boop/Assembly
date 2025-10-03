// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.Stages.CompetitionStagesSubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.UI.CompetitionScreen.Stages;

public abstract class CompetitionStagesSubScreen : MonoBehaviour
{
  [SerializeField]
  private CompetitionStagesSubScreen.StageScreenType stageType;

  public CompetitionStagesSubScreen.StageScreenType ScreenType => this.stageType;

  public abstract void Populate(Competition competition);

  public enum StageScreenType
  {
    Overview,
    Qualifying,
    GroupStage,
    LeaguePhase,
    Knockout,
  }
}
