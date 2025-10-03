// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.TeamScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.TeamScreen;

public class TeamScreen : ScreenBase
{
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private Toggle squadToggle;
  [SerializeField]
  private Toggle reportsToggle;
  [SerializeField]
  private Toggle statsToggle;
  [SerializeField]
  private Toggle oppositionToggle;
  [SerializeField]
  private GameObject oppositionScreen;
  private bool hasUpcomingFixture;

  private void Awake()
  {
    this.toggleGroup = this.squadToggle.group;
    this.oppositionToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleOppositionScreen));
  }

  private void OnToggleOppositionScreen(bool enable)
  {
    if (enable)
    {
      if (this.hasUpcomingFixture)
      {
        this.oppositionScreen.SetActive(true);
        global::UI.GetInstance().SetScreenId(61);
      }
      else
      {
        Helpers.ShowToast(Translation.GetText("no-upcoming-fix"));
        this.oppositionToggle.SetIsOnWithoutNotify(false);
      }
    }
    else
      this.oppositionScreen.SetActive(false);
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.CheckForUpcomingFixture();
  }

  private void CheckForUpcomingFixture()
  {
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    this.hasUpcomingFixture = nextFixtureForTeam != null && nextFixtureForTeam.fixture != (Fixture) null;
    this.oppositionToggle.group = this.hasUpcomingFixture ? this.toggleGroup : (ToggleGroup) null;
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    switch (screenID)
    {
      case 9:
        this.SelectToggle(this.squadToggle);
        break;
      case 51:
        this.SelectToggle(this.statsToggle);
        break;
      case 52:
        this.SelectToggle(this.reportsToggle);
        break;
      case 61:
        if (this.hasUpcomingFixture)
        {
          this.SelectToggle(this.oppositionToggle);
          break;
        }
        Helpers.ShowToast(Translation.GetText("no-upcoming-fix"));
        break;
    }
  }
}
