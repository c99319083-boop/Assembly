// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.TacticsButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class TacticsButton : PanelButton
{
  [SerializeField]
  private Image teamLogo;
  [SerializeField]
  private ProgressionBar teamRating;

  private void Awake() => this.PopulateButton();

  private void OnEnable() => this.Populate();

  private void Populate()
  {
    if (global::UI.IsClubMode)
      this.teamRating.Populate(0.0f, (float) Game.clubData(Game.GetCurrentUserClubID()).squad.Top15AverageDisplayRating, 100f);
    else
      this.teamRating.Populate(0.0f, (float) Game.instance.CurrentManagedInternationalTeam.Rating, 100f);
  }

  protected override void OnClickButton()
  {
    if (global::UI.IsClubMode)
      global::UI.GetInstance().ChangeScreen(14);
    else
      global::UI.GetInstance().ChangeScreen(209);
  }
}
