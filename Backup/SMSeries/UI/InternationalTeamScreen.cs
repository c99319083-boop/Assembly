// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.InternationalTeamScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class InternationalTeamScreen : ScreenBase
{
  [SerializeField]
  private ToggleGroup toggleGroup;
  [SerializeField]
  private Toggle tacticsToggle;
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
    this.oppositionToggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleOppositionScreen));
  }

  private void OnToggleOppositionScreen(bool enable)
  {
    if (enable)
    {
      if (this.hasUpcomingFixture)
      {
        this.oppositionScreen.SetActive(true);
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
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam((short) Game.instance.CurrentManagedAssociationId, GameMode.International);
    this.hasUpcomingFixture = nextFixtureForTeam != null && nextFixtureForTeam.fixture != (Fixture) null && nextFixtureForTeam.fixture.TeamsInitialised;
    this.oppositionToggle.group = this.hasUpcomingFixture ? this.toggleGroup : (ToggleGroup) null;
  }

  protected override void OnScreenChange(int screenID, object optionalScreenData = null)
  {
    switch (screenID)
    {
      case 109:
        this.SelectToggle(this.squadToggle);
        break;
      case 209:
      case 210:
        this.SelectToggle(this.tacticsToggle);
        break;
      case 211:
        this.SelectToggle(this.reportsToggle);
        break;
      case 212:
        this.SelectToggle(this.statsToggle);
        break;
      case 213:
        this.SelectToggle(this.oppositionToggle);
        break;
    }
  }
}
