// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.OverviewScreen.InternationalHistoryButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.OverviewScreen;

public class InternationalHistoryButton : PanelButton
{
  [Header("World Cup")]
  [SerializeField]
  private GameObject worldCupParent;
  [SerializeField]
  private Image worldCupImage;
  [SerializeField]
  private TMP_Text worldCupInfo;
  [Header("Continental")]
  [SerializeField]
  private GameObject continentalCupParent;
  [SerializeField]
  private Image continentalCupImage;
  [SerializeField]
  private TMP_Text continentalCupInfo;
  private InternationalTeam internationalTeam;

  private void Awake() => this.PopulateButton();

  private void OnEnable()
  {
    this.internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    this.Populate();
  }

  private void Populate()
  {
    this.PopulateContinental();
    this.PopulateWorldCup();
  }

  private void PopulateContinental()
  {
    CompetitionID internationalTeam = Competition.GetCompetitionForInternationalTeam(this.internationalTeam.ContinentID);
    Competition competition;
    if (Game.instance.g_competitions.TryGetValue(internationalTeam, out competition))
    {
      List<short> internationalCompetition = Competition.GetHonoursForInternationalCompetition(internationalTeam, this.internationalTeam.AssociationID);
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(internationalTeam), this.continentalCupImage);
      this.continentalCupInfo.SetText(competition.PackName + "\nx{0}", (float) internationalCompetition.Count);
      this.continentalCupParent.SetActive(true);
    }
    else
      this.continentalCupParent.SetActive(false);
  }

  private void PopulateWorldCup()
  {
    Competition competition;
    if (Game.instance.g_competitions.TryGetValue(CompetitionID.FifaWorldCup, out competition))
    {
      List<short> internationalCompetition = Competition.GetHonoursForInternationalCompetition(CompetitionID.FifaWorldCup, this.internationalTeam.AssociationID);
      Helpers.LoadCompetitionImage(eCompetitionType.International, (CompetitionID) Competition.GetCupIDForInternationalCompetition(CompetitionID.FifaWorldCup), this.worldCupImage);
      this.worldCupInfo.SetText(competition.PackName + "\nx{0}", (float) internationalCompetition.Count);
      this.worldCupParent.SetActive(true);
    }
    else
      this.worldCupParent.SetActive(false);
  }

  protected override void OnClickButton() => global::UI.GetInstance().ChangeScreen(206);
}
