// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.OverviewFixtureRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class OverviewFixtureRow : MonoBehaviour
{
  [SerializeField]
  private Image teamImage;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private TMP_Text fixtureDate;

  public void Populate(Fixture fixture, short teamID)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) teamID);
    ImageController.GetInstance().LoadInternationalTeamImage(internationalTeam, this.teamImage);
    this.teamName.SetText(internationalTeam.ShortName);
    this.fixtureDate.SetText(fixture.Time.NumericDate());
  }
}
